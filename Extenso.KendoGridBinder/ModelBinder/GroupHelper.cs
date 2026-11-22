using System.Collections.Specialized;
using System.Text.RegularExpressions;
using Extenso.KendoGridBinder.Containers.Json;
using Newtonsoft.Json;

namespace Extenso.KendoGridBinder.ModelBinder;

/// <summary>
/// Reads Kendo UI grid groups from a query string or from JSON stored in that query string.
/// </summary>
public static class GroupHelper
{
    private static readonly Regex GroupRegex = new(@"^group\[(\d*)\]\[(field|dir)\]$", RegexOptions.IgnoreCase);
    private static readonly Regex GroupAggregateRegex = new(@"^group\[(\d*)\]\[aggregates\]\[(\d*)\]\[(field|aggregate)\]$", RegexOptions.IgnoreCase);

    /// <summary>
    /// Parses the groups from <paramref name="queryString"/>.
    /// </summary>
    /// <param name="queryString">The Kendo query values. A non-empty group entry is a JSON array; otherwise keys that start with group supply the field, direction, and aggregates.</param>
    /// <returns>The groups, or <see langword="null"/> when no group is present, the JSON is empty, or the parsed list is empty.</returns>
    public static IEnumerable<GroupObject> Parse(NameValueCollection queryString)
    {
        // If there is a group query parameter, try to parse the value as json
        if (queryString.AllKeys.Contains("group"))
        {
            string groupAsJson = queryString["group"];
            if (!string.IsNullOrEmpty(groupAsJson))
            {
                return GetGroupObjects(groupAsJson);
            }
        }
        else
        {
            // Just get the groups the old way
            return GetGroupObjects(queryString, queryString.AllKeys.Where(k => k.StartsWith("group")));
        }

        return null;
    }

    /// <summary>
    /// Returns <paramref name="groups"/> when it contains at least one group.
    /// </summary>
    /// <param name="groups">The groups deserialized from JSON.</param>
    /// <returns><paramref name="groups"/> materialized to a list, or <see langword="null"/> when <paramref name="groups"/> is <see langword="null"/> or empty.</returns>
    public static IEnumerable<GroupObject> Map(IEnumerable<GroupObject> groups)
    {
        if (groups == null)
        {
            return null;
        }

        var enumerable = groups as IList<GroupObject> ?? groups.ToList();
        return enumerable.Any() ? enumerable : null;
    }

    private static IEnumerable<GroupObject> GetGroupObjects(string groupAsJson)
    {
        var result = JsonConvert.DeserializeObject<List<GroupObject>>(groupAsJson);

        return Map(result);
    }

    private static IEnumerable<GroupObject> GetGroupObjects(NameValueCollection queryString, IEnumerable<string> requestKeys)
    {
        var result = new Dictionary<int, GroupObject>();

        var enumerable = requestKeys as IList<string> ?? requestKeys.ToList();
        foreach (var x in enumerable
            .Select(k => new { Key = k, Match = GroupRegex.Match(k) })
            .Where(x => x.Match.Success)
        )
        {
            int groupId = int.Parse(x.Match.Groups[1].Value);
            if (!result.ContainsKey(groupId))
            {
                result.Add(groupId, new GroupObject());
            }

            string value = queryString[x.Key];
            if (x.Key.Contains("field"))
            {
                result[groupId].Field = value;
            }
            if (x.Key.Contains("dir"))
            {
                result[groupId].Direction = !string.IsNullOrEmpty(value) ? value : "asc";
            }
        }

        foreach (var groupObject in result)
        {
            var aggregates = new Dictionary<int, AggregateObject>();
            string aggregateKey = $"group[{groupObject.Key}][aggregates]";

            foreach (var x in enumerable
                .Where(k => k.StartsWith(aggregateKey))
                .Select(k => new { Key = k, Match = GroupAggregateRegex.Match(k) })
                .Where(x => x.Match.Success)
                )
            {
                int aggregateId = int.Parse(x.Match.Groups[2].Value);
                if (!aggregates.ContainsKey(aggregateId))
                {
                    aggregates.Add(aggregateId, new AggregateObject());
                }

                string value = queryString[x.Key];
                if (x.Key.Contains("field"))
                {
                    aggregates[aggregateId].Field = value;
                }
                if (x.Key.Contains("aggregate"))
                {
                    aggregates[aggregateId].Aggregate = value;
                }
            }

            groupObject.Value.AggregateObjects = aggregates.Values.ToList();
        }

        return result.Any() ? result.Values.ToList() : null;
    }
}