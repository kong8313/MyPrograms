using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Confirmit.CatiInterviewer.Api.xUnitTests.Tools;
using FluentAssertions;

namespace Confirmit.CatiInterviewer.Api.xUnitTests
{
    public static class AssertExtensions
    {
        public static void AssertTable<T>(this IEnumerable<T> actual, TestFormatter formatter, string expected)
        {
            AssertTable(actual.ToArray(), formatter, expected);
        }

        public static void AssertTable<T>(this IList<T> actual, TestFormatter formatter, string expected)
        {
            var actualText = formatter.Format(actual);
            var expectedText = formatter.Format(expected);
            actualText.Should().Be(expectedText);
        }
    }
}
