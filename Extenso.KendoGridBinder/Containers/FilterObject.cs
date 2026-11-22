using System.Globalization;
using System.Reflection;

namespace Extenso.KendoGridBinder.Containers;

/// <summary>
/// One Kendo filter comparison, or a pair of comparisons joined by <see cref="Logic"/>.
/// </summary>
/// <remarks>
/// <see cref="GetExpression1{TEntity}"/> and <see cref="GetExpression2{TEntity}"/> recognize the operators eq, neq, contains, doesnotcontain, startswith, endswith, gte, gt, lte, and lt.
/// Any other operator produces an empty string. The match is case-sensitive.
/// String fields are always compared with ToLower, the value is quoted and lowercased, and a null check is added. <see cref="IgnoreCase1"/> and <see cref="IgnoreCase2"/> are not read.
/// <see cref="DateTime"/> values are parsed with the en-US culture after any GMT suffix is removed, and only the date is emitted. A value that is not a date in that culture throws <see cref="FormatException"/>.
/// </remarks>
public class FilterObject
{
    /// <summary>
    /// Gets or sets the field name for the first comparison.
    /// </summary>
    public string Field1 { get; set; }
    /// <summary>
    /// Gets or sets the Kendo operator for the first comparison, such as eq or contains.
    /// </summary>
    public string Operator1 { get; set; }
    /// <summary>
    /// Gets or sets the comparison value for the first field, as text.
    /// </summary>
    public string Value1 { get; set; }
    /// <summary>
    /// Gets or sets the ignore-case flag carried from the Kendo filter for the first comparison. Expression generation does not read it.
    /// </summary>
    public string IgnoreCase1 { get; set; }

    /// <summary>
    /// Gets or sets the field name for the second comparison. <see cref="IsConjugate"/> is <see langword="true"/> when this is not <see langword="null"/>.
    /// </summary>
    public string Field2 { get; set; }
    /// <summary>
    /// Gets or sets the Kendo operator for the second comparison.
    /// </summary>
    public string Operator2 { get; set; }
    /// <summary>
    /// Gets or sets the comparison value for the second field, as text.
    /// </summary>
    public string Value2 { get; set; }
    /// <summary>
    /// Gets or sets the ignore-case flag carried from the Kendo filter for the second comparison. Expression generation does not read it.
    /// </summary>
    public string IgnoreCase2 { get; set; }

    /// <summary>
    /// Gets or sets the combinator that joins the two comparisons when this filter is a pair, such as and or or.
    /// </summary>
    public string Logic { get; set; }

    /// <summary>
    /// Gets a value indicating whether this filter contains a second comparison.
    /// </summary>
    public bool IsConjugate => Field2 != null;

    /// <summary>
    /// Gets the dynamic LINQ operator for <see cref="Logic"/>: &amp;&amp; when the logic is and, || when it is or, and <see langword="null"/> for any other value.
    /// </summary>
    public string LogicToken => Logic switch
    {
        "and" => "&&",
        "or" => "||",
        _ => null,
    };

    private string GetPropertyType(Type type, string field)
    {
        foreach (string part in field.Split('.'))
        {
            if (type == null)
            {
                return null;
            }

            var info = type.GetTypeInfo().GetProperty(part);
            if (info == null)
            {
                return null;
            }

            type = info.PropertyType;
        }

        bool bIsGenericOrNullable = type.GetTypeInfo().IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>);

        return bIsGenericOrNullable ? type.GetGenericArguments()[0].Name.ToLower() : type.Name.ToLower();
    }

    /// <summary>
    /// Builds the dynamic LINQ predicate for the first comparison, using the property types of <typeparamref name="TEntity"/>.
    /// </summary>
    /// <typeparam name="TEntity">The entity whose property types decide how <see cref="Value1"/> is formatted.</typeparam>
    /// <returns>A parenthesized dynamic LINQ comparison, or an empty string when <see cref="Operator1"/> is not recognized.</returns>
    public string GetExpression1<TEntity>() => GetExpression<TEntity>(Field1, Operator1, Value1, IgnoreCase1);

    /// <summary>
    /// Builds the dynamic LINQ predicate for the second comparison, using the property types of <typeparamref name="TEntity"/>.
    /// </summary>
    /// <typeparam name="TEntity">The entity whose property types decide how <see cref="Value2"/> is formatted.</typeparam>
    /// <returns>A parenthesized dynamic LINQ comparison, or an empty string when <see cref="Operator2"/> is not recognized.</returns>
    public string GetExpression2<TEntity>() => GetExpression<TEntity>(Field2, Operator2, Value2, IgnoreCase2);

    private string GetExpression<TEntity>(string field, string op, string param, string ignoreCase)
    {
        string dataType = GetPropertyType(typeof(TEntity), field);
        string caseMod = string.Empty;
        string nullCheck = string.Empty;

        if (dataType == "string")
        {
            param = @"""" + param.ToLower() + @"""";
            caseMod = ".ToLower()"; // always ignore case
            nullCheck = $"{field} != null && ";
        }

        if (dataType == "datetime")
        {
            int i = param.IndexOf("GMT", StringComparison.Ordinal);
            if (i > 0)
            {
                param = param[..i];
            }
            var date = DateTime.Parse(param, new CultureInfo("en-US"));

            string str = $"DateTime({date.Year}, {date.Month}, {date.Day})";
            param = str;
        }

        string exStr = op switch
        {
            "eq" => string.Format("({3}{0}{2} == {1})", field, param, caseMod, nullCheck),
            "neq" => string.Format("({3}{0}{2} != {1})", field, param, caseMod, nullCheck),
            "contains" => string.Format("({3}{0}{2}.Contains({1}))", field, param, caseMod, nullCheck),
            "doesnotcontain" => string.Format("({3}!{0}{2}.Contains({1}))", field, param, caseMod, nullCheck),
            "startswith" => string.Format("({3}{0}{2}.StartsWith({1}))", field, param, caseMod, nullCheck),
            "endswith" => string.Format("({3}{0}{2}.EndsWith({1}))", field, param, caseMod, nullCheck),
            "gte" => string.Format("({3}{0}{2} >= {1})", field, param, caseMod, nullCheck),
            "gt" => string.Format("({3}{0}{2} > {1})", field, param, caseMod, nullCheck),
            "lte" => string.Format("({3}{0}{2} <= {1})", field, param, caseMod, nullCheck),
            "lt" => string.Format("({3}{0}{2} < {1})", field, param, caseMod, nullCheck),
            _ => string.Empty,
        };
        return exStr;
    }
}