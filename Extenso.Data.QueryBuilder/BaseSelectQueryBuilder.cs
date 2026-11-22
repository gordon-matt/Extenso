using System.Collections;
using System.IO;
using System.Reflection;
using System.Text;
using Extenso.Collections;
using Extenso.Reflection;

namespace Extenso.Data.QueryBuilder;

/// <summary>
/// Provides the shared state and SQL formatting for a <c>SELECT</c> query builder.
/// </summary>
/// <remarks>
/// Derived classes supply identifier quoting and the final statement text. Table and column names stored by the methods on this class are already quoted.
/// </remarks>
public abstract class BaseSelectQueryBuilder : ISelectQueryBuilder
{
    #region Non-Public Members

    /// <summary>
    /// Stores the quoted <c>GROUP BY</c> expressions in the order they were added.
    /// </summary>
    protected readonly ICollection<string> groupByColumns = [];
    /// <summary>
    /// Stores select-list items keyed by the SQL expression. The value is the column alias, or <see langword="null"/> when the expression has no <c>AS</c> clause.
    /// </summary>
    /// <remarks>
    /// An empty dictionary selects every column.
    /// </remarks>
    protected readonly IDictionary<string, string> selectedColumns = new Dictionary<string, string>();
    /// <summary>
    /// Stores the <c>HAVING</c> conditions.
    /// </summary>
    /// <remarks>
    /// When <see cref="WhereStatement.Literal"/> is not empty, that text is emitted and the conditions in the list are ignored.
    /// </remarks>
    protected WhereStatement havingStatement = [];
    /// <summary>
    /// Stores whether the statement includes <c>DISTINCT</c>.
    /// </summary>
    protected bool isDistinct;
    /// <summary>
    /// Stores the <c>JOIN</c> clauses in the order they were added.
    /// </summary>
    protected ICollection<JoinClause> joins = [];
    /// <summary>
    /// Stores column <c>ORDER BY</c> clauses in the order they were added.
    /// </summary>
    protected ICollection<OrderByClause> orderByStatement = [];
    /// <summary>
    /// Stores raw SQL for the <c>ORDER BY</c> clause, or <see langword="null"/> when no literal has been set.
    /// </summary>
    protected string orderByLiteral;
    /// <summary>
    /// Stores the quoted table names for the <c>FROM</c> clause, in the order they were added.
    /// </summary>
    protected ICollection<string> selectedTables = [];
    /// <summary>
    /// Stores the <c>WHERE</c> conditions.
    /// </summary>
    /// <remarks>
    /// When <see cref="WhereStatement.Literal"/> is not empty, that text is emitted and the conditions in the list are ignored.
    /// </remarks>
    protected WhereStatement whereStatement = [];
    /// <summary>
    /// Stores table aliases keyed by table name.
    /// </summary>
    /// <remarks>
    /// The query builders in this library do not read or write this dictionary while building SQL.
    /// </remarks>
    protected IDictionary<string, string> tableAliases = new Dictionary<string, string>();

    /// <summary>
    /// Stores the number of rows to skip. Derived builders emit an offset only when this value and <see cref="takeCount"/> are both positive.
    /// </summary>
    protected int skipCount;
    /// <summary>
    /// Stores the maximum number of rows to return. Zero or less omits the row limit when the statement is built.
    /// </summary>
    protected int takeCount;

    #endregion Non-Public Members

    #region Public Methods

    /// <inheritdoc/>
    public virtual ISelectQueryBuilder SelectAll()
    {
        selectedColumns.Clear();
        return this;
    }

    /// <inheritdoc/>
    public virtual ISelectQueryBuilder SelectAs(string tableName, string column, string alias)
    {
        //selectedColumns.Clear();
        string columnName = CreateFieldName(tableName, column);
        selectedColumns.Add(columnName, alias);
        return this;
    }

    /// <inheritdoc/>
    public virtual ISelectQueryBuilder Select(string tableName, params ReadOnlySpan<string> columns)
    {
        selectedColumns.Clear();
        string enclosedTableName = EncloseTable(tableName);
        foreach (string column in columns)
        {
            selectedColumns.Add(string.Concat(enclosedTableName, '.', EncloseIdentifier(column)), null);
        }
        return this;
    }

