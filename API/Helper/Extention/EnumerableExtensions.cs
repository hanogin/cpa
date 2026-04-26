namespace API.Helper.Extention
{
    using System.Collections.Generic;
    using System.Linq;

    public static class EnumerableExtensions
    {
        public static bool HasElements<T>(this IEnumerable<T> source)
        {
            return source?.Any() ?? false;
        }
    }

}
