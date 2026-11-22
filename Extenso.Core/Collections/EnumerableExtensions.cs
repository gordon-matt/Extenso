using System.Collections;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace Extenso.Collections;

/// <summary>
/// Provides a set of static methods for querying and manipulating objects that implement <see cref="IEnumerable{T}"/>.
/// </summary>
public static class EnumerableExtensions
{
    extension(IEnumerable source)
    {
        /// <summary>
        /// Creates a <see cref="List{T}"/> by converting each element in the specified <see cref="IEnumerable"/> to the specified type.
        /// </summary>
        /// <typeparam name="T">The type to convert the elements of source to.</typeparam>
        /// <returns>A <see cref="List{T}"/> that contains elements from the input sequence.</returns>
        public List<T> ToListOf<T>() =>
            (from object item in source select item.ConvertTo<T>()).ToList();
    }

    extension<T>(IEnumerable<T> source)
    {
        /// <summary>
        /// If source is already a <see cref="HashSet{T}"/>, then returns as-is. Else, a ToHashSet() is performed.
        /// Simply performing a ToHashSet() will always create a new HashSet.
        /// </summary>
        /// <returns>A <see cref="HashSet{T}"/> that contains elements from the input sequence.</returns>
        public HashSet<T> AsHashSet() => source is HashSet<T> ? source as HashSet<T> : source.ToHashSet();

        /// <summary>
        /// If source is already a <see cref="List{T}"/>, then returns as-is. Else, a ToList() is performed.
        /// Simply performing a ToList() will always create a new list.
        /// </summary>
        /// <returns>A <see cref="List{T}"/> that contains elements from the input sequence.</returns>
        public List<T> AsList() => source is List<T> ? source as List<T> : source.ToList();

        /// <summary>
        /// Determines whether a sequence contains any of the specified elements by using the default equality comparer.
        /// </summary>
        /// <param name="values">The values to locate in the sequence.</param>
        /// <returns>true if the source sequence contains an element that has any of the specified values; otherwise, false.</returns>
        public bool ContainsAny(params T[] values) =>
            values.Any(source.Contains);

        /// <summary>
        /// Determines whether a sequence contains any of the specified elements by using the default equality comparer.
        /// </summary>
        /// <param name="values">The values to locate in the sequence.</param>
        /// <returns>true if the source sequence contains an element that has any of the specified values; otherwise, false.</returns>
        public bool ContainsAny(IEnumerable<T> values) =>
            values.Any(source.Contains);

        /// <summary>
        /// Determines whether a sequence contains all of the specified elements by using the default equality comparer.
        /// </summary>
        /// <param name="values">The values to locate in the sequence.</param>
        /// <returns>true if the source sequence contains all of the specified values; otherwise, false.</returns>
        public bool ContainsAll(params T[] values) =>
            values.All(source.Contains);

        /// <summary>
        /// Determines whether a sequence contains all of the specified elements by using the default equality comparer.
        /// </summary>
        /// <param name="values">The values to locate in the sequence.</param>
        /// <returns>true if the source sequence contains all of the specified values; otherwise, false.</returns>
        public bool ContainsAll(IEnumerable<T> values) =>
            values.All(source.Contains);

        /// <summary>
        /// Returns a collection of elements that contains the descendant elements of the same type in source.
        /// </summary>
        /// <param name="descendBy">A function to find the child collection to descend by.</param>
        /// <returns>A collection of elements that contains the descendant elements of the same type in source.</returns>
        public IEnumerable<T> Descendants(Func<T, IEnumerable<T>> descendBy)
        {
            foreach (var value in source)
            {
                yield return value;

                foreach (var child in descendBy(value).Descendants<T>(descendBy))
                {
                    yield return child;
                }
            }
        }

        /// <summary>
        /// Gets the flatten.
        /// </summary>
        /// <param name="selector">The selector to apply.</param>
        /// <returns>The flatten.</returns>
        public IEnumerable<T> Flatten(Func<T, IEnumerable<T>> selector)
        {
            var queue = new Queue<T>();
            foreach (var item in source)
            {
                queue.Enqueue(item);
            }

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                yield return current;

                var children = selector(current);
                if (children is null)
                {
                    continue;
                }

                foreach (var child in children)
                {
                    queue.Enqueue(child);
                }
            }
        }

