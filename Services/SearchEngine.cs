using System;
using System.Collections.Generic;
using System.Linq;

namespace Quicklet.Services;

public static class SearchEngine
{
    public static List<SuggestionItem> GetSuggestions(string rawInput, Config config)
    {
        var list = new List<SuggestionItem>();
        if (string.IsNullOrEmpty(rawInput) || config == null)
        {
            return list;
        }

        string input = rawInput.Trim();
        if (string.IsNullOrEmpty(input))
        {
            return list;
        }

        var keywords = config.Keywords ?? new List<KeywordRule>();

        // 0. 直达 URL / 本地路径识别
        if (TryNormalizeDirectUrl(input, out string normalizedUrl))
        {
            list.Add(new SuggestionItem
            {
                DisplayName = $"打开链接 \"{input}\"",
                TargetUrl = normalizedUrl,
                BadgeText = "直达链接",
                IconData = SuggestionItem.LinkIconData,
                IconColor = "#007AFF"
            });
            return list;
        }

        // 拆分出关键字与参数，例如 "g react"
        string[] parts = input.Split(new[] { ' ' }, 2);
        string firstWord = parts[0];
        string query = parts.Length > 1 ? parts[1].Trim() : string.Empty;

        // 预解析所有规则的逗号分隔别名
        var parsedRules = keywords
            .Select(rule => new
            {
                Rule = rule,
                Aliases = ParseAliases(rule.Keyword)
            })
            .Where(x => x.Aliases.Count > 0)
            .ToList();

        // 1. 精确匹配第一词是否为关键字（支持逗号分隔多别名）
        var exactEntry = parsedRules.FirstOrDefault(x =>
            x.Aliases.Any(a => string.Equals(a, firstWord, StringComparison.OrdinalIgnoreCase)));

        bool needsDefaultFallback = exactEntry == null;

        if (exactEntry != null)
        {
            var exactRule = exactEntry.Rule;
            string primaryAlias = exactEntry.Aliases[0];

            if (string.IsNullOrEmpty(query))
            {
                // 仅输入了关键字本身，例如 "g" -> 打开 Google 首页
                list.Add(new SuggestionItem
                {
                    DisplayName = $"打开 {exactRule.Name}",
                    TargetUrl = exactRule.Url,
                    BadgeText = primaryAlias,
                    IconData = SuggestionItem.LinkIconData,
                    IconColor = "#007AFF"
                });
            }
            else if (string.IsNullOrWhiteSpace(exactRule.SearchUrl))
            {
                // 规则未配置带参搜索，明确提示并同时提供默认搜索兜底
                list.Add(new SuggestionItem
                {
                    DisplayName = $"打开 {exactRule.Name}（未配置带参搜索）",
                    TargetUrl = exactRule.Url,
                    BadgeText = primaryAlias,
                    IconData = SuggestionItem.LinkIconData,
                    IconColor = "#007AFF"
                });
                needsDefaultFallback = true;
            }
            else
            {
                // 输入了关键字 + 搜索词，例如 "g react" -> 用 Google 搜索 react
                string targetUrl = exactRule.SearchUrl.Replace("{query}", Uri.EscapeDataString(query));
                list.Add(new SuggestionItem
                {
                    DisplayName = $"在 {exactRule.Name} 搜索 \"{query}\"",
                    TargetUrl = targetUrl,
                    BadgeText = primaryAlias,
                    IconData = SuggestionItem.SearchIconData,
                    IconColor = "#34C759"
                });
            }
        }

        // 2. 分层模糊匹配其他可能的名字/关键字
        //    Tier 1: 别名前缀匹配 (StartsWith)
        //    Tier 2: 别名/名称子串匹配 (Contains)
        //    Tier 3: 别名/名称子序列匹配 (Subsequence)
        var tierMatches = new List<(int Tier, KeywordRule Rule, string PrimaryAlias)>();

        foreach (var entry in parsedRules)
        {
            if (exactEntry != null && ReferenceEquals(entry.Rule, exactEntry.Rule))
            {
                continue;
            }

            string name = entry.Rule.Name ?? string.Empty;
            int tier = 0;

            if (entry.Aliases.Any(a => a.StartsWith(input, StringComparison.OrdinalIgnoreCase)))
            {
                tier = 1;
            }
            else if (entry.Aliases.Any(a => a.Contains(input, StringComparison.OrdinalIgnoreCase)) ||
                     (!string.IsNullOrEmpty(name) && name.Contains(input, StringComparison.OrdinalIgnoreCase)))
            {
                tier = 2;
            }
            else if (entry.Aliases.Any(a => IsSubsequence(input, a)) ||
                     (!string.IsNullOrEmpty(name) && IsSubsequence(input, name)))
            {
                tier = 3;
            }

            if (tier > 0)
            {
                tierMatches.Add((tier, entry.Rule, entry.Aliases[0]));
            }
        }

        foreach (var match in tierMatches.OrderBy(m => m.Tier))
        {
            list.Add(new SuggestionItem
            {
                DisplayName = $"打开 {match.Rule.Name}",
                TargetUrl = match.Rule.Url,
                BadgeText = match.PrimaryAlias,
                IconData = SuggestionItem.LinkIconData,
                IconColor = "#007AFF"
            });
        }

        // 3. 兜底默认搜索引擎搜索
        if (needsDefaultFallback)
        {
            string defaultUrlPattern = string.IsNullOrEmpty(config.DefaultSearchUrl)
                ? "https://www.google.com/search?q={query}"
                : config.DefaultSearchUrl;

            string targetUrl = defaultUrlPattern.Replace("{query}", Uri.EscapeDataString(input));
            list.Add(new SuggestionItem
            {
                DisplayName = $"直接搜索 \"{input}\"",
                TargetUrl = targetUrl,
                BadgeText = "默认搜索",
                IconData = SuggestionItem.SearchIconData,
                IconColor = "#A1A1AA"
            });
        }

        return list;
    }

    private static bool TryNormalizeDirectUrl(string input, out string normalizedUrl)
    {
        if (input.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            input.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
            input.StartsWith("file:///", StringComparison.OrdinalIgnoreCase))
        {
            normalizedUrl = input;
            return true;
        }

        if (input.StartsWith("localhost/", StringComparison.OrdinalIgnoreCase) ||
            (input.StartsWith("localhost:", StringComparison.OrdinalIgnoreCase) &&
             input.Length > 10 &&
             char.IsDigit(input[10])))
        {
            normalizedUrl = "http://" + input;
            return true;
        }

        normalizedUrl = string.Empty;
        return false;
    }

    private static List<string> ParseAliases(string? rawKeyword)
    {
        if (string.IsNullOrWhiteSpace(rawKeyword))
        {
            return new List<string>();
        }

        return rawKeyword
            .Split(',')
            .Select(a => a.Trim())
            .Where(a => !string.IsNullOrEmpty(a))
            .ToList();
    }

    private static bool IsSubsequence(string query, string target)
    {
        if (string.IsNullOrEmpty(query) || string.IsNullOrEmpty(target))
        {
            return false;
        }

        int qi = 0;
        for (int ti = 0; ti < target.Length && qi < query.Length; ti++)
        {
            if (char.ToUpperInvariant(query[qi]) == char.ToUpperInvariant(target[ti]))
            {
                qi++;
            }
        }

        return qi == query.Length;
    }
}
