using System.Collections.Generic;

namespace cAlgo.Ct.Core
{
    // Parses a comma separated list of non-negative integers. Null when nothing valid is found.
    public static class NumberListParser
    {
        public static int[] Parse(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return null;

            var result = new List<int>();
            foreach (var part in input.Split(','))
            {
                if (int.TryParse(part.Trim(), out int val) && val >= 0)
                    result.Add(val);
            }
            return result.Count > 0 ? result.ToArray() : null;
        }
    }
}