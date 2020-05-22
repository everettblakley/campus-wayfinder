using System.Collections.Generic;

namespace WayFinder
{
    /// <summary>
    /// Collection of language extensions
    /// </summary>
    public static class Extensions
    {
        /// <summary>
        /// Converts a <see cref="Dictionary{TKey, TValue}"/> to a <see cref="SortedDictionary{TKey, TValue}"/>
        /// </summary>
        /// <typeparam name="TKey"></typeparam>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="existing"></param>
        /// <returns></returns>
        public static SortedDictionary<TKey, TValue> ToSortedDictionary<TKey, TValue>(this Dictionary<TKey, TValue> existing)
        {
            return new SortedDictionary<TKey, TValue>(existing);
        }
    }
}
