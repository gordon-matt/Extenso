using System.Collections.Specialized;
using Extenso.KendoGridBinder.Containers;
using Extenso.KendoGridBinder.Containers.Json;
using Newtonsoft.Json;

namespace Extenso.KendoGridBinder.ModelBinder;

/// <summary>
/// Reads Kendo UI grid sorts from a query string or from JSON stored in that query string.
/// </summary>
public static class SortHelper
{
    /// <summary>
    /// Parses the sorts from <paramref name="queryString"/>.
    /// </summary>
    /// <param name="queryString">The Kendo query values. A non-empty sort entry is a JSON array; otherwise keys that start with sort are read.</param>
    /// <returns>
    /// The sorts in query order.
    /// An empty JSON array produces an empty sequence.
    /// Returns <see langword="null"/> when the sort entry is missing or empty and no indexed sort keys are present.
    /// </returns>
    public static IEnumerable<SortObject> Parse(NameValueCollection queryString)
    {
        // If there is a sort query parameter, try to parse the value as json
        if (queryString.AllKeys.Contains("sort"))
        {
            string sortAsJson = queryString["sort"];
            if (!string.IsNullOrEmpty(sortAsJson))
            {
                return GetSortObjects(sortAsJson);
            }
        }
        else
        {
            // Just get the sort the old way
            return GetSortObjects(queryString, queryString.AllKeys.Where(k => k.StartsWith("sort")));
        }

        return null;
    }

    private static IEnumerable<SortObject> GetSortObjects(string sortAsJson)
    {
        var result = JsonConvert.DeserializeObject<IEnumerable<Sort>>(sortAsJson);

        return result != null ? Map(result) : null;
    }

    /// <summary>
    /// Copies <see cref="Sort.Field"/> and <see cref="Sort.Dir"/> into sort objects. The compare payload is not copied.
    /// </summary>
    /// <param name="sort">The JSON sort descriptors.</param>
    /// <returns>One <see cref="SortObject"/> per descriptor, or <see langword="null"/> when <paramref name="sort"/> is <see langword="null"/>.</returns>
    public static IEnumerable<SortObject> Map(IEnumerable<Sort> sort) => sort?.Select(s => new SortObject(s.Field, s.Dir));

    /// <summary>
    /// Pairs indexed field keys with direction keys from a Kendo query string.
    /// </summary>
    /// <param name="queryValues">The query values that contain the field names and directions.</param>
    /// <param name="sortKeys">The keys that belong to the sort, including the field and dir entries.</param>
    /// <returns>The sorts in field-key order, or <see langword="null"/> when <paramref name="sortKeys"/> contains no field entry.</returns>
    public static IEnumerable<SortObject> GetSortObjects(NameValueCollection queryValues, IEnumerable<string> sortKeys)
    {
        var list = new List<SortObject>();

        var enumerable = sortKeys as IList<string> ?? sortKeys.ToList();
        var fields = enumerable.Where(sk => sk.Contains("field")).Select(x => queryValues[x]).ToList();
        var directions = enumerable.Where(sk => sk.Contains("dir")).Select(x => queryValues[x]).ToList();

        foreach (string field in fields)
        {
            int index = fields.IndexOf(field);
            string direction = directions[index];
            var obj = new SortObject(field, direction);
            list.Add(obj);
        }

        return list.Any() ? list : null;
    }
}