    /// <inheritdoc/>
    public virtual ISelectQueryBuilder Select(IEnumerable<TableColumnPair> columns)
    {
        selectedColumns.Clear();
        foreach (var column in columns)
        {
            selectedColumns.Add(CreateFieldName(column.TableName, column.ColumnName), null);
        }
        return this;
    }

    /// <inheritdoc/>
    public virtual ISelectQueryBuilder Select(SqlLiteral literal)
    {
        selectedColumns.Add(literal.Value, null);
        return this;
    }

    /// <inheritdoc/>
    public virtual ISelectQueryBuilder SelectCountAll()
    {
        selectedColumns.Clear();
        selectedColumns.Add("COUNT(*)", null);
        return this;
    }

    /// <inheritdoc/>
    public virtual ISelectQueryBuilder Distinct(bool isDistinct = true)
    {
        this.isDistinct = isDistinct;
        return this;
    }

    /// <inheritdoc/>
    public virtual ISelectQueryBuilder From(string tableName)
    {
        selectedTables.Clear();
        selectedTables.Add(EncloseTable(tableName));
        return this;
    }

    /// <inheritdoc/>
    public virtual ISelectQueryBuilder From(params ReadOnlySpan<string> tableNames)
    {
        selectedTables.Clear();
        foreach (string table in tableNames)
        {
            selectedTables.Add(EncloseTable(table));
        }
        return this;
    }

    /// <inheritdoc/>
    public virtual ISelectQueryBuilder Join(
        JoinType joinType,
        string toTableName,
        string toColumnName,
        ComparisonOperator comparisonOperator,
        string fromTableName,
        string fromColumnName)
    {
        var join = new JoinClause(
            joinType,
            toTableName,
            toColumnName,
            comparisonOperator,
            fromTableName,
            fromColumnName);

        joins.Add(join);
        return this;
    }

    /// <inheritdoc/>
    public virtual ISelectQueryBuilder Where(string tableName, string column, ComparisonOperator comparisonOperator, object value, LogicOperator logicOperator = LogicOperator.And)
    {
        var whereClause = new WhereClause(
            logicOperator,
            tableName,
            column,
            comparisonOperator,
            value);

        whereStatement.AddClause(whereClause);
        return this;
    }

    /// <inheritdoc/>
    public virtual ISelectQueryBuilder Where(WhereClause whereClause)
    {
        whereStatement.AddClause(whereClause);
        return this;
    }

    /// <inheritdoc/>
    public virtual ISelectQueryBuilder Where(WhereStatement whereStatement)
    {
        this.whereStatement = whereStatement;
        return this;
    }

    /// <inheritdoc/>
    public virtual ISelectQueryBuilder Where(string literal)
    {
        whereStatement = WhereStatement.CreateFromLiteral(literal);
        return this;
    }

    /// <inheritdoc/>
    public virtual ISelectQueryBuilder OrderBy(string column, SortDirection order)
    {
        orderByStatement.Add(new OrderByClause(EncloseIdentifier(column), order));
        return this;
    }

    /// <summary>
    /// Appends a table-qualified column to the <c>ORDER BY</c> clause.
    /// </summary>
    /// <param name="tableName">The table that contains <paramref name="column"/>. A name that contains <c>.</c> is quoted on each segment.</param>
    /// <param name="column">The column to sort by. It is quoted.</param>
    /// <param name="order"><see cref="SortDirection.Ascending"/> emits <c>ASC</c>. <see cref="SortDirection.Descending"/> emits <c>DESC</c>.</param>
    /// <returns>This builder, so calls can be chained.</returns>
    public virtual ISelectQueryBuilder OrderBy(string tableName, string column, SortDirection order)
    {
        orderByStatement.Add(new OrderByClause(CreateFieldName(tableName, column), order));
        return this;
    }

    /// <inheritdoc/>
    public virtual ISelectQueryBuilder OrderBy(string literal)
    {
        orderByLiteral = literal;
        return this;
    }

    /// <inheritdoc/>
    public virtual ISelectQueryBuilder GroupBy(string tableName, params ReadOnlySpan<string> columns)
    {
        string enclosedTableName = EncloseTable(tableName);
        foreach (string column in columns)
        {
            groupByColumns.Add(string.Concat(enclosedTableName, '.', EncloseIdentifier(column)));
        }
        return this;
    }

