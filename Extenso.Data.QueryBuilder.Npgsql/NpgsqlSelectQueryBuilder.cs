using System.Text;
using Extenso.Collections;

namespace Extenso.Data.QueryBuilder.Npgsql;

/// <summary>
/// Builds a PostgreSQL <c>SELECT</c> statement and quotes identifiers with double quotes.
/// </summary>
public class NpgsqlSelectQueryBuilder : BaseSelectQueryBuilder
{
    /// <summary>
    /// Initializes a new PostgreSQL <c>SELECT</c> query builder.
    /// </summary>
    public NpgsqlSelectQueryBuilder()
        : base()
    {
    }

    /// <summary>
    /// Replaces the select list with <c>COUNT(*)</c> and clears the column <c>ORDER BY</c> clauses and the row limit.
    /// </summary>
    /// <returns>This builder, so calls can be chained.</returns>
    /// <remarks>
    /// A raw <c>ORDER BY</c> literal set with <see cref="ISelectQueryBuilder.OrderBy(string)"/> and the offset set with <see cref="ISelectQueryBuilder.Skip(int)"/> are left unchanged.
    /// The offset is emitted only when <see cref="ISelectQueryBuilder.Take(int)"/> is later called with a positive count.
    /// </remarks>
    public override ISelectQueryBuilder SelectCountAll()
    {
        selectedColumns.Clear();
        selectedColumns.Add("COUNT(*)", null);
        orderByStatement.Clear();
        takeCount = 0;
        return this;
    }

