using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using Extenso.AspNetCore.Mvc.ViewFeatures;
using Extenso.Collections;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace Extenso.AspNetCore.Mvc.Rendering;

/// <summary>
/// Specifies the HTML <c>target</c> attribute written by <see cref="HtmlHelperExtensions"/> link helpers.
/// </summary>
public enum PageTarget : byte
{
    /// <summary>
    /// Omits the <c>target</c> attribute.
    /// </summary>
    Default = 0,

    /// <summary>
    /// Writes <c>target="_blank"</c>.
    /// </summary>
    Blank = 1,

    /// <summary>
    /// Writes <c>target="_parent"</c>.
    /// </summary>
    Parent = 2,

    /// <summary>
    /// Writes <c>target="_self"</c>.
    /// </summary>
    Self = 3,

    /// <summary>
    /// Writes <c>target="_top"</c>.
    /// </summary>
    Top = 4
}

/// <summary>
/// Provides <see cref="IHtmlHelper"/> extensions that render images, lists, check boxes, tables, and culture or time-zone drop-downs.
/// </summary>
public static class HtmlHelperExtensions
{
    extension(IHtmlHelper html)
    {
        #region Images

        /// <summary>
        /// Renders an <c>img</c> whose source is a Base64 data URL for an embedded assembly resource.
        /// </summary>
        /// <param name="url">The URL helper used to resolve the image address. The data URL is passed through <see cref="IUrlHelper.Content(string)"/>.</param>
        /// <param name="assembly">The assembly that contains the manifest resource.</param>
        /// <param name="resourceName">The manifest resource name.</param>
        /// <param name="alt">The <c>alt</c> text. An empty or <see langword="null"/> value omits the attribute.</param>
        /// <param name="htmlAttributes">Additional attributes, or <see langword="null"/>.</param>
        /// <returns>A self-closing <c>img</c> element.</returns>
        /// <remarks>The data URL media type is always <c>image/jpg</c>, regardless of the resource's actual format.</remarks>
        public IHtmlContent EmbeddedImage(IUrlHelper url, Assembly assembly, string resourceName, string alt, object htmlAttributes = null)
        {
            string base64 = string.Empty;
            using (var resourceStream = assembly.GetManifestResourceStream(resourceName))
            using (var memoryStream = new MemoryStream())
            {
                resourceStream.CopyTo(memoryStream);
                memoryStream.Seek(0, SeekOrigin.Begin);
                base64 = Convert.ToBase64String(memoryStream.ToArray());
            }

            return Image(html, url, $"data:image/jpg;base64,{base64}", alt, htmlAttributes);
        }

        /// <summary>
        /// Renders a self-closing <c>img</c> element.
        /// </summary>
        /// <param name="url">The URL helper used to resolve <paramref name="src"/> with <see cref="IUrlHelper.Content(string)"/>.</param>
        /// <param name="src">The image address, including an app-relative path such as <c>~/images/logo.png</c>.</param>
        /// <param name="alt">The <c>alt</c> text. An empty or <see langword="null"/> value omits the attribute.</param>
        /// <param name="htmlAttributes">Additional attributes, or <see langword="null"/>.</param>
        /// <returns>The <c>img</c> element.</returns>
        public IHtmlContent Image(IUrlHelper url, string src, string alt, object htmlAttributes = null)
        {
            var builder = new TagBuilder("img")
            {
                TagRenderMode = TagRenderMode.SelfClosing
            };
            builder.MergeAttribute("src", url.Content(src));

            if (!string.IsNullOrEmpty(alt))
            {
                builder.MergeAttribute("alt", alt);
            }

            builder.MergeAttributes(HtmlHelper.AnonymousObjectToHtmlAttributes(htmlAttributes));

            return new HtmlString(builder.Build());
        }