    /// <inheritdoc/>
    public virtual ISelectQueryBuilder GroupBy(IEnumerable<TableColumnPair> columns)
    {
        foreach (var column in columns)
        {
            groupByColumns.Add(CreateFieldName(column.TableName, column.ColumnName));
        }
        return this;
    }

    /// <inheritdoc/>
    public virtual ISelectQueryBuilder Having(string tableName, string column, ComparisonOperator comparisonOperator, object value, LogicOperator logicOperator = LogicOperator.And)
    {
        var whereClause = new WhereClause(
            logicOperator,
            tableName,
            column,
            comparisonOperator,
            value);

        havingStatement.AddClause(whereClause);
        return this;
    }

    /// <inheritdoc/>
    public virtual ISelectQueryBuilder Having(WhereClause whereClause)
    {
        havingStatement.AddClause(whereClause);
        return this;
    }

    /// <inheritdoc/>
    public virtual ISelectQueryBuilder Having(WhereStatement havingStatement)
    {
        this.havingStatement = havingStatement;
        return this;
    }

    /// <inheritdoc/>
    public virtual ISelectQueryBuilder Having(string literal)
    {
        havingStatement = WhereStatement.CreateFromLiteral(literal);
        return this;
    }

    /// <inheritdoc/>
    public virtual ISelectQueryBuilder Skip(int count)
    {
        skipCount = count;
        return this;
    }

    /// <inheritdoc/>
    public virtual ISelectQueryBuilder Take(int count)
    {
        takeCount = count;
        return this;
    }

    /// <summary>
    /// When overridden, returns the SQL <c>SELECT</c> statement represented by this builder.
    /// </summary>
    /// <returns>The <c>SELECT</c> text produced by the derived provider, with leading and trailing whitespace removed.</returns>
    /// <remarks>
    /// An empty select list emits <c>Table.*</c> when one table is selected and <c>*</c> otherwise.
    /// The derived class defines identifier quoting and the paging syntax for <see cref="Skip(int)"/> and <see cref="Take(int)"/>.
    /// A <c>HAVING</c> clause requires at least one <c>GROUP BY</c> column. Otherwise the derived builder throws <see cref="Exception"/>.
    /// </remarks>
    public abstract string BuildQuery();

    #endregion Public Methods

    #region Non-Public Methods

    /// <summary>
    /// When overridden, wraps an identifier in the provider's quoting characters.
    /// </summary>
    /// <param name="identifier">The table, column, or alias to quote. The value is not validated.</param>
    /// <returns>The identifier wrapped for the provider.</returns>
    protected abstract string EncloseIdentifier(string identifier);

    /// <summary>
    /// Quotes a table name, quoting each dot-separated segment separately.
    /// </summary>
    /// <param name="tableName">The table name. When it contains <c>.</c>, each segment is passed to <see cref="EncloseIdentifier(string)"/>.</param>
    /// <returns>The quoted table name.</returns>
    protected virtual string EncloseTable(string tableName) =>
        tableName.Contains('.')
            ? string.Join(".", tableName.Split('.').Select(EncloseIdentifier))
            : EncloseIdentifier(tableName);

    /// <summary>
    /// Builds a quoted table.column reference.
    /// </summary>
    /// <param name="tableName">The table name, quoted by <see cref="EncloseTable(string)"/>.</param>
    /// <param name="column">The column name, quoted by <see cref="EncloseIdentifier(string)"/>.</param>
    /// <returns>The quoted table and column, separated by a period.</returns>
    protected virtual string CreateFieldName(string tableName, string column) =>
        $"{EncloseTable(tableName)}.{EncloseIdentifier(column)}";

