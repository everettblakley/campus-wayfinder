namespace WayFinder
{
    /// <summary>
    /// Collection of methods to help with strings
    /// </summary>
    public static class StringHelpers
    {
        /// <summary>
        /// Return the input string wrapped in single quotes
        /// </summary>
        /// <param name="inputString"></param>
        /// <returns></returns>
        public static string WrapInSingleQuotes(string inputString) => "'" + inputString + "'";

        /// <summary>
        /// Replaces any single quotes (') with the escaped version ('')
        /// </summary>
        /// <param name="inputString"></param>
        /// <returns></returns>
        public static string EscapeSingleQuotedString(string inputString) => inputString.Replace("'", "''");
    }
}
