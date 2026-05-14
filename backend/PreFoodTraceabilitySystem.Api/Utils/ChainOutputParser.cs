using System.Text.RegularExpressions;

namespace PreFoodTraceabilitySystem.Api.Utils;

public static class ChainOutputParser
{
    private static readonly Regex[] TxIdPatterns =
    [
        new(@"(?i)\btxid\b\s*[:=]\s*([0-9a-fA-F]{16,})", RegexOptions.Compiled),
        new(@"(?i)\btxid\b\s*\[\s*([0-9a-fA-F]{16,})\s*\]", RegexOptions.Compiled),
        new(@"(?i)\btxid\b[^\r\n\[]{0,40}\[\s*([0-9a-fA-F]{16,})\s*\]", RegexOptions.Compiled),
        new(@"(?i)\btx[_\-\s]*id\b\s*[:=]\s*([0-9a-fA-F]{16,})", RegexOptions.Compiled),
        new(@"(?i)\btx[_\-\s]*id\b\s*\[\s*([0-9a-fA-F]{16,})\s*\]", RegexOptions.Compiled),
        new(@"(?i)\btransaction[_\-\s]*id\b\s*[:=]\s*([0-9a-fA-F]{16,})", RegexOptions.Compiled),
        new(@"(?i)\btransaction[_\-\s]*id\b\s*\[\s*([0-9a-fA-F]{16,})\s*\]", RegexOptions.Compiled),
        new(@"(?i)\btransaction\b[^\r\n]{0,80}?\bid\b[^\r\n]{0,20}?([0-9a-fA-F]{16,})", RegexOptions.Compiled),
        new(@"(?i)\bcommitted\b[^\r\n]{0,120}?([0-9a-fA-F]{16,})", RegexOptions.Compiled),
        new(@"(?i)\bendorse(?:ment)?\b[^\r\n]{0,120}?([0-9a-fA-F]{16,})", RegexOptions.Compiled),
        new(@"(?i)\bstatus\s*\(\s*valid\s*\)[^\r\n]{0,200}?([0-9a-fA-F]{64})", RegexOptions.Compiled),
        new(@"(?i)([0-9a-fA-F]{64})", RegexOptions.Compiled)
    ];

    public static string TryExtractTxId(string output)
    {
        if (string.IsNullOrWhiteSpace(output))
        {
            return string.Empty;
        }

        output = Regex.Replace(output, @"\x1B\[[0-9;]*[A-Za-z]", string.Empty);

        foreach (var pattern in TxIdPatterns)
        {
            var match = pattern.Match(output);
            if (match.Success)
            {
                return match.Groups[1].Value;
            }
        }

        return string.Empty;
    }
}
