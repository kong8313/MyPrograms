using System;
using System.Collections.Generic;

namespace Confirmit.NetCore.Cati.TestFramework.SystemBuilder
{
    public static class TestContextExtensions
    {
        public static IEnumerable<PersonRef> GetPersons(this TestContext context, params string[] tags)
        {
            var result = new List<PersonRef>();

            foreach (var tag in tags)
            {
                if (!context.Persons.ContainsKey(tag))
                {
                    throw new ArgumentNullException($"Person with tag '{tag}' not found in test context.");
                }
                result.Add(context.Persons[tag]);
            }

            return result;
        }

        public static IEnumerable<PersonGroupRef> GetGroups(this TestContext context, params string[] tags)
        {
            var result = new List<PersonGroupRef>();

            foreach (var tag in tags)
            {
                if (!context.PersonGroups.ContainsKey(tag))
                {
                    throw new ArgumentNullException($"Person group with tag '{tag}' not found in test context.");
                }
                result.Add(context.PersonGroups[tag]);
            }

            return result;
        }
    }
}