using System;
using System.Collections.Generic;
using System.Linq;

namespace TextUtilities
{

    public static class SearchExtensions
    {

        public static string NormalizeText(this string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;

            input = input.ToLower();
            var cyrillicToLatin = new Dictionary<string, string>
            {
                {"а", "a"}, {"б", "b"}, {"в", "v"}, {"г", "g"}, {"д", "d"},
                {"е", "e"}, {"ж", "zh"}, {"з", "z"}, {"и", "i"}, {"й", "y"},
                {"к", "k"}, {"л", "l"}, {"м", "m"}, {"н", "n"}, {"о", "o"},
                {"п", "p"}, {"р", "r"}, {"с", "s"}, {"т", "t"}, {"у", "u"},
                {"ф", "f"}, {"х", "h"}, {"ц", "ts"}, {"ч", "ch"}, {"ш", "sh"},
                {"щ", "sht"}, {"ъ", "a"}, {"ь", "y"}, {"ю", "yu"}, {"я", "ya"}
            };

            foreach (var pair in cyrillicToLatin)
                input = input.Replace(pair.Key, pair.Value);

            return input;
        }

        public static int GetLevenshteinDistance(string source, string target)
        {
            if (string.IsNullOrEmpty(source)) return target?.Length ?? 0;
            if (string.IsNullOrEmpty(target)) return source.Length;

            int[,] distances = new int[source.Length + 1, target.Length + 1];

            for (int i = 0; i <= source.Length; distances[i, 0] = i++) { }
            for (int j = 0; j <= target.Length; distances[0, j] = j++) { }

            for (int i = 1; i <= source.Length; i++)
            {
                for (int j = 1; j <= target.Length; j++)
                {
                    int cost = (target[j - 1] == source[i - 1]) ? 0 : 1;
                    distances[i, j] = Math.Min(
                        Math.Min(distances[i - 1, j] + 1, distances[i, j - 1] + 1),
                        distances[i - 1, j - 1] + cost);
                }
            }
            return distances[source.Length, target.Length];
        }


        public static IEnumerable<T> SmartSearch<T>(
            this IEnumerable<T> sourceList,
            Func<T, string> propertySelector,
            string query,
            int maxTyposAllowed = 2)
        {
            if (string.IsNullOrWhiteSpace(query)) return sourceList;

            string normalizedQuery = query.NormalizeText();

            return sourceList.Where(item =>
            {
                string propertyValue = propertySelector(item);
                if (string.IsNullOrWhiteSpace(propertyValue)) return false;

                string normalizedValue = propertyValue.NormalizeText();

                if (normalizedValue.Contains(normalizedQuery)) return true;

                var words = normalizedValue.Split(
                    new[] { ' ', '.', ',', '-' },
                    StringSplitOptions.RemoveEmptyEntries);

                foreach (var word in words)
                {
                    if (GetLevenshteinDistance(word, normalizedQuery) <= maxTyposAllowed)
                        return true;
                }
                return false;
            });
        }
    }
}