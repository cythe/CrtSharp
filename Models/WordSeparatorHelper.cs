using System.Text;

namespace CrtSharp.Models;

/// <summary>
/// 双击选词分隔符的规范化：中文标点统一转换为对应的英文标点，
/// 终端侧再按英文标点自动展开中文同义标点，用户只需维护一套英文标点。
/// </summary>
public static class WordSeparatorHelper
{
    private static readonly Dictionary<char, char> ChineseToAscii = new()
    {
        ['，'] = ',', ['。'] = '.', ['．'] = '.', ['：'] = ':', ['；'] = ';',
        ['！'] = '!', ['？'] = '?', ['（'] = '(', ['）'] = ')',
        ['【'] = '[', ['】'] = ']', ['〔'] = '[', ['〕'] = ']', ['［'] = '[', ['］'] = ']',
        ['｛'] = '{', ['｝'] = '}', ['《'] = '<', ['》'] = '>', ['〈'] = '<', ['〉'] = '>',
        ['“'] = '"', ['”'] = '"', ['＂'] = '"', ['「'] = '"', ['」'] = '"', ['『'] = '"', ['』'] = '"',
        ['‘'] = '\'', ['’'] = '\'', ['＇'] = '\'',
        ['／'] = '/', ['＼'] = '\\', ['、'] = '\\', ['｜'] = '|', ['＆'] = '&', ['＃'] = '#', ['＠'] = '@',
        ['～'] = '~', ['＄'] = '$', ['％'] = '%', ['＾'] = '^', ['＿'] = '_', ['－'] = '-',
        ['＝'] = '=', ['＋'] = '+', ['＊'] = '*', ['　'] = ' ', ['｀'] = '`'
    };

    /// <summary>把中文标点映射为英文标点，并去除重复字符，保持原有顺序。</summary>
    public static string Normalize(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        var seen = new HashSet<char>();
        var sb = new StringBuilder(value.Length);
        foreach (var ch in value)
        {
            var mapped = ChineseToAscii.TryGetValue(ch, out var ascii) ? ascii : ch;
            if (seen.Add(mapped))
            {
                sb.Append(mapped);
            }
        }

        return sb.ToString();
    }
}
