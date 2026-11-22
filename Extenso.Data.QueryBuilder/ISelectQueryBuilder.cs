namespace Extenso.Data.QueryBuilder;

/// <summary>
/// Defines a fluent builder that produces a SQL <c>SELECT</c> statement.
/// </summary>
/// <remarks>
/// <para>
/// <see cref="IQueryBuilder.BuildQuery"/> returns one <c>SELECT</c> statement.
/// It throws <see cref="Exception"/> when the <c>HAVING</c> clause contains a condition or a literal and no <c>GROUP BY</c> column has been added.
/// </para>
/// <para>
/// Table and column names are quoted by the provider. A name that contains <c>.</c> is quoted on each segment.
/// </para>
/// <para>
/// Comparison values are inlined into the SQL. See <see cref="ComparisonOperator"/> for the text each operator emits.
/// For every operator other than the wildcard operators and <see cref="ComparisonOperator.HasFlag"/>, a <see cref="string"/>, <see cref="DateTime"/>, or <see cref="Guid"/> is wrapped in single quotes, and embedded single quotes in a string are doubled.
/// A <see cref="DateTime"/> uses the pattern <c>yyyy/MM/dd HH:mm:ss</c>. The <c>/</c> and <c>:</c> characters in that pattern are the current culture's date and time separators.
/// A single <see cref="bool"/> is written as <c>1</c> or <c>0</c>. The PostgreSQL builder writes <c>true</c> or <c>false</c> instead.
/// A <see cref="SqlLiteral"/> is inserted unchanged.
/// Any other value is inserted with its default string form and is not quoted.
/// <see cref="ComparisonOperator.Contains"/>, <see cref="ComparisonOperator.NotContains"/>, <see cref="ComparisonOperator.StartsWith"/>, and <see cref="ComparisonOperator.EndsWith"/> convert the value with its default string form, add <c>%</c> wildcards, and then quote that text.
/// <see cref="ComparisonOperator.HasFlag"/> inserts the value's default string form and does not read <see cref="SqlLiteral.Value"/>.
/// A collection passed to <see cref="ComparisonOperator.In"/> is a comma-separated list, except a collection of <see cref="DateTime"/>, which is expanded into one calendar-day range per value.
/// </para>
/// <para>
/// The text passed to <see cref="Where(string)"/>, <see cref="Having(string)"/>, or <see cref="OrderBy(string)"/> is inserted unchanged.
/// </para>
/// </remarks>
/// <example>
/// SQL Server quotes identifiers with brackets and emits <c>TOP</c> when only a row limit is set:
/// <code>
/// string sql = new SqlServerSelectQueryBuilder()
///     .Select("Products", "Name")
///     .From("Products")
///     .Where("Products", "Name", ComparisonOperator.StartsWith, "A")
///     .OrderBy("Products", "Name", SortDirection.Ascending)
///     .Take(25)
///     .BuildQuery();
/// // SELECT TOP 25 [Products].[Name] FROM [Products] WHERE [Products].[Name] LIKE 'A%' ORDER BY [Products].[Name] ASC
/// </code>
/// </example>
public interface ISelectQueryBuilder : IQueryBuilder
{
    /// <summary>
    /// Clears the select list so the statement selects every column.
    /// </summary>
    /// <returns>This builder, so calls can be chained.</returns>
    /// <remarks>
    /// <see cref="IQueryBuilder.BuildQuery"/> emits <c>Table.*</c> when exactly one table is selected, and <c>*</c> otherwise.
    /// </remarks>
    ISelectQueryBuilder SelectAll();

    /// <summary>
    /// Adds one column to the select list and gives it an alias.
    /// </summary>
    /// <param name="tableName">The table that contains <paramref name="column"/>. A name that contains <c>.</c> is quoted on each segment.</param>
    /// <param name="column">The column to select. It is quoted when the statement is built.</param>
    /// <param name="alias">The column alias. <see langword="null"/> omits the <c>AS</c> clause. Any other value, including an empty string, is quoted. The default is <see langword="null"/>.</param>
    /// <returns>This builder, so calls can be chained.</returns>
    /// <remarks>
    /// This method appends to the select list. The select list is keyed by the quoted column, so the same column cannot be added twice even when the alias differs.
    /// <see cref="Select(string, ReadOnlySpan{string})"/> and <see cref="Select(IEnumerable{TableColumnPair})"/> replace the list.
    /// </remarks>
    /// <exception cref="ArgumentException">Thrown when the quoted column is already in the select list.</exception>
    ISelectQueryBuilder SelectAs(string tableName, string column, string alias = null);

