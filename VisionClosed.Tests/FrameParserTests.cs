using System.Collections.Generic;
using Xunit;

namespace VisionClosed.Tests
{
    public class FrameParserTests
    {
        // ── Normalize ──

        [Fact]
        public void Normalize_ConvertsFullWidthPunctuation()
        {
            string input = "1，2；3：4＝5（6）7";
            string expected = "1,2;3:4=5(6)7";
            Assert.Equal(expected, FrameParser.Normalize(input));
        }

        [Fact]
        public void Normalize_NoChange_AsciiOnly()
        {
            string input = "1,2;3:4=5(6)7";
            Assert.Equal(input, FrameParser.Normalize(input));
        }

        // ── Numbers ──

        [Fact]
        public void Numbers_ExtractsIntegers()
        {
            var result = FrameParser.Numbers("a1b23c-45");
            Assert.Equal(new[] { "1", "23", "-45" }, result);
        }

        [Fact]
        public void Numbers_ExtractsDecimals()
        {
            var result = FrameParser.Numbers("x=1.5,y=-2.3,z=0.7");
            Assert.Equal(new[] { "1.5", "-2.3", "0.7" }, result);
        }

        [Fact]
        public void Numbers_EmptyString_ReturnsEmpty()
        {
            var result = FrameParser.Numbers("");
            Assert.Empty(result);
        }

        [Fact]
        public void Numbers_NoDigits_ReturnsEmpty()
        {
            var result = FrameParser.Numbers("abc");
            Assert.Empty(result);
        }

        // ── ToVisible ──

        [Fact]
        public void ToVisible_ConvertsControlChars()
        {
            string input = "a\r\nb\tc";
            string expected = "a\\r\\nb\\tc";
            Assert.Equal(expected, FrameParser.ToVisible(input));
        }

        [Fact]
        public void ToVisible_NormalChars_Unchanged()
        {
            Assert.Equal("hello", FrameParser.ToVisible("hello"));
        }

        // ── ToText ──

        [Fact]
        public void ToText_ConvertsWhitespace()
        {
            string input = "a\r\nb\tc d";
            string expected = "a\\r\\nb\\tc（空格）d";
            Assert.Equal(expected, FrameParser.ToText(input));
        }

        [Fact]
        public void ToText_Null_ReturnsEmpty()
        {
            Assert.Equal("", FrameParser.ToText(null));
        }

        // ── BuildVisionFrame ──

        [Fact]
        public void BuildVisionFrame_LessThan2_ReturnsEmpty()
        {
            var values = new List<double> { 1.0 };
            var frame = FrameParser.BuildVisionFrame(values);
            Assert.Equal(0f, frame.X1);
            Assert.Equal(0f, frame.Y1);
            Assert.False(frame.HasPoint2);
        }

        [Fact]
        public void BuildVisionFrame_2Values_OnlyPoint1()
        {
            var values = new List<double> { 1.5, 2.5 };
            var frame = FrameParser.BuildVisionFrame(values);
            Assert.Equal(1.5f, frame.X1);
            Assert.Equal(2.5f, frame.Y1);
            Assert.False(frame.HasPoint2);
            Assert.Equal(0, frame.Flag);
        }

        [Fact]
        public void BuildVisionFrame_3Values_Point1WithAngle()
        {
            var values = new List<double> { 1.0, 2.0, 3.0 };
            var frame = FrameParser.BuildVisionFrame(values);
            Assert.Equal(1.0f, frame.X1);
            Assert.Equal(2.0f, frame.Y1);
            Assert.Equal(3.0f, frame.A1);
            Assert.False(frame.HasPoint2);
        }

        [Fact]
        public void BuildVisionFrame_4Values_TwoPointsNoAngle()
        {
            var values = new List<double> { 1.0, 2.0, 3.0, 4.0 };
            var frame = FrameParser.BuildVisionFrame(values);
            Assert.Equal(1.0f, frame.X1);
            Assert.Equal(2.0f, frame.Y1);
            Assert.Equal(3.0f, frame.X2);
            Assert.Equal(4.0f, frame.Y2);
            Assert.True(frame.HasPoint2);
        }

        [Fact]
        public void BuildVisionFrame_5Values_TwoPointsOneAngle()
        {
            var values = new List<double> { 1.0, 2.0, 3.0, 4.0, 5.0 };
            var frame = FrameParser.BuildVisionFrame(values);
            Assert.Equal(1.0f, frame.X1);
            Assert.Equal(2.0f, frame.Y1);
            Assert.Equal(3.0f, frame.A1);
            Assert.Equal(4.0f, frame.X2);
            Assert.Equal(5.0f, frame.Y2);
            Assert.True(frame.HasPoint2);
        }

        [Fact]
        public void BuildVisionFrame_6Values_TwoPointsTwoAngles()
        {
            var values = new List<double> { 1.0, 2.0, 3.0, 4.0, 5.0, 6.0 };
            var frame = FrameParser.BuildVisionFrame(values);
            Assert.Equal(1.0f, frame.X1);
            Assert.Equal(2.0f, frame.Y1);
            Assert.Equal(3.0f, frame.A1);
            Assert.Equal(4.0f, frame.X2);
            Assert.Equal(5.0f, frame.Y2);
            Assert.Equal(6.0f, frame.A2);
            Assert.True(frame.HasPoint2);
            Assert.Equal(0, frame.Flag);
        }

        [Fact]
        public void BuildVisionFrame_7Values_FullFrame()
        {
            var values = new List<double> { 1.0, 2.0, 3.0, 4.0, 5.0, 6.0, 7.0 };
            var frame = FrameParser.BuildVisionFrame(values);
            Assert.Equal(1.0f, frame.X1);
            Assert.Equal(2.0f, frame.Y1);
            Assert.Equal(3.0f, frame.A1);
            Assert.Equal(4.0f, frame.X2);
            Assert.Equal(5.0f, frame.Y2);
            Assert.Equal(6.0f, frame.A2);
            Assert.Equal(7, frame.Flag);
            Assert.True(frame.HasPoint2);
        }

        [Fact]
        public void BuildVisionFrame_MoreThan7Values_StillFullFrame()
        {
            var values = new List<double> { 1.0, 2.0, 3.0, 4.0, 5.0, 6.0, 7.0, 8.0, 9.0 };
            var frame = FrameParser.BuildVisionFrame(values);
            Assert.Equal(1.0f, frame.X1);
            Assert.Equal(7, frame.Flag);
            Assert.True(frame.HasPoint2);
        }
    }
}