        /// <summary>
        /// Performs the specified action on each element of the <see cref="IEnumerable{T}"/>.
        /// </summary>
        /// <param name="action">The <see cref="Action{T}"/> delegate to perform on each element of the <see cref="IEnumerable{T}"/>.</param>
        public void ForEach(Action<T> action)
        {
            foreach (var item in source)
            {
                action(item);
            }
        }

        /// <summary>
        /// Determines whether the sequence contains more than (n) elements.
        /// </summary>
        /// <param name="n">The number of elements to look for.</param>
        /// <returns>true if the number of elements is greater than (n); otherwise false.</returns>
        public bool HasMoreThan(int n)
        {
            if (source is null)
            {
                return false;
                //throw new ArgumentNullException("source");
            }

            if (source is T[] array)
            {
                return array.Length > n;
            }

            if (source is ICollection<T> collection)
            {
                return collection.Count > n;
            }

            using var enumerator = source.GetEnumerator();
            for (int i = 0; i < n + 1; i++)
            {
                if (!enumerator.MoveNext())
                {
                    return false;
                }
                ;
            }
            return true;
        }

        /// <summary>
        /// Indicates whether the specified <see cref="IEnumerable{T}"/> is null or empty
        /// </summary>
        /// <returns>true if the <see cref="IEnumerable{T}"/> is null or empty; otherwise, false.</returns>
        public bool IsNullOrEmpty() =>
            source is null || !source.FastAny();

        /// <summary>
        /// Concatenates the members of a sequence, using the specified separator between each member.
        /// </summary>
        /// <param name="separator">The string to use as a separator. separator is included in the returned string only if source has more than one element.</param>
        /// <returns>A string that consists of the members of values delimited by the separator string.</returns>
        public string Join(string separator = ",") =>
            string.Join(separator, source);

        /// <summary>
        /// Concatenates the members of a sequence, using the specified separator between each member.
        /// </summary>
        /// <typeparam name="TResult">The type of the result returned by selector.</typeparam>
        /// <param name="selector">A function to extract a value from each element.</param>
        /// <param name="separator">The string to use as a separator. separator is included in the returned string only if source has more than one element.</param>
        /// <returns>A string that consists of the members of values returned by selector and delimited by the separator string.</returns>
        public string Join<TResult>(Func<T, TResult> selector, string separator = ",") =>
            source.Select(selector).Join(separator);

        /// <summary>
        /// Returns the projected value that occurs most often in this sequence.
        /// </summary>
        /// <typeparam name="TProp">The type of the projected value.</typeparam>
        /// <param name="selector">Selects the value to count from each element.</param>
        /// <returns>The <typeparamref name="TProp"/> value with the highest number of occurrences.</returns>
        /// <remarks>Throws <see cref="InvalidOperationException"/> when the sequence is empty.</remarks>
        public TProp MostOccurring<TProp>(Func<T, TProp> selector) =>
            source.GroupBy(selector).OrderByDescending(x => x.Count()).First().Key;

        /// <summary>
        /// Returns the projected value that occurs most often, or the default value of <typeparamref name="TProp"/> when this sequence is null or empty.
        /// </summary>
        /// <typeparam name="TProp">The type of the projected value.</typeparam>
        /// <param name="selector">Selects the value to count from each element.</param>
        /// <returns>The most common projected value, or <see langword="default"/> when this sequence is null or empty.</returns>
        public TProp MostOccurringOrDefault<TProp>(Func<T, TProp> selector) =>
            source.IsNullOrEmpty() ? default : source.MostOccurring(selector);

        /// <summary>
        /// Produces the set union of two sequences by using the default equality comparer. If either of the sequences is null or empty, the other sequence is returned.
        /// </summary>
        /// <param name="second">The <see cref="IEnumerable{T}"/> whose distinct elements form the second set for the union.</param>
        /// <returns>An <see cref="IEnumerable{T}"/> that contains the elements from both input sequences, excluding duplicates.</returns>
        public IEnumerable<T> SafeUnion(IEnumerable<T> second)
        {
            if (source.IsNullOrEmpty())
            {
                return second;
            }
            else if (second.IsNullOrEmpty())
            {
                return source;
            }
            return source.Union(second);
        }