        /// <summary>
        /// Renders an <c>a</c> element whose content is an image.
        /// </summary>
        /// <param name="url">The URL helper used to resolve <paramref name="src"/>.</param>
        /// <param name="src">The image address.</param>
        /// <param name="alt">The image <c>alt</c> text.</param>
        /// <param name="href">The link address written to <c>href</c>. It is not passed through <see cref="IUrlHelper.Content(string)"/>.</param>
        /// <param name="aHtmlAttributes">Attributes for the <c>a</c> element, or <see langword="null"/>.</param>
        /// <param name="imgHtmlAttributes">Attributes for the <c>img</c> element, or <see langword="null"/>.</param>
        /// <param name="target">The browsing context for the link. <see cref="PageTarget.Default"/> omits <c>target</c>.</param>
        /// <returns>The <c>a</c> element.</returns>
        public IHtmlContent ImageLink(IUrlHelper url, string src, string alt, string href, object aHtmlAttributes = null, object imgHtmlAttributes = null, PageTarget target = PageTarget.Default)
        {
            var builder = new TagBuilder("a");
            builder.MergeAttribute("href", href);

            switch (target)
            {
                case PageTarget.Blank: builder.MergeAttribute("target", "_blank"); break;
                case PageTarget.Parent: builder.MergeAttribute("target", "_parent"); break;
                case PageTarget.Self: builder.MergeAttribute("target", "_self"); break;
                case PageTarget.Top: builder.MergeAttribute("target", "_top"); break;
            }

            builder.MergeAttributes(HtmlHelper.AnonymousObjectToHtmlAttributes(aHtmlAttributes));

            var img = html.Image(url, src, alt, imgHtmlAttributes);

            builder.InnerHtml.AppendHtml(img.ToString());

            return new HtmlString(builder.Build());
        }

        #endregion Images

        /// <summary>
        /// Renders a drop-down whose options are the integers from <paramref name="min"/> through <paramref name="max"/>, inclusive.
        /// </summary>
        /// <param name="name">The form field name.</param>
        /// <param name="min">The first integer option.</param>
        /// <param name="max">The last integer option.</param>
        /// <param name="selected">The selected integer, or <see langword="null"/> to leave the selection to the empty option.</param>
        /// <param name="emptyText">The text of an empty option inserted at the start, or <see langword="null"/> to omit it.</param>
        /// <param name="htmlAttributes">Additional attributes, or <see langword="null"/>.</param>
        /// <returns>The drop-down rendered by <see cref="IHtmlHelper.DropDownList"/>.</returns>
        public IHtmlContent NumbersDropDown(string name, int min, int max, int? selected = null, string emptyText = null, object htmlAttributes = null)
        {
            var numbers = new List<int>();
            for (int i = min; i <= max; i++)
            {
                numbers.Add(i);
            }

            var selectList = numbers.ToSelectList(value => value, text => text.ToString(), selected, emptyText);

            return html.DropDownList(name, selectList, htmlAttributes);
        }

        #region Other

        /// <summary>
        /// Renders a self-closing <c>input type="file"</c>.
        /// </summary>
        /// <param name="name">The <c>name</c> and the source of the <c>id</c>. An empty name omits the <c>name</c> attribute. Invalid id characters are replaced with underscores.</param>
        /// <param name="htmlAttributes">Additional attributes, or <see langword="null"/>.</param>
        /// <returns>The file input.</returns>
        public IHtmlContent FileUpload(string name, object htmlAttributes = null)
        {
            var builder = new TagBuilder("input")
            {
                TagRenderMode = TagRenderMode.SelfClosing
            };
            builder.MergeAttribute("type", "file");
            builder.GenerateId(name, "_");

            if (!string.IsNullOrEmpty(name))
            {
                builder.MergeAttribute("name", name);
            }

            builder.MergeAttributes(HtmlHelper.AnonymousObjectToHtmlAttributes(htmlAttributes));

            return new HtmlString(builder.Build());
        }

