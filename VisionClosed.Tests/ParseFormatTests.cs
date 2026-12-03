using Xunit;

namespace VisionClosed.Tests
{
    public class ParseFormatTests
    {
        // ── IsAuto ──

        [Fact]
        public void IsAuto_AllEmpty_ReturnsTrue()
        {
            var pf = new ParseFormat { XPrefix = "", Sep = "", Suffix = "" };
            Assert.True(pf.IsAuto);
        }

        [Fact]
        public void IsAuto_AnySet_ReturnsFalse()
        {
            Assert.False(new ParseFormat { XPrefix = "X", Sep = "", Suffix = "" }.IsAuto);
            Assert.False(new ParseFormat { XPrefix = "", Sep = ",", Suffix = "" }.IsAuto);
            Assert.False(new ParseFormat { XPrefix = "", Sep = "", Suffix = ";" }.IsAuto);
        }

        // ── SuffixIsLineBreak ──

        [Fact]
        public void SuffixIsLineBreak_ReturnsTrue_ForLineBreaks()
        {
            Assert.True(new ParseFormat { Suffix = "\r\n" }.SuffixIsLineBreak);
            Assert.True(new ParseFormat { Suffix = "\n" }.SuffixIsLineBreak);
            Assert.True(new ParseFormat { Suffix = "\r" }.SuffixIsLineBreak);
        }

        [Fact]
        public void SuffixIsLineBreak_ReturnsFalse_ForNonLineBreaks()
        {
            Assert.False(new ParseFormat { Suffix = ";" }.SuffixIsLineBreak);
            Assert.False(new ParseFormat { Suffix = "" }.SuffixIsLineBreak);
        }

        // ── Decode ──

        [Fact]
        public void Decode_Null_ReturnsEmpty()
        {
            Assert.Equal("", ParseFormat.Decode(null));
        }

        [Theory]
        [InlineData("（无）", "")]
        [InlineData("(无)", "")]
        [InlineData("无", "")]
        public void Decode_Wu_ReturnsEmpty(string input, string expected)
        {
            Assert.Equal(expected, ParseFormat.Decode(input));
        }

        [Theory]
        [InlineData("（空格）", " ")]
        [InlineData("(空格)", " ")]
        public void Decode_Space_ReturnsSpace(string input, string expected)
        {
            Assert.Equal(expected, ParseFormat.Decode(input));
        }

        [Theory]
        [InlineData("（Tab）", "\t")]
        [InlineData("(Tab)", "\t")]
        public void Decode_Tab_ReturnsTab(string input, string expected)
        {
            Assert.Equal(expected, ParseFormat.Decode(input));
        }

        [Theory]
        [InlineData("\\r\\n", "\r\n")]
        [InlineData("\\n", "\n")]
        [InlineData("\\r", "\r")]
        [InlineData("\\t", "\t")]
        public void Decode_EscapeSequences(string input, string expected)
        {
            Assert.Equal(expected, ParseFormat.Decode(input));
        }

        [Fact]
        public void Decode_PlainText_ReturnsAsIs()
        {
            Assert.Equal(";", ParseFormat.Decode(";"));
            Assert.Equal(",", ParseFormat.Decode(","));
        }

        // ── SplitFrames ──

        [Fact]
        public void SplitFrames_EmptyLine_ReturnsEmpty()
        {
            var pf = new ParseFormat { Suffix = ";" };
            Assert.Empty(pf.SplitFrames("", false));
            Assert.Empty(pf.SplitFrames("   ", false));
        }

        [Fact]
        public void SplitFrames_NoSuffix_ReturnsWholeLine()
        {
            var pf = new ParseFormat { Suffix = "" };
            var result = pf.SplitFrames("1.0,2.0", false);
            Assert.Single(result);
            Assert.Equal("1.0,2.0", result[0]);
        }

        [Fact]
        public void SplitFrames_LineBreakSuffix_ReturnsWholeLine()
        {
            var pf = new ParseFormat { Suffix = "\r\n" };
            var result = pf.SplitFrames("1.0,2.0\r\n", false);
            Assert.Single(result);
        }

        [Fact]
        public void SplitFrames_WithSuffix_SplitsMultiple()
        {
            var pf = new ParseFormat { Suffix = ";" };
            var result = pf.SplitFrames("1.0,2.0;3.0,4.0;", false);
            Assert.Equal(2, result.Length);
            Assert.Equal("1.0,2.0", result[0]);
            Assert.Equal("3.0,4.0", result[1]);
        }

        [Fact]
        public void SplitFrames_Strict_DropsIncompleteFrame()
        {
            var pf = new ParseFormat { Suffix = ";" };
            var result = pf.SplitFrames("1.0,2.0;3.0,4.0", strict: true);
            // "3.0,4.0" 没有后缀结尾，严格模式丢弃
            Assert.Single(result);
            Assert.Equal("1.0,2.0", result[0]);
        }

        [Fact]
        public void SplitFrames_NonStrict_KeepsIncompleteFrame()
        {
            var pf = new ParseFormat { Suffix = ";" };
            var result = pf.SplitFrames("1.0,2.0;3.0,4.0", strict: false);
            Assert.Equal(2, result.Length);
        }

        // ── Tokens ──

        [Fact]
        public void Tokens_AutoMode_SplitsByCommonSeparators()
        {
            var pf = new ParseFormat();
            var result = pf.Tokens("1.0,2.0 3.0;4.0", strict: false);
            Assert.Equal(4, result.Length);
        }

        [Fact]
        public void Tokens_WithSep_SplitsByConfiguredSeparator()
        {
            var pf = new ParseFormat { Sep = "," };
            var result = pf.Tokens("1.0,2.0,3.0", strict: false);
            Assert.Equal(3, result.Length);
        }

        [Fact]
        public void Tokens_WithXPrefix_StripsPrefix()
        {
            var pf = new ParseFormat { XPrefix = "DATA:", Sep = "," };
            var result = pf.Tokens("DATA:1.0,2.0,3.0", strict: false);
            Assert.Equal(3, result.Length);
            Assert.Equal("1.0", result[0]);
        }

        [Fact]
        public void Tokens_StrictMode_NoSep_ReturnsEmpty()
        {
            var pf = new ParseFormat { XPrefix = "" };
            var result = pf.Tokens("1.0 2.0", strict: true);
            Assert.Empty(result);
        }

        [Fact]
        public void Tokens_StrictMode_XPrefixMismatch_ReturnsEmpty()
        {
            var pf = new ParseFormat { XPrefix = "X:", Sep = "," };
            var result = pf.Tokens("1.0,2.0", strict: true);
            Assert.Empty(result);
        }

        [Fact]
        public void Tokens_NumericPrefixProtection_DoesNotTruncate()
        {
            // 前缀误填为数字字符 "1"，报文 "12.702,13.571"
            // 不应把 12.702 截成 2.702
            var pf = new ParseFormat { XPrefix = "1", Sep = "," };
            var result = pf.Tokens("12.702,13.571", strict: false);
            Assert.Equal("12.702", result[0]);
        }

        [Fact]
        public void Tokens_NumericPrefixProtection_StrictMode_ReturnsEmpty()
        {
            var pf = new ParseFormat { XPrefix = "1", Sep = "," };
            var result = pf.Tokens("12.702,13.571", strict: true);
            Assert.Empty(result);
        }
    }
}