    /// <summary>
    /// Builds a <c>WHERE</c> or <c>HAVING</c> clause from <paramref name="statement"/>.
    /// </summary>
    /// <param name="statement">The conditions to render. When <see cref="WhereStatement.Literal"/> is not empty, the condition list is ignored.</param>
    /// <param name="isHaving"><see langword="true"/> to prefix the text with <c>HAVING</c>. <see langword="false"/> prefixes it with <c>WHERE</c>.</param>
    /// <returns>The clause, including the keyword and a trailing space.</returns>
    /// <remarks>
    /// The first condition is written with no leading <c>AND</c> or <c>OR</c>.
    /// Each later condition is preceded by <c>OR</c> when its <see cref="WhereClause.LogicOperator"/> is <see cref="LogicOperator.Or"/>, and by <c>AND</c> otherwise.
    /// </remarks>
    protected virtual string CreateWhereStatement(WhereStatement statement, bool isHaving)
    {
        if (!string.IsNullOrEmpty(statement.Literal))
        {
            return isHaving ? $"HAVING {statement.Literal} " : $"WHERE {statement.Literal} ";
        }
        else
        {
            var sb = new StringBuilder();
            sb.Append(isHaving ? "HAVING " : "WHERE ");

            bool isFirst = true;
            foreach (var clause in statement)
            {
                CreateWhereClause(clause, sb, isFirst);
                isFirst = false;
            }

            return sb.ToString();
        }
    }

    /// <summary>
    /// Appends one condition, including nested subclauses, to <paramref name="sb"/>.
    /// </summary>
    /// <param name="clause">The condition to append.</param>
    /// <param name="sb">The buffer that receives the SQL.</param>
    /// <param name="isFirst"><see langword="true"/> to omit the leading <c>AND</c> or <c>OR</c>.</param>
    /// <remarks>
    /// A container clause, or a clause that has subclauses, is wrapped in parentheses.
    /// When a comparison also has subclauses, the comparison is combined with those subclauses by <c>AND</c>. The first subclause's <see cref="WhereClause.LogicOperator"/> is not used for that join.
    /// Operators between the subclauses themselves come from each subclause.
    /// A trailing space is written after the condition.
    /// </remarks>
    protected virtual void CreateWhereClause(WhereClause clause, StringBuilder sb, bool isFirst)
    {
        if (!isFirst)
        {
            sb.Append(clause.LogicOperator == LogicOperator.Or ? "OR " : "AND ");
        }

        // Encapsulate if this is a container OR if there are subclauses
        bool doEncapsulateOuter = clause.IsContainerOnly || !clause.SubClauses.IsNullOrEmpty();

        if (doEncapsulateOuter)
        {
            sb.Append('(');
        }

        if (!clause.IsContainerOnly)
        {
            sb.Append(CreateComparisonClause(clause.Table, clause.Column, clause.ComparisonOperator, clause.Value));
        }

        if (!clause.SubClauses.IsNullOrEmpty())
        {
            bool doEncapsulateInner = !clause.IsContainerOnly;

            if (doEncapsulateInner)
            {
                sb.Append("AND (");
            }

            for (int i = 0; i < clause.SubClauses.Count; i++)
            {
                var subClause = clause.SubClauses.ElementAt(i);
                CreateWhereClause(subClause, sb, i == 0);
            }
            if (doEncapsulateInner)
            {
                sb.Append(")");
            }
        }

        if (doEncapsulateOuter)
        {
            sb.Append(")");
        }

        sb.Append(' ');
    }

