using System;
using Xunit;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools
{
    public static class AssertEx
    {
        public static void Less<T>(T expected, T actual) where T: IComparable<T>
        {
            Assert.True(actual.CompareTo(expected) < 0);
        }

        public static void More<T>(T expected, T actual) where T: IComparable<T>
        {
            Assert.True(actual.CompareTo(expected) > 0);
        }

        public static void MoreOrEqual(string expected, DateTime actual)
        {
            Assert.True(DateTime.Parse(expected) <= actual);
        }

        public static void Equal(string expected, DateTime actual) =>
            Assert.Equal(DateTime.Parse(expected), actual);
        
        public static void Diff(string expected, DateTime minuend, DateTime subtrahend) =>
            Assert.Equal(TimeSpan.Parse(expected), minuend - subtrahend);

        public static void Diff(string expected, DateTime? minuend, DateTime subtrahend)
        {
            Assert.NotNull(minuend);
            Assert.Equal(TimeSpan.Parse(expected), minuend - subtrahend);
        }
    }
}