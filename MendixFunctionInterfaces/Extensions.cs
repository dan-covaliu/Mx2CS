using System.Collections.Generic;

namespace System
{
    public static class StringExtensions
    {
        public static SortedList<int, char> CharacterMap(this String source, char[] anyOf)
        {
            var result = new SortedList<int, char>();

            BuilfList(source, anyOf, result);
            return result;
        }

        private static void BuilfList(string source, char[] anyOf, SortedList<int, char> result, int start = 0)
        {
            int pos = source.IndexOfAny(anyOf, start);
            if (pos > 0)
            {
                result.Add(pos, source.ToCharArray()[pos]);
                BuilfList(source,anyOf,result, pos+1);
            }
        }
    }
}
