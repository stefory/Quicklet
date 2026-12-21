using Quicklet;
using Quicklet.Services;
using Xunit;

namespace Quicklet.Tests;

public class SearchEngineTests
{
    private static Config CreateSampleConfig() => new()
    {
        DefaultSearchUrl = "https://www.google.com/search?q={query}",
        Keywords =
        [
            new KeywordRule
            {
                Keyword = "gh, github",
                Name = "GitHub",
                Url = "https://github.com",
                SearchUrl = "https://github.com/search?q={query}"
            },
            new KeywordRule
            {
                Keyword = "bl, bilibili",
                Name = "Bilibili",
                Url = "https://www.bilibili.com",
                SearchUrl = "https://search.bilibili.com/all?keyword={query}"
            },
            new KeywordRule
            {
                Keyword = "gt",
                Name = "Google 翻译",
                Url = "https://translate.google.com",
                SearchUrl = "https://translate.google.com/?text={query}"
            },
            new KeywordRule
            {
                Keyword = "docs, doc",
                Name = "内部文档",
                Url = "https://docs.internal.example",
                SearchUrl = "   "
            },
            new KeywordRule
            {
                Keyword = "g",
                Name = "Google",
                Url = "https://www.google.com",
                SearchUrl = "https://www.google.com/search?q={query}"
            }
        ]
    };

    [Theory]
    [InlineData("http://example.com", "http://example.com")]
    [InlineData("HTTPS://Example.com/path?a=1", "HTTPS://Example.com/path?a=1")]
    [InlineData("file:///C:/Users/test/index.html", "file:///C:/Users/test/index.html")]
    [InlineData("localhost:3000", "http://localhost:3000")]
    [InlineData("LOCALHOST:8080/api", "http://LOCALHOST:8080/api")]
    [InlineData("localhost/dashboard", "http://localhost/dashboard")]
    public void GetSuggestions_DirectUrlAndLocalhost_ReturnsTopDirectLink(string input, string expectedUrl)
    {
        var results = SearchEngine.GetSuggestions(input, CreateSampleConfig());

        Assert.NotEmpty(results);
        var top = results[0];
        Assert.Equal($"打开链接 \"{input}\"", top.DisplayName);
        Assert.Equal(expectedUrl, top.TargetUrl);
        Assert.Equal("直达链接", top.BadgeText);
        Assert.Equal(SuggestionItem.LinkIconData, top.IconData);
        Assert.Equal("#007AFF", top.IconColor);
    }

    [Fact]
    public void GetSuggestions_EmptyOrWhitespace_ReturnsEmpty()
    {
        var config = CreateSampleConfig();
        Assert.Empty(SearchEngine.GetSuggestions("", config));
        Assert.Empty(SearchEngine.GetSuggestions("   ", config));
    }

    [Fact]
    public void GetSuggestions_CommaSeparatedAliases_MatchBothAndUsePrimaryBadge()
    {
        var config = CreateSampleConfig();

        var byFirst = SearchEngine.GetSuggestions("gh", config);
        Assert.NotEmpty(byFirst);
        Assert.Equal("打开 GitHub", byFirst[0].DisplayName);
        Assert.Equal("gh", byFirst[0].BadgeText);

        var bySecond = SearchEngine.GetSuggestions("github react", config);
        Assert.NotEmpty(bySecond);
        Assert.Equal("在 GitHub 搜索 \"react\"", bySecond[0].DisplayName);
        Assert.Equal("https://github.com/search?q=react", bySecond[0].TargetUrl);
        Assert.Equal("gh", bySecond[0].BadgeText);
        Assert.Equal(SuggestionItem.SearchIconData, bySecond[0].IconData);
        Assert.Equal("#34C759", bySecond[0].IconColor);
    }

    [Fact]
    public void GetSuggestions_ExactRuleWithEmptySearchUrl_ShowsWarningAndDefaultFallback()
    {
        var config = CreateSampleConfig();

        var results = SearchEngine.GetSuggestions("docs api guide", config);

        Assert.True(results.Count >= 2);
        var first = results[0];
        Assert.Equal("打开 内部文档（未配置带参搜索）", first.DisplayName);
        Assert.Equal("https://docs.internal.example", first.TargetUrl);
        Assert.Equal("docs", first.BadgeText);
        Assert.Equal(SuggestionItem.LinkIconData, first.IconData);
        Assert.Equal("#007AFF", first.IconColor);

        var fallback = results.FirstOrDefault(r => r.BadgeText == "默认搜索");
        Assert.NotNull(fallback);
        Assert.Equal("直接搜索 \"docs api guide\"", fallback!.DisplayName);
        Assert.Equal("https://www.google.com/search?q=docs%20api%20guide", fallback.TargetUrl);
    }

    [Fact]
    public void GetSuggestions_CommaAliasesTrimmedAndEmptiesIgnored()
    {
        var config = new Config
        {
            Keywords =
            [
                new KeywordRule
                {
                    Keyword = " , , gh ,  , github , ",
                    Name = "GitHub",
                    Url = "https://github.com"
                }
            ]
        };

        var results = SearchEngine.GetSuggestions("github", config);
        Assert.Single(results);
        Assert.Equal("gh", results[0].BadgeText);
        Assert.Equal("打开 GitHub", results[0].DisplayName);
    }

    [Fact]
    public void GetSuggestions_SubsequenceMatches_AreSupportedCaseInsensitively()
    {
        var config = new Config
        {
            Keywords =
            [
                new KeywordRule { Keyword = "github", Name = "GitHub", Url = "https://github.com" },
                new KeywordRule { Keyword = "bilibili", Name = "Bilibili", Url = "https://www.bilibili.com" },
                new KeywordRule { Keyword = "translate", Name = "Google Translate", Url = "https://translate.google.com" }
            ]
        };

        Assert.Contains(SearchEngine.GetSuggestions("gh", config), r => r.DisplayName == "打开 GitHub");
        Assert.Contains(SearchEngine.GetSuggestions("BL", config), r => r.DisplayName == "打开 Bilibili");
        Assert.Contains(SearchEngine.GetSuggestions("gt", config), r => r.DisplayName == "打开 Google Translate");
    }

    [Fact]
    public void GetSuggestions_TieredRanking_PrefixBeforeContainsBeforeSubsequence_NoDuplicates()
    {
        var config = new Config
        {
            Keywords =
            [
                new KeywordRule { Keyword = "s1", Name = "alpha beta", Url = "https://subseq.example" },
                new KeywordRule { Keyword = "m1", Name = "my ab tool", Url = "https://contains.example" },
                new KeywordRule { Keyword = "abc", Name = "Alpha Base", Url = "https://prefix.example" }
            ]
        };

        var results = SearchEngine.GetSuggestions("ab", config)
            .Where(r => r.BadgeText != "默认搜索")
            .ToList();

        Assert.Equal(3, results.Count);
        Assert.Equal("abc", results[0].BadgeText); // Tier 1: alias prefix
        Assert.Equal("m1", results[1].BadgeText);  // Tier 2: name contains
        Assert.Equal("s1", results[2].BadgeText);  // Tier 3: name subsequence
    }
}