        /// <summary>
        /// Splits the given collection into chunks of the given size.
        /// </summary>
        /// <param name="size">The number of elements for a single chunk.</param>
        /// <returns>All the elements of source split into chunks of the given size.</returns>
        public IEnumerable<IEnumerable<T>> ToChunks(int size)
        {
            if (size <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(size), "Chunk size must be greater than zero.");
            }

            if (source is null)
            {
                yield break;
            }

            var chunk = new List<T>(size);

            foreach (var element in source)
            {
                chunk.Add(element);

                if (chunk.Count == size)
                {
                    yield return chunk;
                    chunk = new List<T>(size);
                }
            }

            if (chunk.Count > 0)
            {
                yield return chunk;
            }
        }

        /// <summary>
        /// Returns a string containing the elements of source in CSV format.
        /// </summary>
        /// <param name="outputColumnNames">Specifies whether to output column names or not.</param>
        /// <param name="alwaysEnquote"><see langword="true"/> to wrap every field in double quotes. <see langword="false"/> to quote a field only when it contains a comma, and to replace newlines and tabs in unquoted fields with spaces.</param>
        /// <returns>A string containing the elements of source in CSV format.</returns>
        public string ToCsv(bool outputColumnNames = true, bool alwaysEnquote = true) =>
            ToDelimited(source, ",", outputColumnNames, alwaysEnquote);

        /// <summary>
        /// Writes the elements to file in CSV format.
        /// </summary>
        /// <param name="filePath">The full path of the file to write to.</param>
        /// <param name="outputColumnNames">Specifies whether to output column names or not.</param>
        /// <param name="alwaysEnquote"><see langword="true"/> to wrap every field in double quotes. <see langword="false"/> to quote a field only when it contains a comma, and to replace newlines and tabs in unquoted fields with spaces.</param>
        /// <returns><see langword="true"/> when the file is written; <see langword="false"/> when writing throws <see cref="IOException"/> or another exception.</returns>
        public bool ToCsv(string filePath, bool outputColumnNames = true, bool alwaysEnquote = true) =>
            ToDelimited(source, ",", filePath, outputColumnNames, alwaysEnquote);

        /// <summary>
        /// Returns a delimited string containing the elements of source.
        /// </summary>
        /// <param name="delimiter">The character(s) used to separate the property values of each element in source.</param>
        /// <param name="outputColumnNames">Specifies whether to output column names or not.</param>
        /// <param name="alwaysEnquote"><see langword="true"/> to wrap every field in double quotes. <see langword="false"/> to quote a field only when it contains <paramref name="delimiter"/>, and to replace newlines and tabs in unquoted fields with spaces.</param>
        /// <returns>A delimited string containing the elements of source.</returns>
        /// <remarks>
        /// Each public instance property is written with <see cref="object.ToString"/>, and quotation marks in a value are doubled. A null property value throws <see cref="NullReferenceException"/>.
        /// </remarks>
        public string ToDelimited(string delimiter = ",", bool outputColumnNames = true, bool alwaysEnquote = true)
        {
            var sb = new StringBuilder(2000);

            var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            #region Column Names

            if (outputColumnNames)
            {
                foreach (var propertyInfo in properties)
                {
                    sb.Append(propertyInfo.Name);
                    sb.Append(delimiter);
                }
                sb.Remove(sb.Length - 1, 1);
                sb.Append(Environment.NewLine);
            }

            #endregion Column Names

            #region Rows (Data)

            foreach (var element in source)
            {
                foreach (var propertyInfo in properties)
                {
                    string value = propertyInfo.GetValue(element).ToString().Replace("\"", "\"\"");

                    if (alwaysEnquote || value.Contains(delimiter))
                    {
                        sb.Append(value.EnquoteDouble());
                    }
                    else
                    {
                        value = Regex.Replace(value, @"\r\n", " ");
                        value = Regex.Replace(value, @"\t|\r|\n", " ");
                        sb.Append(value);
                    }

                    sb.Append(delimiter);
                }

                // Remove trailing comma
                sb.Remove(sb.Length - 1, 1);
                sb.Append(Environment.NewLine);
            }

            #endregion Rows (Data)

            return sb.ToString();
        }

        /// <summary>
        /// Writes the elements to file using the specified delimiter.
        /// </summary>
        /// <param name="filePath">The full path of the file to write to.</param>
        /// <param name="delimiter">The character(s) used to separate the property values of each element in source.</param>
        /// <param name="outputColumnNames">Specifies whether to output column names or not.</param>
        /// <param name="alwaysEnquote"><see langword="true"/> to wrap every field in double quotes. <see langword="false"/> to quote a field only when it contains <paramref name="delimiter"/>, and to replace newlines and tabs in unquoted fields with spaces.</param>
        /// <returns><see langword="true"/> when the file is written; <see langword="false"/> when writing throws <see cref="IOException"/> or another exception.</returns>
        public bool ToDelimited(
            string filePath,
            string delimiter = ",",
            bool outputColumnNames = true,
            bool alwaysEnquote = true) =>
            source.ToDelimited(delimiter, outputColumnNames, alwaysEnquote).ToFile(filePath);

        /// <summary>
        /// Creates and returns a <see cref="DataTable"/> from the elements in the given sequence.
        /// </summary>
        /// <param name="convertNullableTypes"><see langword="true"/> to use the underlying type of a nullable property and to store <see langword="null"/> values as <see cref="DBNull.Value"/>.</param>
        /// <returns>A new <see cref="DataTable"/> containing columns and rows based on the elements in source.</returns>
        public DataTable ToDataTable(bool convertNullableTypes = false) =>
            source.ToDataTable(string.Concat(typeof(T).Name, "_Table"), convertNullableTypes);

        /// <summary>
        /// Creates and returns a <see cref="DataTable"/> from the elements in the given sequence.
        /// </summary>
        /// <param name="tableName">The value to set for the <see cref="DataTable.TableName"/> property.</param>
        /// <param name="convertNullableTypes">If true, will convert nullable types to their underlying types. Useful for cases like SQL bulk insert.</param>
        /// <returns>A new <see cref="DataTable"/> containing columns and rows based on the elements in source.</returns>
        public DataTable ToDataTable(string tableName, bool convertNullableTypes = false)
        {
            var table = new DataTable(tableName) { Locale = CultureInfo.InvariantCulture };

            var properties = typeof(T).GetProperties();

            #region If T Is String Or Has No Properties

            if (properties.IsNullOrEmpty() || typeof(T) == typeof(string))
            {
                table.Columns.Add(new DataColumn("Value", typeof(string)));

                foreach (var item in source)
                {
                    var row = table.NewRow();
                    row["Value"] = item.ToString();
                    table.Rows.Add(row);
                }

                return table;
            }

            #endregion If T Is String Or Has No Properties

            #region Else Normal Collection

            foreach (var property in properties)
            {
                if (convertNullableTypes)
                {
                    table.Columns.Add(new DataColumn(
                        property.Name,
                        Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType));
                }
                else
                {
                    table.Columns.Add(new DataColumn(property.Name, property.PropertyType));
                }
            }

            foreach (var item in source)
            {
                var row = table.NewRow();

                foreach (var property in properties)
                {
                    row[property.Name] = convertNullableTypes ? property.GetValue(item, null) ?? DBNull.Value : property.GetValue(item, null);
                }

                table.Rows.Add(row);
            }

            #endregion Else Normal Collection

            return table;
        }

        // http://stackoverflow.com/questions/17971921/how-to-convert-row-to-column-in-linq-and-sql
        /// <summary>
        /// Creates a <see cref="DataTable"/> with the columns, rows and data determined by the given selector functions.
        /// </summary>
        /// <typeparam name="TColumn">The type of the result returned by columnSelector.</typeparam>
        /// <typeparam name="TRow">The type of the result returned by rowSelector.</typeparam>
        /// <typeparam name="TData">The type of the result returned by dataSelector.</typeparam>
        /// <param name="columnSelector">A function to extract values from the elements which are to determine the columns.</param>
        /// <param name="rowSelector">A function to extract values from the elements which are to determine the rows.</param>
        /// <param name="dataSelector">A function to extract values from the elements which are to determine the data.</param>
        /// <returns>A <see cref="DataTable"/> with the columns, rows and data determined by the given selector functions.</returns>
        public DataTable ToPivotTable<TColumn, TRow, TData>(
            Func<T, TColumn> columnSelector,
            Expression<Func<T, TRow>> rowSelector,
            Func<IEnumerable<T>, TData> dataSelector)
        {
            var table = new DataTable();
            string rowName = ((MemberExpression)rowSelector.Body).Member.Name;
            table.Columns.Add(new DataColumn(rowName, typeof(TRow)));
            var columns = source.Select(columnSelector).Distinct();

            foreach (var column in columns)
            {
                table.Columns.Add(new DataColumn(column.ToString(), typeof(TData)));
            }

            var rows = source
                .GroupBy(rowSelector.Compile())
                .Select(rowGroup => new
                {
                    rowGroup.Key,
                    Values = columns.GroupJoin(
                        rowGroup,
                        c => c,
                        r => columnSelector(r),
                        (c, columnGroup) => dataSelector(columnGroup))
                });

            foreach (var row in rows)
            {
                var dataRow = table.NewRow();
                var items = row.Values.Cast<object>().ToList();
                items.Insert(0, row.Key);
                dataRow.ItemArray = items.ToArray();
                table.Rows.Add(dataRow);
            }

            return table;
        }

        /// <summary>
        /// Creates a <see cref="DataTable"/> with the columns, rows and data determined by the given selector functions.
        /// </summary>
        /// <typeparam name="TColumn">The type of the result returned by columnSelector.</typeparam>
        /// <typeparam name="TRow1">The type of the result returned by row1Selector.</typeparam>
        /// <typeparam name="TRow2">The type of the result returned by row2Selector.</typeparam>
        /// <typeparam name="TData">The type of the result returned by dataSelector.</typeparam>
        /// <param name="columnSelector">A function to extract values from the elements which are to determine the columns.</param>
        /// <param name="row1Selector">A function to extract values from the elements which are to determine the first set of rows.</param>
        /// <param name="row2Selector">A function to extract values from the elements which are to determine the second set of rows.</param>
        /// <param name="dataSelector">A function to extract values from the elements which are to determine the data.</param>
        /// <returns>A <see cref="DataTable"/> with the columns, rows and data determined by the given selector functions.</returns>
        public DataTable ToPivotTable<TColumn, TRow1, TRow2, TData>(
            Func<T, TColumn> columnSelector,
            Expression<Func<T, TRow1>> row1Selector,
            Expression<Func<T, TRow2>> row2Selector,
            Func<IEnumerable<T>, TData> dataSelector)
        {
            var table = new DataTable();

            string row1Name = ((MemberExpression)row1Selector.Body).Member.Name;
            table.Columns.Add(new DataColumn(row1Name, typeof(TRow1)));

            string row2Name = ((MemberExpression)row2Selector.Body).Member.Name;
            table.Columns.Add(new DataColumn(row2Name, typeof(TRow2)));

            var columns = source.Select(columnSelector).Distinct();

            foreach (var column in columns)
            {
                table.Columns.Add(new DataColumn(column.ToString(), typeof(TData)));
            }

            var rows = source
                .GroupBy(x => new { Row1Value = row1Selector.Compile()(x), Row2Value = row2Selector.Compile()(x) })
                .Select(rowGroup => new
                {
                    rowGroup.Key.Row1Value,
                    rowGroup.Key.Row2Value,
                    Values = columns.GroupJoin(
                        rowGroup,
                        c => c,
                        r => columnSelector(r),
                        (c, columnGroup) => dataSelector(columnGroup))
                });

            foreach (var row in rows)
            {
                var dataRow = table.NewRow();
                var items = row.Values.Cast<object>().ToList();
                items.Insert(0, row.Row2Value);
                items.Insert(0, row.Row1Value);
                dataRow.ItemArray = items.ToArray();
                table.Rows.Add(dataRow);
            }

            return table;
        }

        /// <summary>
        /// Creates a <see cref="DataTable"/> with the columns, rows and data determined by the given selector functions.
        /// </summary>
        /// <typeparam name="TColumn">The type of the result returned by columnSelector.</typeparam>
        /// <typeparam name="TRow1">The type of the result returned by row1Selector.</typeparam>
        /// <typeparam name="TRow2">The type of the result returned by row2Selector.</typeparam>
        /// <typeparam name="TRow3">The type of the result returned by row3Selector.</typeparam>
        /// <typeparam name="TData">The type of the result returned by dataSelector.</typeparam>
        /// <param name="columnSelector">A function to extract values from the elements which are to determine the columns.</param>
        /// <param name="row1Selector">A function to extract values from the elements which are to determine the first set of rows.</param>
        /// <param name="row2Selector">A function to extract values from the elements which are to determine the second set of rows.</param>
        /// <param name="row3Selector">A function to extract values from the elements which are to determine the third set of rows.</param>
        /// <param name="dataSelector">A function to extract values from the elements which are to determine the data.</param>
        /// <returns>A <see cref="DataTable"/> with the columns, rows and data determined by the given selector functions.</returns>
        public DataTable ToPivotTable<TColumn, TRow1, TRow2, TRow3, TData>(
            Func<T, TColumn> columnSelector,
            Expression<Func<T, TRow1>> row1Selector,
            Expression<Func<T, TRow2>> row2Selector,
            Expression<Func<T, TRow3>> row3Selector,
            Func<IEnumerable<T>, TData> dataSelector)
        {
            var table = new DataTable();

            string row1Name = ((MemberExpression)row1Selector.Body).Member.Name;
            table.Columns.Add(new DataColumn(row1Name, typeof(TRow1)));

            string row2Name = ((MemberExpression)row2Selector.Body).Member.Name;
            table.Columns.Add(new DataColumn(row2Name, typeof(TRow2)));

            string row3Name = ((MemberExpression)row3Selector.Body).Member.Name;
            table.Columns.Add(new DataColumn(row3Name, typeof(TRow3)));

            var columns = source.Select(columnSelector).Distinct();

            foreach (var column in columns)
            {
                table.Columns.Add(new DataColumn(column.ToString(), typeof(TData)));
            }

            var rows = source
                .GroupBy(x => new
                {
                    Row1Value = row1Selector.Compile()(x),
                    Row2Value = row2Selector.Compile()(x),
                    Row3Value = row3Selector.Compile()(x)
                })
                .Select(rowGroup => new
                {
                    rowGroup.Key.Row1Value,
                    rowGroup.Key.Row2Value,
                    rowGroup.Key.Row3Value,
                    Values = columns.GroupJoin(
                        rowGroup,
                        c => c,
                        r => columnSelector(r),
                        (c, columnGroup) => dataSelector(columnGroup))
                });

            foreach (var row in rows)
            {
                var dataRow = table.NewRow();
                var items = row.Values.Cast<object>().ToList();
                items.Insert(0, row.Row3Value);
                items.Insert(0, row.Row2Value);
                items.Insert(0, row.Row1Value);
                dataRow.ItemArray = items.ToArray();
                table.Rows.Add(dataRow);
            }

            return table;
        }

        /// <summary>
        /// Creates a <see cref="Queue{T}"/> from an <see cref="IEnumerable{T}"/>.
        /// </summary>
        /// <returns>A <see cref="Queue{T}"/> that contains elements from the input sequence.</returns>
        public Queue<T> ToQueue()
        {
            var queue = new Queue<T>();
            foreach (var item in source)
            {
                queue.Enqueue(item);
            }
            return queue;
        }

        /// <summary>
        /// Creates a <see cref="ReadOnlyCollection{T}"/> from an <see cref="IEnumerable{T}"/>.
        /// </summary>
        /// <returns>A <see cref="ReadOnlyCollection{T}"/> that contains elements from the input sequence.</returns>
        public ReadOnlyCollection<T> ToReadOnlyCollection() =>
            new(source.ToList());

        /// <summary>
        /// Creates a <see cref="Stack{T}"/> from an <see cref="IEnumerable{T}"/>.
        /// </summary>
        /// <returns>A <see cref="Stack{T}"/> that contains elements from the input sequence.</returns>
        public Stack<T> ToStack()
        {
            var stack = new Stack<T>();
            foreach (var item in source.Reverse())
            {
                stack.Push(item);
            }
            return stack;
        }

        internal bool FastAny()
        {
            ArgumentNullException.ThrowIfNull(source);

            if (source is T[] array)
            {
                return array.Length > 0;
            }

            if (source is ICollection<T> collection)
            {
                return collection.Count > 0;
            }

            using var enumerator = source.GetEnumerator();
            return enumerator.MoveNext();
        }
    }
}