    /// <summary>
    /// Replaces the select list with columns from one table.
    /// </summary>
    /// <param name="tableName">The table that contains <paramref name="columns"/>. A name that contains <c>.</c> is quoted on each segment.</param>
    /// <param name="columns">The columns to select. Each name is quoted and qualified with <paramref name="tableName"/>.</param>
    /// <returns>This builder, so calls can be chained.</returns>
    /// <remarks>
    /// Passing no columns clears the select list, so the statement selects every column.
    /// <see cref="SelectAs(string, string, string)"/> and <see cref="Select(SqlLiteral)"/> append to the list produced by this method.
    /// </remarks>
    /// <exception cref="ArgumentException">Thrown when <paramref name="columns"/> contains the same column more than once.</exception>
    ISelectQueryBuilder Select(string tableName, params ReadOnlySpan<string> columns);

    /// <summary>
    /// Replaces the select list with the specified table and column pairs.
    /// </summary>
    /// <param name="columns">The columns to select. Each pair is quoted as table.column.</param>
    /// <returns>This builder, so calls can be chained.</returns>
    /// <remarks>
    /// <see cref="SelectAs(string, string, string)"/> and <see cref="Select(SqlLiteral)"/> append to the list produced by this method.
    /// </remarks>
    /// <exception cref="ArgumentException">Thrown when <paramref name="columns"/> contains the same table and column more than once.</exception>
    ISelectQueryBuilder Select(IEnumerable<TableColumnPair> columns);

    /// <summary>
    /// Appends a raw SQL expression to the select list.
    /// </summary>
    /// <param name="literal">The expression to insert. <see cref="SqlLiteral.Value"/> is copied into the statement unchanged.</param>
    /// <returns>This builder, so calls can be chained.</returns>
    /// <remarks>
    /// The expression is not quoted or validated. This method appends. <see cref="Select(string, ReadOnlySpan{string})"/> and <see cref="Select(IEnumerable{TableColumnPair})"/> replace the select list.
    /// </remarks>
    /// <exception cref="ArgumentNullException">Thrown when <see cref="SqlLiteral.Value"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Thrown when the same expression is already in the select list.</exception>
    ISelectQueryBuilder Select(SqlLiteral literal);

    /// <summary>
    /// Replaces the select list with <c>COUNT(*)</c>.
    /// </summary>
    /// <returns>This builder, so calls can be chained.</returns>
    ISelectQueryBuilder SelectCountAll();

    /// <summary>
    /// Specifies whether the statement includes <c>DISTINCT</c>.
    /// </summary>
    /// <param name="isDistinct"><see langword="true"/> to emit <c>DISTINCT</c> after <c>SELECT</c>. <see langword="false"/> omits it. The default is <see langword="true"/>.</param>
    /// <returns>This builder, so calls can be chained.</returns>
    ISelectQueryBuilder Distinct(bool isDistinct = true);

    /// <summary>
    /// Sets the <c>FROM</c> clause to one table, replacing any tables already selected.
    /// </summary>
    /// <param name="tableName">The table name. A name that contains <c>.</c> is quoted on each segment.</param>
    /// <returns>This builder, so calls can be chained.</returns>
    ISelectQueryBuilder From(string tableName);

    /// <summary>
    /// Sets the <c>FROM</c> clause to the specified tables, replacing any tables already selected.
    /// </summary>
    /// <param name="tableNames">The table names, emitted as a comma-separated list. Each name is quoted, including each segment of a name that contains <c>.</c>.</param>
    /// <returns>This builder, so calls can be chained.</returns>
    /// <remarks>
    /// When more than one table is selected and the select list is empty, <see cref="IQueryBuilder.BuildQuery"/> emits <c>*</c> rather than <c>Table.*</c>.
    /// Passing no names clears the <c>FROM</c> clause.
    /// </remarks>
    ISelectQueryBuilder From(params ReadOnlySpan<string> tableNames);