    /// <summary>
    /// Builds the SQL comparison for one column and value.
    /// </summary>
    /// <param name="tableName">The table that contains <paramref name="columnName"/>.</param>
    /// <param name="columnName">The column to compare. It is quoted together with <paramref name="tableName"/>.</param>
    /// <param name="comparisonOperator">The comparison to apply. See <see cref="ComparisonOperator"/> for the SQL each value emits.</param>
    /// <param name="value">The value to format. A <see cref="SqlLiteral"/> is inserted unchanged by <see cref="FormatSQLValue(object)"/>.</param>
    /// <returns>
    /// The comparison text. For a <see cref="DateTime"/> collection used with <see cref="ComparisonOperator.In"/>, the result is a parenthesized group of one day range per value.
    /// </returns>
    /// <remarks>
    /// <see langword="null"/> or <see cref="DBNull.Value"/> with <see cref="ComparisonOperator.EqualTo"/> produces <c>IS NULL</c>.
    /// The same values with <see cref="ComparisonOperator.NotEqualTo"/> produce <c>IS NOT NULL</c>.
    /// <see cref="ComparisonOperator.NotLike"/> and <see cref="ComparisonOperator.NotContains"/> place <c>NOT</c> before the column.
    /// <see cref="ComparisonOperator.HasFlag"/> emits <c>column &amp; value &lt;&gt; 0</c> and does not format <paramref name="value"/>.
    /// </remarks>
    /// <exception cref="Exception">
    /// Thrown when <paramref name="value"/> is <see langword="null"/> or <see cref="DBNull.Value"/> and <paramref name="comparisonOperator"/> is not <see cref="ComparisonOperator.EqualTo"/> or <see cref="ComparisonOperator.NotEqualTo"/>.
    /// </exception>
    protected virtual string CreateComparisonClause(string tableName, string columnName, ComparisonOperator comparisonOperator, object value)
    {
        string fieldName = CreateFieldName(tableName, columnName);

        string output = string.Empty;
        if (value != null && value != DBNull.Value)
        {
            switch (comparisonOperator)
            {
                case ComparisonOperator.EqualTo: output = $"{fieldName} = {FormatSQLValue(value)}"; break;
                case ComparisonOperator.NotEqualTo: output = $"{fieldName} <> {FormatSQLValue(value)}"; break;
                case ComparisonOperator.GreaterThan: output = $"{fieldName} > {FormatSQLValue(value)}"; break;
                case ComparisonOperator.GreaterThanOrEqualTo: output = $"{fieldName} >= {FormatSQLValue(value)}"; break;
                case ComparisonOperator.LessThan: output = $"{fieldName} < {FormatSQLValue(value)}"; break;
                case ComparisonOperator.LessThanOrEqualTo: output = $"{fieldName} <= {FormatSQLValue(value)}"; break;
                case ComparisonOperator.Like: output = $"{fieldName} LIKE {FormatSQLValue(value)}"; break;
                case ComparisonOperator.NotLike: output = $"NOT {fieldName} LIKE {FormatSQLValue(value)}"; break;
                case ComparisonOperator.In:
                    {
                        var type = value.GetType();
                        if (type.IsCollection())
                        {
                            var collection = value as IEnumerable;
                            var collectionType = GetCollectionType(collection, type);
                            if (collectionType == typeof(DateTime))
                            {
                                // IN() won't work for dates. Need to substitue multiple date ranges instead..
                                //  ..for the start and end of each day in `value`
                                var values = collection.OfType<DateTime>().ToArray();
                                var clause = GetDateRangesForInOperator(tableName, columnName, values);
                                var sb = new StringBuilder();
                                CreateWhereClause(clause, sb, true);
                                return sb.ToString();
                            }
                        }

                        output = $"{fieldName} IN ({FormatSQLValue(value)})";
                    }
                    break;

                case ComparisonOperator.Contains: output = $"{fieldName} LIKE {FormatSQLValue("%" + value + "%")}"; break;
                case ComparisonOperator.NotContains: output = $"NOT {fieldName} LIKE {FormatSQLValue("%" + value + "%")}"; break;
                case ComparisonOperator.StartsWith: output = $"{fieldName} LIKE {FormatSQLValue(value + "%")}"; break;
                case ComparisonOperator.EndsWith: output = $"{fieldName} LIKE {FormatSQLValue("%" + value)}"; break;
                case ComparisonOperator.HasFlag: output = $"{fieldName} & {value} <> 0"; break;
            }
        }
        else // value==null	|| value==DBNull.Value
        {
            if (comparisonOperator is not ComparisonOperator.EqualTo and not ComparisonOperator.NotEqualTo)
            {
                throw new Exception("Cannot use comparison operator " + comparisonOperator.ToString() + " for NULL values.");
            }
            else
            {
                switch (comparisonOperator)
                {
                    case ComparisonOperator.EqualTo: output = $"{fieldName} IS NULL"; break;
                    case ComparisonOperator.NotEqualTo: output = $"{fieldName} IS NOT NULL"; break;
                }
            }
        }
        return output;
    }

