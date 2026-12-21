using Quicklet.Services;
using Xunit;

namespace Quicklet.Tests;

public class HotkeyServiceTests
{
    [Theory]
    [InlineData("Alt+Q", HotkeyService.MOD_ALT, (uint)'Q')]
    [InlineData("Ctrl+Shift+Space", HotkeyService.MOD_CONTROL | HotkeyService.MOD_SHIFT, 0x20u)]
    [InlineData("Control+Win+F12", HotkeyService.MOD_CONTROL | HotkeyService.MOD_WIN, 0x7Bu)]
    [InlineData("Alt + 1", HotkeyService.MOD_ALT, (uint)'1')]
    [InlineData("Enter", 0u, 0x0Du)]
    public void ParseHotkey_ValidInputs_ReturnsTrueWithExpectedFlagsAndVk(
        string hotkey,
        uint expectedMods,
        uint expectedVk)
    {
        bool ok = HotkeyService.ParseHotkey(hotkey, out uint mods, out uint vk, out string error);

        Assert.True(ok, error);
        Assert.Equal(expectedMods, mods);
        Assert.Equal(expectedVk, vk);
        Assert.Empty(error);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("Super+Q")]
    [InlineData("Alt+NotAKey")]
    public void ParseHotkey_InvalidInputs_ReturnsFalseWithError(string hotkey)
    {
        bool ok = HotkeyService.ParseHotkey(hotkey, out _, out _, out string error);

        Assert.False(ok);
        Assert.False(string.IsNullOrWhiteSpace(error));
    }
}