    /// <summary>
    /// Appends a <c>JOIN</c> whose <c>ON</c> condition compares a column in the existing row source with a column in the joined table.
    /// </summary>
    /// <param name="joinType">The join keyword to emit.</param>
    /// <param name="toTableName">The table named after the join keyword. It is quoted when the statement is built.</param>
    /// <param name="toColumnName">The column from <paramref name="toTableName"/> on the right side of the comparison.</param>
    /// <param name="comparisonOperator">The comparison between the two columns.</param>
    /// <param name="fromTableName">The table on the left side of the comparison.</param>
    /// <param name="fromColumnName">The column from <paramref name="fromTableName"/> on the left side of the comparison.</param>
    /// <returns>This builder, so calls can be chained.</returns>
    /// <remarks>
    /// Operators that format the value receive the right-hand column as a <see cref="SqlLiteral"/>, so it is inserted as a SQL identifier.
    /// For <see cref="ComparisonOperator.EqualTo"/>, the condition has the form <c>fromTable.fromColumn = toTable.toColumn</c>, with provider-specific quoting.
    /// The wildcard operators concatenate the value before formatting, so they do not insert that column reference.
    /// </remarks>
    ISelectQueryBuilder Join(JoinType joinType, string toTableName, string toColumnName, ComparisonOperator comparisonOperator, string fromTableName, string fromColumnName);

    /// <summary>
    /// Appends a comparison to the <c>WHERE</c> clause.
    /// </summary>
    /// <param name="tableName">The table that contains <paramref name="column"/>.</param>
    /// <param name="column">The column to compare. The table and column are quoted when the statement is built.</param>
    /// <param name="comparisonOperator">The comparison to apply. See <see cref="ComparisonOperator"/> for the SQL each value emits.</param>
    /// <param name="value">The value to compare against. It is inlined using the formatting rules described for <see cref="ISelectQueryBuilder"/>.</param>
    /// <param name="logicOperator">The operator that combines this condition with the previous one. The first condition is written with no leading <c>AND</c> or <c>OR</c>. The default is <see cref="LogicOperator.And"/>.</param>
    /// <returns>This builder, so calls can be chained.</returns>
    /// <remarks>
    /// <see langword="null"/> or <see cref="DBNull.Value"/> is valid only for <see cref="ComparisonOperator.EqualTo"/> and <see cref="ComparisonOperator.NotEqualTo"/>.
    /// Any other operator causes <see cref="IQueryBuilder.BuildQuery"/> to throw <see cref="Exception"/>.
    /// </remarks>
    ISelectQueryBuilder Where(string tableName, string column, ComparisonOperator comparisonOperator, object value, LogicOperator logicOperator = LogicOperator.And);

    /// <summary>
    /// Appends a condition to the <c>WHERE</c> clause.
    /// </summary>
    /// <param name="whereClause">The condition to add, including any nested conditions from <see cref="WhereClause.AddSubClause(WhereClause)"/>.</param>
    /// <returns>This builder, so calls can be chained.</returns>
    ISelectQueryBuilder Where(WhereClause whereClause);

    /// <summary>
    /// Replaces the <c>WHERE</c> clause with the conditions in <paramref name="whereStatement"/>.
    /// </summary>
    /// <param name="whereStatement">The conditions to use. Conditions already added to this builder are discarded.</param>
    /// <returns>This builder, so calls can be chained.</returns>
    /// <remarks>
    /// When <see cref="WhereStatement.Literal"/> is set, that text is emitted and the conditions in the list are ignored.
    /// </remarks>
    ISelectQueryBuilder Where(WhereStatement whereStatement);

    /// <summary>
    /// Replaces the <c>WHERE</c> clause with raw SQL.
    /// </summary>
    /// <param name="literal">The text to place after <c>WHERE</c>. It is not quoted or validated, and it replaces every condition already added.</param>
    /// <returns>This builder, so calls can be chained.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="literal"/> is <see langword="null"/> or empty.</exception>
    ISelectQueryBuilder Where(string literal);

    /// <summary>
    /// Appends a column to the <c>ORDER BY</c> clause.
    /// </summary>
    /// <param name="column">The column name. It is quoted and is not qualified with a table name.</param>
    /// <param name="order"><see cref="SortDirection.Ascending"/> emits <c>ASC</c>. <see cref="SortDirection.Descending"/> emits <c>DESC</c>.</param>
    /// <returns>This builder, so calls can be chained.</returns>
    ISelectQueryBuilder OrderBy(string column, SortDirection order);

