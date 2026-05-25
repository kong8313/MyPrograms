using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using Confirmit.NetCore.Cati.TestFramework;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Tools
{
    public class TestFormatter
    {
        private readonly TestContext _context;

        public TestFormatter(TestContext context)
        {
            _context = context;
        }


        /// <summary>
        /// The method allow to resolve following constructions in text based on 
        /// </summary>
        /// <param name="expected"></param>
        /// <returns></returns>
        public string Format(string expected)
        {
            // This used to find and parse following construnctions: {  tag:filed }
            // where ':field' is optional
            var pattern = new Regex(@"{[\s]*(?<content>(?<tag>[\w\.]+)(:(?<field>[\w]+))?)[\s]*}");

            var cache = new Dictionary<string, string>();
            var controllers = _context.GetAll().ToArray();

            expected = pattern.Replace(expected, (match) =>
            {
                var content = match.Groups["content"].Value;
                string result;

                if (!cache.TryGetValue(content, out result))
                {
                    var tag = match.Groups["tag"].Value;
                    string field = match.Groups["field"].Value;

                    var controller = controllers.FirstOrDefault(x => x.Tag == tag);
                    if (controller == null)
                        throw new Exception($"Controller with Tag='{tag}' not found.");

                    if (String.IsNullOrEmpty(field))
                    {
                        result = controller.TextualId.ToString();
                    }
                    else
                    {
                        var value = controller.Model.GetType().GetProperty(field).GetValue(controller.Model);
                        result = value == null ? "<NULL>" : value.ToString();
                    }

                    cache[content] = result;
                }

                return new String(' ', Math.Max(0, match.Value.Length - result.Length)) + result;
            });
            return expected;
        }

        public string Format<T>(IList<T> items)
        {
            var type = typeof(T);

            var fields = type.GetFields(BindingFlags.Public | BindingFlags.GetField | BindingFlags.Instance);
            var properties = type.GetProperties(BindingFlags.Public | BindingFlags.GetProperty | BindingFlags.Instance);

            var data = new List<List<string>>();

            data.AddRange(
                fields.Select(
                    field => new[] { field.Name }.Concat(items.Select(item => FromatValue(field.GetValue(item)))).ToList()));

            data.AddRange(
                properties.Select(
                    property => new[] { property.Name }.Concat(items.Select(item => FromatValue(property.GetValue(item)))).ToList()));

            var sizes = data.Select(column => column.Max(x => x.Length)).Select(l => l + 1).ToArray();

            var result = new StringBuilder();

            for (int r = 0; r < items.Count + 1; r++)
            {
                result.AppendLine();
                for (int c = 0; c < sizes.Length; c++)
                {
                    var value = data[c][r];
                    result.Append(new string(' ', sizes[c] - value.Length));
                    result.Append(value);
                }
            }

            return result.ToString();
        }

        private string FromatValue(object value)
        {
            if (value == null)
                return "<NULL>";
            if (value is DateTime)
            {
                var result = ((DateTime)value).ToString("M/dd/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

                return result;
            }

            return value.ToString();
        }
    }
}
