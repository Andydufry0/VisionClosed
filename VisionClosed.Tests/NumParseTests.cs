using System.Collections.Generic;
using Xunit;

namespace VisionClosed.Tests
{
    public class NumParseTests
    {
        [Fact]
        public void Try_ValidInteger_ReturnsTrue()
        {
            Assert.True(NumParse.Try("42", out double v));
            Assert.Equal(42.0, v);
        }

        [Fact]
        public void Try_ValidDecimal_ReturnsTrue()
        {
            Assert.True(NumParse.Try("3.14", out double v));
            Assert.Equal(3.14, v);
        }

        [Fact]
        public void Try_NegativeNumber_ReturnsTrue()
        {
            Assert.True(NumParse.Try("-5.5", out double v));
            Assert.Equal(-5.5, v);
        }

        [Fact]
        public void Try_WithWhitespace_ReturnsTrue()
        {
            Assert.True(NumParse.Try("  123  ", out double v));
            Assert.Equal(123.0, v);
        }

        [Fact]
        public void Try_Null_ReturnsFalse()
        {
            Assert.False(NumParse.Try(null, out _));
        }

        [Fact]
        public void Try_EmptyString_ReturnsFalse()
        {
            Assert.False(NumParse.Try("", out _));
        }

        [Fact]
        public void Try_InvalidString_ReturnsFalse()
        {
            Assert.False(NumParse.Try("abc", out _));
        }

        [Fact]
        public void Try_NaN_ReturnsFalse()
        {
            Assert.False(NumParse.Try("NaN", out _));
        }

        [Fact]
        public void Try_Infinity_ReturnsFalse()
        {
            Assert.False(NumParse.Try("Infinity", out _));
            Assert.False(NumParse.Try("-Infinity", out _));
        }

        [Fact]
        public void Try_ScientificNotation_ReturnsTrue()
        {
            Assert.True(NumParse.Try("1.5e-3", out double v));
            Assert.Equal(0.0015, v, 6);
        }

        [Fact]
        public void FromDict_KeyExists_ReturnsTrue()
        {
            var dict = new Dictionary<string, string> { { "key", "123.45" } };
            Assert.True(NumParse.FromDict(dict, "key", out double v));
            Assert.Equal(123.45, v);
        }

        [Fact]
        public void FromDict_KeyMissing_ReturnsFalse()
        {
            var dict = new Dictionary<string, string>();
            Assert.False(NumParse.FromDict(dict, "key", out _));
        }

        [Fact]
        public void FromDict_InvalidValue_ReturnsFalse()
        {
            var dict = new Dictionary<string, string> { { "key", "not-a-number" } };
            Assert.False(NumParse.FromDict(dict, "key", out _));
        }
    }
}
