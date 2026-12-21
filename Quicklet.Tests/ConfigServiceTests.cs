using Quicklet.Services;
using Xunit;

namespace Quicklet.Tests;

public class ConfigServiceTests
{
    [Theory]
    [InlineData("http://example.com")]
    [InlineData("https://github.com/openai")]
    [InlineData("HTTPS://EXAMPLE.COM/path?q=1")]
    [InlineData("file:///C:/Users/test/doc.html")]
    [InlineData("FILE:///C:/temp/a.txt")]
    public void IsValidUrl_AllowedSchemes_ReturnsTrue(string url)
    {
        Assert.True(ConfigService.IsValidUrl(url));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("not a url")]
    [InlineData("cmd.exe")]
    [InlineData("powershell -Command whoami")]
    [InlineData("javascript:alert(1)")]
    [InlineData("ftp://example.com/file")]
    public void IsValidUrl_DisallowedOrInvalidUrls_ReturnsFalse(string url)
    {
        Assert.False(ConfigService.IsValidUrl(url));
    }
}
