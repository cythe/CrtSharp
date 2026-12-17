namespace CrtSharp.Models;

public enum TerminalColorTheme
{
    Dark,
    Light,
    SolarizedDark,
    Monokai
}

public enum TerminalCursorStyle
{
    Block,
    Underline,
    Bar
}

public sealed record TerminalAppearanceSettings(
    string FontFamily,
    int FontSize,
    TerminalColorTheme Theme,
    TerminalCursorStyle CursorStyle,
    bool CursorBlink,
    string PreviewText,
    string WordSeparator)
{
    /// <summary>双击选词时的默认分隔符集合（空格 / \ : @ ~ $ # &amp; | ; , ( ) [ ] { } &lt; &gt; ' " `）。</summary>
    public const string DefaultWordSeparator = @" \:@~$#&|;,()[]{}<>'""`";
}
