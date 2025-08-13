using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace PasteToFile.Savers
{
    static class FileSavers
    {
        private static readonly IDictionary<string, IFileSaver> AllSavers = new SortedDictionary<string, IFileSaver>();

        static FileSavers()
        {
            var saverTypes = Assembly.GetExecutingAssembly().GetTypes()
                .Where(t => t.IsClass && !t.IsAbstract && typeof(IFileSaver).IsAssignableFrom(t));

            foreach (var type in saverTypes)
            {
                var saver = (IFileSaver)Activator.CreateInstance(type);
                if (saver != null)
                {
                    AllSavers.Add(saver.Name, saver);
                }
            }
        }

        public static IFileSaver ByName(string name)
        {
            return AllSavers.TryGetValue(name, out IFileSaver result) ? result : null;
        }

        public static IEnumerable<IFileSaver> GetAllFileSavers()
        {
            return AllSavers.Values;
        }
    }
}
