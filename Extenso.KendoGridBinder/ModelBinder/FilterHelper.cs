using System.Collections.Specialized;
using Extenso.KendoGridBinder.Containers;
using Extenso.KendoGridBinder.Containers.Json;
using Newtonsoft.Json;

namespace Extenso.KendoGridBinder.ModelBinder;

/// <summary>
/// Reads a Kendo UI grid filter from a query string or from JSON stored in that query string.
/// </summary>
public static class FilterHelper
{
    /// <summary>
    /// Parses the filter from <paramref name="queryString"/>.
    /// </summary>
    /// <param name="queryString">The Kendo query values. A non-empty filter entry is JSON; otherwise indexed filter keys are read when filter[logic] is present.</param>
    /// <returns>The parsed filter, or <see langword="null"/> when no filter is present or the filter entry is empty.</returns>
    public static FilterObjectWrapper Parse(NameValueCollection queryString)
    {
        // If there is a filter query parameter, try to parse the value as json
        if (queryString.AllKeys.Contains("filter"))
        {
            string filterAsJson = queryString["filter"];
            if (!string.IsNullOrEmpty(filterAsJson))
            {
                return GetFilterObjects(filterAsJson);
            }
        }
        else
        {
            // Just get the filters the old way
            string filterLogic = queryString["filter[logic]"];

            if (filterLogic != null)
            {
                var filterKeys = queryString.AllKeys.Where(x => x.StartsWith("filter") && x != "filter[logic]").ToList();
                return GetFilterObjects(queryString, filterKeys, filterLogic);
            }
        }

        return null;
    }

    /*
    "filter":{
        "logic":"and",
        "filters":[
            {
            "field":"LastName",
            "operator":"eq",
            "value":"d"
            },
            {
            "field":"LastName",
            "operator":"eq",
            "value":"ddd"
            },
            {
            "field":"Email",
            "operator":"startswith",
            "value":"d"
            },
            {
            "logic":"or",
            "filters":[
                {
                    "field":"FirstName",
                    "operator":"contains",
                    "value":"s"
                },
                {
                    "field":"FirstName",
                    "operator":"contains",
                    "value":"d"
                }
            ]
            }
        ]
    }
    */

    /// <summary>
    /// Converts a JSON filter tree into the wrapper the grid applies as a where clause.
    /// </summary>
    /// <param name="mainFilter">The root filter. A child whose <see cref="Filter.Logic"/> is and or or becomes one pair, using that child's first and last nested filters.</param>
    /// <returns>A wrapper with the root logic and one <see cref="FilterObject"/> per child, or <see langword="null"/> when <paramref name="mainFilter"/> is <see langword="null"/>.</returns>
    public static FilterObjectWrapper MapRootFilter(Filter mainFilter)
    {
        if (mainFilter != null)
        {
            var filters = new List<FilterObject>();

            foreach (var filter in mainFilter.Filters)
            {
                FilterObject filterObject;
                if (filter.Logic is "or" or "and")
                {
                    var filter1 = filter.Filters.First();
                    filterObject = Map(filter1);

                    var filter2 = filter.Filters.Last();
                    filterObject.Field2 = filter2.Field;
                    filterObject.Operator2 = filter2.Operator;
                    filterObject.Value2 = filter2.Value;
                    filterObject.IgnoreCase2 = filter2.IgnoreCase;
                    filterObject.Logic = filter.Logic;
                }
                else
                {
                    filterObject = Map(filter);
                }

                filters.Add(filterObject);
            }

            return new FilterObjectWrapper { Logic = mainFilter.Logic, FilterObjects = filters };
        }

        return null;
    }

    private static FilterObject Map(Filter filter) => new()
    {
        Field1 = filter.Field,
        Operator1 = filter.Operator,
        Value1 = filter.Value,
        IgnoreCase1 = filter.IgnoreCase,
        Logic = filter.Logic
    };

    // "filter":{"logic":"and","filters":[{"field":"LastName","operator":"contains","value":"s"}]}
    /// <summary>
    /// Deserializes a Kendo filter JSON object and converts it with <see cref="MapRootFilter"/>.
    /// </summary>
    /// <param name="filterAsJson">The JSON object for one filter, including its logic and nested filters.</param>
    /// <returns>The converted filter, or <see langword="null"/> when the JSON deserializes to <see langword="null"/>.</returns>
    public static FilterObjectWrapper GetFilterObjects(string filterAsJson)
    {
        var parseResult = JsonConvert.DeserializeObject<Filter>(filterAsJson);

        return parseResult != null ? MapRootFilter(parseResult) : null;
    }

    private static FilterObjectWrapper GetFilterObjects(NameValueCollection queryString, IList<string> filterKeys, string filterLogic)
    {
        var filters = new List<FilterObject>();

        var fieldKeys = filterKeys.Where(x => x.Contains("field"));

        foreach (int index in GetIndexArr(fieldKeys))
        {
            var group = filterKeys.Where(x => GetFilterIndex(x) == index && !x.Contains("logic")).ToList();
            string field1 = group.First(g => g.Contains("field"));
            string operator1 = group.First(g => g.Contains("operator"));
            string value1 = group.First(g => g.Contains("value"));
            string ignoreCase1 = group.FirstOrDefault(g => g.Contains("ignoreCase"));

            var filterObject = new FilterObject
            {
                Field1 = queryString[field1],
                Operator1 = queryString[operator1],
                Value1 = queryString[value1],
                IgnoreCase1 = ignoreCase1 != null ? queryString[ignoreCase1] : null
            };

            if (group.Count is 6 or 8)
            {
                string field2 = group.Last(g => g.Contains("field"));
                string operator2 = group.Last(g => g.Contains("operator"));
                string value2 = group.Last(g => g.Contains("value"));
                string ignoreCase2 = group.LastOrDefault(g => g.Contains("ignoreCase"));

                filterObject.Field2 = queryString[field2];
                filterObject.Operator2 = queryString[operator2];
                filterObject.Value2 = queryString[value2];
                filterObject.IgnoreCase2 = ignoreCase2 != null ? queryString[ignoreCase2] : null;
                filterObject.Logic = GetFilterLogic(queryString, filterKeys, index, "logic");
            }

            filters.Add(filterObject);
        }

        return new FilterObjectWrapper { Logic = filterLogic, FilterObjects = filters };
    }

    private static IEnumerable<int> GetIndexArr(IEnumerable<string> fieldKeys)
    {
        var list = new List<int>();

        foreach (string fieldKey in fieldKeys)
        {
            int index = GetFilterIndex(fieldKey);

            var existing = list.Where(x => x == index);

            if (!existing.Any())
            {
                list.Add(index);
            }
        }

        return list;
    }

    private static int GetFilterIndex(string qString)
    {
        string[] splitArr = qString.Split('[');

        foreach (string s in splitArr)
        {
            string strippedVal = s.Replace("]", "");
            if (int.TryParse(strippedVal, out int result))
            {
                return result;
            }
        }

        return 0;
    }

    private static string GetFilterLogic(NameValueCollection queryString, IEnumerable<string> filterKeys, int index, string type)
    {
        var fieldKeys = filterKeys.Where(x => x.Contains(type));

        foreach (string fieldKey in fieldKeys)
        {
            int filterIndex = GetFilterIndex(fieldKey);
            if (filterIndex == index)
            {
                return queryString[fieldKey];
            }
        }

        return null;
    }
}