    /// <summary>
    /// Converts a CLR value to the text inserted into a comparison.
    /// </summary>
    /// <param name="someValue">The value to format.</param>
    /// <returns>
    /// <c>NULL</c> when <paramref name="someValue"/> is <see langword="null"/>, <see cref="DBNull.Value"/>, or a collection whose element type cannot be determined.
    /// A quoted <see cref="string"/>, <see cref="DateTime"/>, or <see cref="Guid"/>; <c>1</c> or <c>0</c> for <see cref="bool"/>; the raw text of a <see cref="SqlLiteral"/>; otherwise the value's default string form.
    /// </returns>
    /// <remarks>
    /// A <see cref="string"/> is wrapped in single quotes and embedded single quotes are doubled.
    /// A <see cref="DateTime"/> is formatted with <c>yyyy/MM/dd HH:mm:ss</c> and quoted. The <c>/</c> and <c>:</c> specifiers use the current culture's date and time separators.
    /// A collection is rendered as a comma-separated list for an <c>IN</c> clause.
    /// <see cref="string"/>, <see cref="DateTime"/>, and <see cref="Guid"/> collections are quoted as one list. Dates in a collection use <c>yyyy-MM-dd HH:mm:ss</c>, and the <c>:</c> specifier uses the current culture's time separator.
    /// Embedded single quotes in collection items are not doubled.
    /// A <see cref="SqlLiteral"/>, or a collection of them, is inserted unchanged.
    /// A collection of any other element type, including <see cref="bool"/>, is joined with each element's default string form. A collection of <see cref="bool"/> therefore uses <c>True</c> and <c>False</c>, not <c>1</c> and <c>0</c>.
    /// </remarks>
    protected virtual string FormatSQLValue(object someValue)
    {
        string formattedValue = string.Empty;
        // string StringType = Type.GetType("string").Name;
        // string DateTimeType = Type.GetType("DateTime").Name;

        if (someValue == null)
        {
            formattedValue = "NULL";
            return formattedValue;
        }

        var type = someValue.GetType();

        if (type.IsCollection())
        {
            var collection = someValue as IEnumerable;
            var collectionType = GetCollectionType(collection, type);
            if (collectionType == null)
            {
                formattedValue = "NULL";
                return formattedValue;
            }

            formattedValue = collectionType.Name switch
            {
                "String" => string.Join("','", collection.OfType<string>()).EnquoteSingle(),
                "DateTime" => string.Join("','", collection.OfType<DateTime>().Select(x => x.ToString("yyyy-MM-dd HH:mm:ss"))).EnquoteSingle(),
                "Guid" => string.Join("','", collection.OfType<Guid>().Select(x => x.ToString())).EnquoteSingle(),
                "SqlLiteral" => string.Join(",", collection.OfType<SqlLiteral>().Select(x => x.Value)),
                "DBNull" => "NULL",
                _ => string.Join(",", collection.OfType<object>()),
            };
        }
        else
        {
            formattedValue = type.Name switch
            {
                "String" => string.Format("'{0}'", ((string)someValue).Replace("'", "''")),
                "DateTime" => string.Format("'{0:yyyy/MM/dd HH:mm:ss}'", (DateTime)someValue),
                "Guid" => string.Format("'{0}'", (Guid)someValue),
                "Boolean" => (bool)someValue ? "1" : "0",
                "SqlLiteral" => ((SqlLiteral)someValue).Value,
                "DBNull" => "NULL",
                _ => someValue.ToString(),
            };
        }
        return formattedValue;
    }

    private static Type GetCollectionType(IEnumerable collection, Type parentType)
    {
        var typeInfo = parentType.GetTypeInfo();
        if (typeInfo.IsGenericType)
        {
            return typeInfo.GetGenericArguments().Single();
        }
        else
        {
            object firstItem = collection.OfType<object>().FirstOrDefault();
            if (firstItem != null)
            {
                return firstItem.GetType();
            }
        }

        return null;
    }

    private static WhereClause GetDateRangesForInOperator(string tableName, string columnName, IEnumerable<DateTime> values)
    {
        var outerContainer = WhereClause.CreateContainer(LogicOperator.And);

        int count = values.Count();
        for (int i = 0; i < count; i++)
        {
            var dateTime = values.ElementAt(i);

            var innerContainer = WhereClause.CreateContainer(i == 0 ? LogicOperator.And : LogicOperator.Or);

            var clauseFrom = new WhereClause(LogicOperator.And, tableName, columnName, ComparisonOperator.GreaterThanOrEqualTo, dateTime.Date);
            var clauseTo = new WhereClause(LogicOperator.And, tableName, columnName, ComparisonOperator.LessThan, dateTime.Date.AddDays(1));

            innerContainer.AddSubClause(clauseFrom);
            innerContainer.AddSubClause(clauseTo);

            outerContainer.AddSubClause(innerContainer);
        }

        return outerContainer;
    }

    #endregion Non-Public Methods
}