    /// <summary>
    /// Appends a table-qualified column to the <c>ORDER BY</c> clause.
    /// </summary>
    /// <param name="tableName">The table that contains <paramref name="column"/>. A name that contains <c>.</c> is quoted on each segment.</param>
    /// <param name="column">The column to sort by. It is quoted.</param>
    /// <param name="sortDirection"><see cref="SortDirection.Ascending"/> emits <c>ASC</c>. <see cref="SortDirection.Descending"/> emits <c>DESC</c>.</param>
    /// <returns>This builder, so calls can be chained.</returns>
    ISelectQueryBuilder OrderBy(string tableName, string column, SortDirection sortDirection);

    /// <summary>
    /// Sets raw SQL as the text of the <c>ORDER BY</c> clause.
    /// </summary>
    /// <param name="literal">The text to place after <c>ORDER BY</c>. It is not quoted or validated. A later call replaces the previous literal.</param>
    /// <returns>This builder, so calls can be chained.</returns>
    /// <remarks>
    /// Column clauses added with the other <c>OrderBy</c> overloads are kept.
    /// When any of those clauses exist, the builder writes <c>ORDER BY</c>, then <paramref name="literal"/>, then the text <c>AND</c> and the column clauses.
    /// No space is inserted between <paramref name="literal"/> and <c>AND</c>.
    /// </remarks>
    ISelectQueryBuilder OrderBy(string literal);

    /// <summary>
    /// Appends columns from one table to the <c>GROUP BY</c> clause.
    /// </summary>
    /// <param name="tableName">The table that contains <paramref name="columns"/>. A name that contains <c>.</c> is quoted on each segment.</param>
    /// <param name="columns">The columns to group by. Each name is quoted and qualified with <paramref name="tableName"/>. Columns already in the clause are kept.</param>
    /// <returns>This builder, so calls can be chained.</returns>
    ISelectQueryBuilder GroupBy(string tableName, params ReadOnlySpan<string> columns);

    /// <summary>
    /// Appends table and column pairs to the <c>GROUP BY</c> clause.
    /// </summary>
    /// <param name="columns">The columns to group by. Each pair is quoted as table.column. Columns already in the clause are kept.</param>
    /// <returns>This builder, so calls can be chained.</returns>
    ISelectQueryBuilder GroupBy(IEnumerable<TableColumnPair> columns);

    /// <summary>
    /// Appends a comparison to the <c>HAVING</c> clause.
    /// </summary>
    /// <param name="tableName">The table that contains <paramref name="column"/>.</param>
    /// <param name="column">The column to compare. The table and column are quoted when the statement is built.</param>
    /// <param name="comparisonOperator">The comparison to apply. See <see cref="ComparisonOperator"/> for the SQL each value emits.</param>
    /// <param name="value">The value to compare against. It is inlined using the formatting rules described for <see cref="ISelectQueryBuilder"/>.</param>
    /// <param name="logicOperator">The operator that combines this condition with the previous one. The first condition is written with no leading <c>AND</c> or <c>OR</c>. The default is <see cref="LogicOperator.And"/>.</param>
    /// <returns>This builder, so calls can be chained.</returns>
    /// <remarks>
    /// <see cref="IQueryBuilder.BuildQuery"/> throws <see cref="Exception"/> when this clause is present and no <c>GROUP BY</c> column has been added.
    /// <see langword="null"/> or <see cref="DBNull.Value"/> is valid only for <see cref="ComparisonOperator.EqualTo"/> and <see cref="ComparisonOperator.NotEqualTo"/>.
    /// </remarks>
    ISelectQueryBuilder Having(string tableName, string column, ComparisonOperator comparisonOperator, object value, LogicOperator logicOperator = LogicOperator.And);

    /// <summary>
    /// Appends a condition to the <c>HAVING</c> clause.
    /// </summary>
    /// <param name="whereClause">The condition to add. <see cref="WhereClause"/> describes a <c>HAVING</c> predicate the same way it describes a <c>WHERE</c> predicate.</param>
    /// <returns>This builder, so calls can be chained.</returns>
    /// <remarks>
    /// <see cref="IQueryBuilder.BuildQuery"/> throws <see cref="Exception"/> when this clause is present and no <c>GROUP BY</c> column has been added.
    /// </remarks>
    ISelectQueryBuilder Having(WhereClause whereClause);