    /// <summary>
    /// Returns the PostgreSQL <c>SELECT</c> statement represented by this builder.
    /// </summary>
    /// <returns>The <c>SELECT</c> text, with leading and trailing whitespace removed.</returns>
    /// <remarks>
    /// Clauses are written in this order: <c>SELECT</c>, optional <c>DISTINCT</c>, the select list, <c>FROM</c>, joins, <c>WHERE</c>, <c>GROUP BY</c>, <c>HAVING</c>, <c>ORDER BY</c>, and <c>LIMIT</c>/<c>OFFSET</c>.
    /// A positive row limit is written as <c>LIMIT count</c>. When the offset is also positive, <c>OFFSET offset</c> follows the limit.
    /// An offset is omitted unless the row limit is also positive.
    /// An empty select list emits <c>Table.*</c> when one table is selected and <c>*</c> otherwise.
    /// A <see cref="bool"/> comparison value is written as <c>true</c> or <c>false</c>.
    /// </remarks>
    /// <exception cref="Exception">
    /// Thrown when a <c>HAVING</c> clause is present and no <c>GROUP BY</c> column has been added,
    /// or when a condition compares <see langword="null"/> or <see cref="DBNull.Value"/> with an operator other than <see cref="ComparisonOperator.EqualTo"/> or <see cref="ComparisonOperator.NotEqualTo"/>.
    /// </exception>
    public override string BuildQuery()
    {
        var query = new StringBuilder();
        query.Append("SELECT ");

        // Output Distinct
        if (isDistinct)
        {
            query.Append("DISTINCT ");
        }

        // Output column names
        if (selectedColumns.Count == 0)
        {
            if (selectedTables.Count == 1)
            {
                query.Append(selectedTables.First());
                query.Append('.'); // By default only select * from the table that was selected. If there are any joins, it is the responsibility of the user to select the needed columns.
            }

            query.Append("* ");
        }
        else
        {
            foreach (var column in selectedColumns)
            {
                if (column.Value == null)
                {
                    query.Append(column.Key);
                }
                else
                {
                    query.Append(column.Key);
                    query.Append(" AS ");
                    query.Append(EncloseIdentifier(column.Value));
                }

                query.Append(", ");
            }
            query.Remove(query.Length - 2, 2); // Trim the last comma inserted by foreach loop
            query.Append(' ');
        }
        // Output table names
        if (selectedTables.Count > 0)
        {
            query.Append("FROM ");
            foreach (string tableName in selectedTables)
            {
                query.Append(tableName);
                query.Append(',');
            }
            query.Remove(query.Length - 1, 1); // Trim the last comma inserted by foreach loop
            query.Append(' ');
        }

        // Output joins
        if (joins.Count > 0)
        {
            foreach (var clause in joins)
            {
                string joinString = string.Empty;
                switch (clause.JoinType)
                {
                    case JoinType.InnerJoin: joinString = "INNER JOIN"; break;
                    case JoinType.OuterJoin: joinString = "OUTER JOIN"; break;
                    case JoinType.LeftJoin: joinString = "LEFT JOIN"; break;
                    case JoinType.RightJoin: joinString = "RIGHT JOIN"; break;
                }
                joinString += " " + EncloseTable(clause.ToTable) + " ON ";

                //string fromField = CreateFieldName(clause.FromTable, clause.FromColumn);
                string toField = CreateFieldName(clause.ToTable, clause.ToColumn);

                joinString += CreateComparisonClause(clause.FromTable, clause.FromColumn, clause.ComparisonOperator, new SqlLiteral(toField));

                query.Append(joinString);
                query.Append(' ');
            }
        }

        // Output where statement
        if (!whereStatement.IsNullOrEmpty() || !string.IsNullOrEmpty(whereStatement.Literal))
        {
            query.Append(CreateWhereStatement(whereStatement, false));

            //query.Append(" WHERE ");
            //query.Append(whereStatement.BuildWhereStatement());
        }

        // Output GroupBy statement
        if (groupByColumns.Count > 0)
        {
            query.Append("GROUP BY ");
            foreach (string column in groupByColumns)
            {
                query.Append(column);
                query.Append(',');
            }
            query.Remove(query.Length - 1, 1);
            query.Append(' ');
        }

        // Output having statement
        if (!havingStatement.IsNullOrEmpty() || !string.IsNullOrEmpty(havingStatement.Literal))
        {
            // Check if a Group By Clause was set
            if (groupByColumns.Count == 0)
            {
                throw new Exception("Having statement was set without Group By");
            }

            query.Append(CreateWhereStatement(havingStatement, true));
            //query.Append(" HAVING ");
            //query.Append(havingStatement.BuildWhereStatement());
        }

        // Output OrderBy statement
        bool hasOrderByLiteral = !string.IsNullOrWhiteSpace(orderByLiteral);
        if (hasOrderByLiteral)
        {
            query.Append($"ORDER BY {orderByLiteral}");
        }

        if (orderByStatement.Count > 0)
        {
            query.Append(hasOrderByLiteral ? "AND " : "ORDER BY ");
            foreach (var clause in orderByStatement)
            {
                string orderByClause = string.Empty;
                switch (clause.SortDirection)
                {
                    case SortDirection.Ascending: orderByClause = clause.FieldName + " ASC"; break;
                    case SortDirection.Descending: orderByClause = clause.FieldName + " DESC"; break;
                }
                query.Append(orderByClause);
                query.Append(',');
            }
            query.Remove(query.Length - 1, 1); // Trim the last comma inserted by foreach loop
            query.Append(' ');
        }

        // Output Top clause
        if (takeCount > 0)
        {
            query.Append("LIMIT ");
            query.Append(takeCount);

            if (skipCount > 0)
            {
                query.Append(" OFFSET ");
                query.Append(skipCount);
            }
        }

        return query.ToString().Trim();
    }

    /// <summary>
    /// Wraps an identifier in PostgreSQL double quotes.
    /// </summary>
    /// <param name="identifier">The table, column, or alias to quote.</param>
    /// <returns><paramref name="identifier"/> wrapped in double quotes.</returns>
    /// <remarks>
    /// Characters already in <paramref name="identifier"/>, including double quotes, are copied unchanged.
    /// </remarks>
    protected override string EncloseIdentifier(string identifier) => string.Concat('"', identifier, '"');

    /// <summary>
    /// Formats a value for PostgreSQL, writing a <see cref="bool"/> as <c>true</c> or <c>false</c>.
    /// </summary>
    /// <param name="someValue">The value to format.</param>
    /// <returns>
    /// <c>true</c> or <c>false</c> when <paramref name="someValue"/> is a <see cref="bool"/>.
    /// For any other non-null value, the text produced by <see cref="BaseSelectQueryBuilder.FormatSQLValue(object)"/>.
    /// </returns>
    /// <exception cref="NullReferenceException">Thrown when <paramref name="someValue"/> is <see langword="null"/>.</exception>
    protected override string FormatSQLValue(object someValue)
    {
        var type = someValue.GetType();

        return type.Name == "Boolean" ? (bool)someValue ? "true" : "false" : base.FormatSQLValue(someValue);
    }
}
