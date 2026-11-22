// Based on code by Ewout Stortenbeker
// CodeEngine Framework (http://www.code-engine.com/)
// Email: 4ewout@gmail.com
// The version used in here has been heavily modified from the original

using System.Text;
using Extenso.Collections;

namespace Extenso.Data.QueryBuilder;

/// <summary>
/// Builds a SQL Server <c>SELECT</c> statement and quotes identifiers with square brackets.
/// </summary>
public class SqlServerSelectQueryBuilder : BaseSelectQueryBuilder
{
    /// <summary>
    /// Returns the SQL Server <c>SELECT</c> statement represented by this builder.
    /// </summary>
    /// <returns>The <c>SELECT</c> text, with leading and trailing whitespace removed.</returns>
    /// <remarks>
    /// Clauses are written in this order: <c>SELECT</c>, optional <c>DISTINCT</c>, optional <c>TOP</c>, the select list, <c>FROM</c>, joins, <c>WHERE</c>, <c>GROUP BY</c>, <c>HAVING</c>, <c>ORDER BY</c>, and <c>OFFSET</c>/<c>FETCH</c>.
    /// <c>TOP</c> is written when the row limit is positive and the offset is zero.
    /// When both are positive, the statement ends with <c>OFFSET skip ROWS FETCH NEXT take ROWS ONLY</c>.
    /// A negative offset writes neither <c>TOP</c> nor <c>OFFSET</c>/<c>FETCH</c>.
    /// An offset is omitted unless the row limit is also positive.
    /// An empty select list emits <c>Table.*</c> when one table is selected and <c>*</c> otherwise.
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

        if (takeCount > 0 && skipCount == 0)
        {
            query.Append("TOP ");
            query.Append(takeCount);
            query.Append(' ');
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

        if (takeCount > 0 && skipCount > 0)
        {
            query.AppendFormat("OFFSET {0} ROWS FETCH NEXT {1} ROWS ONLY", skipCount, takeCount);
        }

        return query.ToString().Trim();
    }

    /// <summary>
    /// Wraps an identifier in SQL Server square brackets.
    /// </summary>
    /// <param name="identifier">The table, column, or alias to quote.</param>
    /// <returns><paramref name="identifier"/> wrapped in <c>[</c> and <c>]</c>.</returns>
    /// <remarks>
    /// Characters already in <paramref name="identifier"/>, including brackets, are copied unchanged.
    /// </remarks>
    protected override string EncloseIdentifier(string identifier) => string.Concat('[', identifier, ']');
}