        /// <summary>
        /// Returns a JavaScript statement that assigns the JSON for <paramref name="item"/> to a <c>const</c> named <paramref name="name"/>.
        /// </summary>
        /// <typeparam name="TEntity">The type of the value to serialize.</typeparam>
        /// <param name="name">The JavaScript identifier. It is inserted as written and is not encoded.</param>
        /// <param name="item">The value to serialize.</param>
        /// <returns>An <see cref="IHtmlContent"/> containing <c>const {name} = {json};</c>, intended for use inside a <c>script</c> element.</returns>
        public IHtmlContent JsonObject<TEntity>(string name, TEntity item) => new HtmlString($"const {name} = {item.JsonSerialize()};");

        #endregion Other

        #region CheckBoxList

        //public IHtmlContent CheckBoxList(
        //    this IHtmlHelper html,
        //    string name,
        //    IEnumerable<SelectListItem> selectList,
        //    IEnumerable<string> selectedValues,
        //    byte numberOfColumns = 1,
        //    object labelHtmlAttributes = null,
        //    object checkboxHtmlAttributes = null)
        //{
        //    string fullHtmlFieldName = html.ViewContext.ViewData.TemplateInfo.GetFullHtmlFieldName(name);
        //    string fullHtmlFieldId = html.ViewData.TemplateInfo.GetFullHtmlFieldId(name);

        //    var values = new List<string>();
        //    if (selectedValues != null)
        //    {
        //        values.AddRange(selectedValues);
        //    }

        //    if (selectList.IsNullOrEmpty())
        //    {
        //        return HtmlString.Empty;
        //    }

        //    int index = 0;

        //    var sb = new StringBuilder();

        //    bool groupByCategory = (selectList.First() is ExtendedSelectListItem);

        //    if (groupByCategory)
        //    {
        //        var items = selectList.Cast<ExtendedSelectListItem>().ToList();
        //        var groups = items.GroupBy(x => x.Category);

        //        foreach (var @group in groups)
        //        {
        //            sb.Append($@"<label class=""checkbox-list-group-label"">{group.Key}</label>");

        //            foreach (var item in group)
        //            {
        //                string checkbox = CreateCheckBox(item, values, fullHtmlFieldId, fullHtmlFieldName, index, labelHtmlAttributes, checkboxHtmlAttributes);
        //                sb.Append(checkbox);
        //                index++;
        //            }
        //        }
        //    }
        //    else
        //    {
        //        var rows = (int)Math.Ceiling((selectList.Count() * 1d) / numberOfColumns);
        //        var columnWidth = (int)Math.Ceiling(12d / numberOfColumns);

        //        for (var i = 0; i < numberOfColumns; i++)
        //        {
        //            var items = selectList.Skip(i * rows).Take(rows);
        //            sb.Append($"<div class=\"col-md-{columnWidth}\">");

        //            foreach (var item in items)
        //            {
        //                string checkbox = CreateCheckBox(item, values, fullHtmlFieldId, fullHtmlFieldName, index, labelHtmlAttributes, checkboxHtmlAttributes);
        //                sb.Append(checkbox);
        //                index++;
        //            }

        //            sb.Append("</div>");
        //        }
        //    }

        //    return new HtmlString(sb.ToString());
        //}

        /// <summary>
        /// Renders a checkbox for each item in <paramref name="selectList"/>.
        /// </summary>
        /// <param name="name">The form field name. It is expanded with the current template prefix.</param>
        /// <param name="selectList">The options. A <see langword="null"/> or empty sequence returns an empty HTML string.</param>
        /// <param name="selectedValues">The option values that are checked, compared with <see cref="SelectListItem.Value"/>.</param>
        /// <param name="labelHtmlAttributes">Attributes for each <c>label</c>, or <see langword="null"/>.</param>
        /// <param name="checkboxHtmlAttributes">Attributes for each checkbox, or <see langword="null"/>.</param>
        /// <param name="inputInsideLabel"><see langword="true"/> to place the checkbox inside its <c>label</c>.</param>
        /// <param name="wrapInDiv"><see langword="true"/> to wrap each checkbox in a <c>div</c>.</param>
        /// <param name="wrapperHtmlAttributes">Attributes for that <c>div</c>. <see langword="null"/> uses <c>class="extenso-checkbox"</c>.</param>
        /// <returns>The checkbox markup. Each input uses the field name, and its id is the sanitized field id plus a zero-based index.</returns>
        /// <remarks>
        /// When the first item exposes a category, items are grouped under a <c>label</c> with class <c>checkbox-list-group-label</c>.
        /// </remarks>
        public IHtmlContent CheckBoxList(
            string name,
            IEnumerable<SelectListItem> selectList,
            IEnumerable<string> selectedValues,
            object labelHtmlAttributes = null,
            object checkboxHtmlAttributes = null,
            bool inputInsideLabel = true,
            bool wrapInDiv = true,
            object wrapperHtmlAttributes = null)
        {
            string fullHtmlFieldName = html.ViewContext.ViewData.TemplateInfo.GetFullHtmlFieldName(name);
            string fullHtmlFieldId = TemplateInfo.GetFullHtmlFieldId(name);