    /// <summary>
    /// Replaces the <c>HAVING</c> clause with the conditions in <paramref name="havingStatement"/>.
    /// </summary>
    /// <param name="havingStatement">The conditions to use. <c>HAVING</c> conditions already added to this builder are discarded.</param>
    /// <returns>This builder, so calls can be chained.</returns>
    /// <remarks>
    /// When <see cref="WhereStatement.Literal"/> is set, that text is emitted and the conditions in the list are ignored.
    /// <see cref="IQueryBuilder.BuildQuery"/> throws <see cref="Exception"/> when the statement has conditions or a literal and no <c>GROUP BY</c> column has been added.
    /// </remarks>
    ISelectQueryBuilder Having(WhereStatement havingStatement);

    /// <summary>
    /// Replaces the <c>HAVING</c> clause with raw SQL.
    /// </summary>
    /// <param name="literal">The text to place after <c>HAVING</c>. It is not quoted or validated, and it replaces every <c>HAVING</c> condition already added.</param>
    /// <returns>This builder, so calls can be chained.</returns>
    /// <remarks>
    /// <see cref="IQueryBuilder.BuildQuery"/> throws <see cref="Exception"/> when <paramref name="literal"/> is set and no <c>GROUP BY</c> column has been added.
    /// </remarks>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="literal"/> is <see langword="null"/> or empty.</exception>
    ISelectQueryBuilder Having(string literal);

    /// <summary>
    /// Sets how many rows to skip.
    /// </summary>
    /// <param name="count">The number of rows to skip. A later call replaces the previous value. Zero or less omits the offset.</param>
    /// <returns>This builder, so calls can be chained.</returns>
    /// <remarks>
    /// The offset is written only when <see cref="Take(int)"/> is also set to a positive count.
    /// SQL Server then emits <c>OFFSET count ROWS FETCH NEXT take ROWS ONLY</c> instead of <c>TOP</c>.
    /// MySQL emits <c>LIMIT count,take</c>.
    /// PostgreSQL emits <c>LIMIT take OFFSET count</c>.
    /// </remarks>
    ISelectQueryBuilder Skip(int count);

    /// <summary>
    /// Sets the maximum number of rows to return.
    /// </summary>
    /// <param name="count">The maximum number of rows. A later call replaces the previous value. Zero or less omits the row limit.</param>
    /// <returns>This builder, so calls can be chained.</returns>
    /// <remarks>
    /// SQL Server emits <c>TOP count</c> when the offset is zero, and <c>OFFSET skip ROWS FETCH NEXT count ROWS ONLY</c> when the offset is positive.
    /// A negative offset on SQL Server writes neither <c>TOP</c> nor <c>OFFSET</c>/<c>FETCH</c>.
    /// MySQL emits <c>LIMIT count</c>, or <c>LIMIT skip,count</c> when the offset is positive.
    /// PostgreSQL emits <c>LIMIT count</c>, followed by <c>OFFSET skip</c> when the offset is positive.
    /// MySQL and PostgreSQL still emit <c>LIMIT</c> when the offset is negative.
    /// An offset with no positive row limit is omitted by every provider.
    /// </remarks>
    ISelectQueryBuilder Take(int count);
}

/// <summary>
/// Pairs a table name with a column name for a select list or a <c>GROUP BY</c> clause.
/// </summary>
public struct TableColumnPair
{
    /// <summary>
    /// Initializes a pair with the given table and column names.
    /// </summary>
    /// <param name="tableName">The table that contains <paramref name="columnName"/>.</param>
    /// <param name="columnName">The column name. Quoting is applied when a query builder consumes the pair.</param>
    public TableColumnPair(string tableName, string columnName)
    {
        TableName = tableName;
        ColumnName = columnName;
    }

    /// <summary>
    /// Gets or sets the name of the table that contains <see cref="ColumnName"/>.
    /// </summary>
    public string TableName { get; set; }

    /// <summary>
    /// Gets or sets the column name.
    /// </summary>
    public string ColumnName { get; set; }
}