            var values = new List<string>();
            if (selectedValues != null)
            {
                values.AddRange(selectedValues);
            }

            if (selectList.IsNullOrEmpty())
            {
                return HtmlString.Empty;
            }

            int index = 0;

            var sb = new StringBuilder();

            bool groupByCategory = selectList.First() is ExtendedSelectListItem;

            if (groupByCategory)
            {
                var items = selectList.Cast<ExtendedSelectListItem>().ToList();
                var groups = items.GroupBy(x => x.Category);

                foreach (var @group in groups)
                {
                    sb.Append($@"<label class=""checkbox-list-group-label"">{group.Key}</label>");

                    foreach (var item in group)
                    {
                        string checkbox = CreateCheckBox(
                            item,
                            values,
                            fullHtmlFieldId,
                            fullHtmlFieldName,
                            index,
                            labelHtmlAttributes,
                            checkboxHtmlAttributes,
                            inputInsideLabel,
                            wrapInDiv,
                            wrapperHtmlAttributes);

                        sb.Append(checkbox);
                        index++;
                    }
                }
            }
            else
            {
                foreach (var item in selectList)
                {
                    string checkbox = CreateCheckBox(
                        item,
                        values,
                        fullHtmlFieldId,
                        fullHtmlFieldName,
                        index,
                        labelHtmlAttributes,
                        checkboxHtmlAttributes,
                        inputInsideLabel,
                        wrapInDiv,
                        wrapperHtmlAttributes);

                    sb.Append(checkbox);
                    index++;
                }
            }

            return new HtmlString(sb.ToString());
        }

        #endregion CheckBoxList

        /// <summary>
        /// Renders an HTML table with one column per public instance property of <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The row type.</typeparam>
        /// <param name="items">The rows to render.</param>
        /// <param name="htmlAttributes">Attributes for the <c>table</c> element, or <see langword="null"/>.</param>
        /// <returns>A <c>table</c> whose header cells are the property names split into words and whose cells are each property's <see cref="object.ToString"/> result.</returns>
        /// <remarks>A <see langword="null"/> property value throws <see cref="NullReferenceException"/>.</remarks>
        public IHtmlContent Table<T>(IEnumerable<T> items, object htmlAttributes = null)
        {
            var builder = new FluentTagBuilder("table")
                .MergeAttributes(htmlAttributes)
                .StartTag("thead")
                    .StartTag("tr");

            var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var property in properties)
            {
                builder = builder
                    .StartTag("th")
                        .SetInnerHtml(property.Name.SplitPascal())
                    .EndTag();
            }

            builder = builder
                .EndTag() // </tr>
                .EndTag() // </thead>
                .StartTag("tbody");

            foreach (var item in items)
            {
                builder = builder.StartTag("tr");
                foreach (var property in properties)
                {
                    string value = property.GetValue(item).ToString();
                    builder = builder.StartTag("td").SetInnerHtml(value).EndTag();
                }
                builder = builder.EndTag(); // </tr>
            }
            builder = builder.EndTag(); // </tbody>

            return new HtmlString(builder.ToString());
        }
    }

    extension<TModel>(IHtmlHelper<TModel> html)
    {
        /// <summary>
        /// Renders a drop-down for <paramref name="expression"/> whose options are the integers from <paramref name="min"/> through <paramref name="max"/>, inclusive.
        /// </summary>
        /// <typeparam name="TValue">The property type.</typeparam>
        /// <param name="expression">The model property that receives the selected integer.</param>
        /// <param name="min">The first integer option.</param>
        /// <param name="max">The last integer option.</param>
        /// <param name="emptyText">The text of an empty option inserted at the start, or <see langword="null"/> to omit it.</param>
        /// <param name="htmlAttributes">Additional attributes, or <see langword="null"/>.</param>
        /// <returns>The drop-down. The current model value is selected.</returns>
        public IHtmlContent NumbersDropDownFor<TValue>(Expression<Func<TModel, TValue>> expression, int min, int max, string emptyText = null, object htmlAttributes = null)
        {
            var func = expression.Compile();
            var selectedValue = func(html.ViewData.Model);

            var numbers = new List<int>();
            for (int i = min; i <= max; i++)
            {
                numbers.Add(i);
            }

            var selectList = numbers.ToSelectList(value => value, text => text.ToString(), selectedValue, emptyText);

            return html.DropDownListFor(expression, selectList, htmlAttributes);
        }

        #region CheckBoxListFor

        //public IHtmlContent CheckBoxListFor<TProperty>(
        //    Expression<Func<TModel, IEnumerable<TProperty>>> expression,
        //    IEnumerable<SelectListItem> selectList,
        //    byte numberOfColumns = 1,
        //    object labelHtmlAttributes = null,
        //    object checkboxHtmlAttributes = null) where TModel : class
        //{
        //    string htmlFieldName = ExpressionHelper.GetExpressionText(expression);
        //    string fullHtmlFieldName = html.ViewContext.ViewData.TemplateInfo.GetFullHtmlFieldName(htmlFieldName);
        //    string fullHtmlFieldId = html.ViewData.TemplateInfo.GetFullHtmlFieldId(htmlFieldName);

        //    var func = expression.Compile();
        //    var selectedValues = func(html.ViewData.Model);

        //    var values = new List<string>();
        //    if (selectedValues != null)
        //    {
        //        values.AddRange(selectedValues.Select(x => Convert.ToString(x)));
        //    }

        //    if (selectList == null)
        //    {
        //        throw new ArgumentNullException(nameof(selectList));
        //    }

        //    int index = 0;

        //    var sb = new StringBuilder();

        //    bool groupByCategory = (selectList.First() is ExtendedSelectListItem);

        //    if (groupByCategory)
        //    {
        //        var items = selectList.Cast<ExtendedSelectListItem>().ToList();
        //        var groups = items.GroupBy(x => x.Category);

        //        foreach (var @group in groups)
        //        {
        //            sb.Append($"<strong>{group.Key}</strong>");

        //            foreach (var item in group)
        //            {
        //                string checkbox = CreateCheckBox(item, values, fullHtmlFieldId, fullHtmlFieldName, index, labelHtmlAttributes, checkboxHtmlAttributes);
        //                sb.Append(checkbox);
        //                index++;
        //            }
        //        }
        //    }
        //    else
        //    {
        //        var rows = (int)Math.Ceiling((selectList.Count() * 1d) / numberOfColumns);
        //        var columnWidth = (int)Math.Ceiling(12d / numberOfColumns);

        //        for (var i = 0; i < numberOfColumns; i++)
        //        {
        //            var items = selectList.Skip(i * rows).Take(rows);
        //            sb.Append($"<div class=\"col-md-{columnWidth}\">");

        //            foreach (var item in items)
        //            {
        //                string checkbox = CreateCheckBox(item, values, fullHtmlFieldId, fullHtmlFieldName, index, labelHtmlAttributes, checkboxHtmlAttributes);
        //                sb.Append(checkbox);
        //                index++;
        //            }

        //            sb.Append("</div>");
        //        }
        //    }

        //    return new HtmlString(sb.ToString());
        //}

        /// <summary>
        /// Renders a checkbox for each item in <paramref name="selectList"/>, bound to <paramref name="expression"/>.
        /// </summary>
        /// <typeparam name="TProperty">The element type of the model collection.</typeparam>
        /// <param name="expression">The model collection whose values are checked. Each value is converted with <see cref="Convert.ToString(object)"/>.</param>
        /// <param name="selectList">The options.</param>
        /// <param name="labelHtmlAttributes">Attributes for each <c>label</c>, or <see langword="null"/>.</param>
        /// <param name="checkboxHtmlAttributes">Attributes for each checkbox, or <see langword="null"/>.</param>
        /// <param name="inputInsideLabel"><see langword="true"/> to place the checkbox inside its <c>label</c>.</param>
        /// <param name="wrapInDiv"><see langword="true"/> to wrap each checkbox in a <c>div</c>.</param>
        /// <param name="wrapperHtmlAttributes">Attributes for that <c>div</c>. <see langword="null"/> uses <c>class="extenso-checkbox"</c>.</param>
        /// <returns>The checkbox markup.</returns>
        /// <remarks>When the first item exposes a category, each group is introduced with a <c>strong</c> element.</remarks>
        /// <exception cref="ArgumentNullException"><paramref name="selectList"/> is <see langword="null"/>.</exception>
        public IHtmlContent CheckBoxListFor<TProperty>(
            Expression<Func<TModel, IEnumerable<TProperty>>> expression,
            IEnumerable<SelectListItem> selectList,
            object labelHtmlAttributes = null,
            object checkboxHtmlAttributes = null,
            bool inputInsideLabel = true,
            bool wrapInDiv = true,
            object wrapperHtmlAttributes = null)
        {
            var expresionProvider = html.ViewContext.HttpContext.RequestServices
                .GetService(typeof(ModelExpressionProvider)) as ModelExpressionProvider;

            string htmlFieldName = expresionProvider.GetExpressionText(expression);
            string fullHtmlFieldName = html.ViewContext.ViewData.TemplateInfo.GetFullHtmlFieldName(htmlFieldName);
            string fullHtmlFieldId = TemplateInfo.GetFullHtmlFieldId(htmlFieldName);

            var func = expression.Compile();
            var selectedValues = func(html.ViewData.Model);

            var values = new List<string>();
            if (selectedValues != null)
            {
                values.AddRange(selectedValues.Select(x => Convert.ToString(x)));
            }

            if (selectList == null)
            {
                throw new ArgumentNullException(nameof(selectList));
            }

            int index = 0;

            var sb = new StringBuilder();

            bool groupByCategory = selectList.First() is ExtendedSelectListItem;

            if (groupByCategory)
            {
                var items = selectList.Cast<ExtendedSelectListItem>().ToList();
                var groups = items.GroupBy(x => x.Category);

                foreach (var @group in groups)
                {
                    sb.Append($"<strong>{group.Key}</strong>");

                    foreach (var item in group)
                    {
                        string checkbox = CreateCheckBox(
                            item,
                            values,
                            fullHtmlFieldId,
                            fullHtmlFieldName,
                            index,
                            labelHtmlAttributes,
                            checkboxHtmlAttributes,
                            inputInsideLabel,
                            wrapInDiv,
                            wrapperHtmlAttributes);

                        sb.Append(checkbox);
                        index++;
                    }
                }
            }
            else
            {
                foreach (var item in selectList)
                {
                    string checkbox = CreateCheckBox(
                        item,
                        values,
                        fullHtmlFieldId,
                        fullHtmlFieldName,
                        index,
                        labelHtmlAttributes,
                        checkboxHtmlAttributes,
                        inputInsideLabel,
                        wrapInDiv,
                        wrapperHtmlAttributes);

                    sb.Append(checkbox);
                    index++;
                }
            }

            return new HtmlString(sb.ToString());
        }

        #endregion CheckBoxListFor

        #region Cultures

        /// <summary>
        /// Renders a drop-down of specific cultures, ordered by display name.
        /// </summary>
        /// <param name="name">The form field name.</param>
        /// <param name="selectedValue">The selected <see cref="CultureInfo.Name"/>, or <see langword="null"/>.</param>
        /// <param name="htmlAttributes">Additional attributes, or <see langword="null"/>.</param>
        /// <param name="emptyText">The text of an empty option inserted at the start, or <see langword="null"/> to omit it.</param>
        /// <returns>The drop-down. Option values are culture names and option text is <see cref="CultureInfo.DisplayName"/>.</returns>
        public IHtmlContent CulturesDropDownList(
            string name, string selectedValue = null, object htmlAttributes = null, string emptyText = null)
        {
            var cultures = CultureInfo.GetCultures(CultureTypes.SpecificCultures);

            var selectList = cultures
                .OrderBy(x => x.DisplayName)
                .ToSelectList(
                    value => value.Name,
                    text => text.DisplayName,
                    selectedValue,
                    emptyText);

            return html.DropDownList(name, selectList, htmlAttributes);
        }

        /// <summary>
        /// Renders a culture drop-down for <paramref name="expression"/>.
        /// </summary>
        /// <param name="expression">The model property that stores a <see cref="CultureInfo.Name"/>.</param>
        /// <param name="htmlAttributes">Additional attributes, or <see langword="null"/>.</param>
        /// <param name="emptyText">The text of an empty option inserted at the start, or <see langword="null"/> to omit it.</param>
        /// <returns>The drop-down. Options are the specific cultures, ordered by display name, and the current model value is selected.</returns>
        public IHtmlContent CulturesDropDownListFor(
            Expression<Func<TModel, string>> expression, object htmlAttributes = null, string emptyText = null)
        {
            var cultures = CultureInfo.GetCultures(CultureTypes.SpecificCultures);

            var func = expression.Compile();
            string selectedValue = func(html.ViewData.Model);

            var selectList = cultures
                .OrderBy(x => x.DisplayName)
                .ToSelectList(
                    value => value.Name,
                    text => text.DisplayName,
                    selectedValue,
                    emptyText);

            return html.DropDownListFor(expression, selectList, htmlAttributes);
        }

        #endregion Cultures

        /// <summary>
        /// Renders a multi-select list of the constants in <typeparamref name="TEnum"/> for <paramref name="expression"/>.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <param name="expression">The model collection of selected constants.</param>
        /// <param name="emptyText">The text of an empty option, or <see langword="null"/> to omit it.</param>
        /// <param name="htmlAttributes">Additional attributes, or <see langword="null"/>.</param>
        /// <returns>A list box. Selected values are the constants' underlying integers.</returns>
        /// <remarks>Constants whose display order is <c>-1</c> are omitted. See <see cref="EnumExtensions"/>.</remarks>
        public IHtmlContent EnumMultiDropDownListFor<TEnum>(
            Expression<Func<TModel, IEnumerable<TEnum>>> expression,
            string emptyText = null,
            object htmlAttributes = null) where TEnum : struct
        {
            var func = expression.Compile();
            var selectedValues = func(html.ViewData.Model);

            var parsedSelectedValues = Enumerable.Empty<long>();

            if (selectedValues != null)
            {
                parsedSelectedValues = selectedValues.Select(x => Convert.ToInt64(x));
            }

            var multiSelectList = EnumExtensions.ToMultiSelectList<TEnum>(parsedSelectedValues, emptyText);

            return html.ListBoxFor(expression, multiSelectList, htmlAttributes);
        }

        #region Time Zones

        /// <summary>
        /// Renders a drop-down of the system time zones, ordered by display name.
        /// </summary>
        /// <param name="name">The form field name.</param>
        /// <param name="selectedValue">The selected <see cref="TimeZoneInfo.Id"/>, or <see langword="null"/>.</param>
        /// <param name="htmlAttributes">Additional attributes, or <see langword="null"/>.</param>
        /// <param name="emptyText">The text of an empty option inserted at the start, or <see langword="null"/> to omit it.</param>
        /// <returns>The drop-down. Option values are time-zone ids and option text is <see cref="TimeZoneInfo.DisplayName"/>.</returns>
        public IHtmlContent TimeZonesDropDownList(
            string name, string selectedValue = null, object htmlAttributes = null, string emptyText = null)
        {
            var timeZones = TimeZoneInfo.GetSystemTimeZones();

            var selectList = timeZones
                .OrderBy(x => x.DisplayName)
                .ToSelectList(
                    value => value.Id,
                    text => text.DisplayName,
                    selectedValue,
                    emptyText);

            return html.DropDownList(name, selectList, htmlAttributes);
        }

        /// <summary>
        /// Renders a time-zone drop-down for <paramref name="expression"/>.
        /// </summary>
        /// <param name="expression">The model property that stores a <see cref="TimeZoneInfo.Id"/>.</param>
        /// <param name="htmlAttributes">Additional attributes, or <see langword="null"/>.</param>
        /// <param name="emptyText">The text of an empty option inserted at the start, or <see langword="null"/> to omit it.</param>
        /// <returns>The drop-down. Options are the system time zones, ordered by display name, and the current model value is selected.</returns>
        public IHtmlContent TimeZonesDropDownListFor(
            Expression<Func<TModel, string>> expression, object htmlAttributes = null, string emptyText = null)
        {
            var timeZones = TimeZoneInfo.GetSystemTimeZones();

            var func = expression.Compile();
            string selectedValue = func(html.ViewData.Model);

            var selectList = timeZones
                .OrderBy(x => x.DisplayName)
                .ToSelectList(
                    value => value.Id,
                    text => text.DisplayName,
                    selectedValue,
                    emptyText);

            return html.DropDownListFor(expression, selectList, htmlAttributes);
        }

        #endregion Time Zones
    }

    private static string CreateCheckBox(
        SelectListItem item,
        IEnumerable<string> values,
        string fullHtmlFieldId,
        string fullHtmlFieldName,
        int index,
        object labelHtmlAttributes,
        object checkboxHtmlAttributes,
        bool inputInsideLabel,
        bool wrapInDiv,
        object wrapperHtmlAttributes)
    {
        var tagBuilder = wrapInDiv
            ? new FluentTagBuilder("div")
                .MergeAttributes(wrapperHtmlAttributes ?? new { @class = "extenso-checkbox" })
                .StartTag("label")
            : new FluentTagBuilder("label");
        tagBuilder = tagBuilder
            .MergeAttribute("for", fullHtmlFieldName)
            .MergeAttributes(labelHtmlAttributes);

        if (!inputInsideLabel)
        {
            tagBuilder = tagBuilder.EndTag(); // end label
        }

        #region CheckBox Input

        tagBuilder = tagBuilder
            .StartTag("input", TagRenderMode.SelfClosing)
                .MergeAttribute("type", "checkbox")
                .MergeAttribute("name", fullHtmlFieldName)
                .MergeAttribute("id", $"{fullHtmlFieldId}_{index}")
                .MergeAttribute("value", item.Value);

        bool isChecked = values.Contains(item.Value);
        if (isChecked)
        {
            tagBuilder = tagBuilder.MergeAttribute("checked", "checked");
        }

        if (checkboxHtmlAttributes != null)
        {
            tagBuilder = tagBuilder.MergeAttributes(checkboxHtmlAttributes);
        }

        tagBuilder = tagBuilder.EndTag(); //end checkbox

        #endregion CheckBox Input

        // CheckBox Texts
        tagBuilder = tagBuilder
            .StartTag("span")
                .SetInnerHtml(item.Text)
            .EndTag(); // end span

        if (inputInsideLabel)
        {
            tagBuilder = tagBuilder.EndTag(); // end label
        }

        return tagBuilder.ToString(); // final div or label ended automatically
    }
}