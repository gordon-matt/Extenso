using System.Text;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace Extenso.AspNetCore.Mvc.Rendering;

/// <summary>
/// Builds an HTML element with a chainable API and can nest child elements that write themselves back to their parent.
/// </summary>
public class FluentTagBuilder
{
    private readonly TagBuilder tagBuilder;
    private readonly FluentTagBuilder parent;
    private readonly StringBuilder stringBuilder;

    /// <summary>
    /// Initializes a new instance of the <see cref="FluentTagBuilder"/> class for one HTML element.
    /// </summary>
    /// <param name="tagName">The element name, such as <c>div</c> or <c>input</c>.</param>
    /// <param name="renderMode">How the tag is rendered. The default is a normal start and end tag.</param>
    /// <param name="parent">The builder that <see cref="EndTag"/> writes this element into, or <see langword="null"/> for a root element.</param>
    public FluentTagBuilder(string tagName, TagRenderMode renderMode = TagRenderMode.Normal, FluentTagBuilder parent = null)
    {
        tagBuilder = new TagBuilder(tagName)
        {
            TagRenderMode = renderMode
        };
        this.parent = parent;
        stringBuilder = new StringBuilder();
    }

    /// <summary>
    /// Starts a nested element whose parent is this builder.
    /// </summary>
    /// <param name="tagName">The nested element name.</param>
    /// <param name="renderMode">How the nested tag is rendered. The default is a normal start and end tag.</param>
    /// <returns>The nested builder. Call <see cref="EndTag"/> on it to append the element to this builder.</returns>
    public FluentTagBuilder StartTag(string tagName, TagRenderMode renderMode = TagRenderMode.Normal) => new(tagName, renderMode, this);

    /// <summary>
    /// Renders this element and appends it to the parent builder.
    /// </summary>
    /// <returns>The parent builder supplied when this element was started.</returns>
    /// <remarks>Pending content is written into this element's inner HTML before it is appended. A root builder has no parent.</remarks>
    public FluentTagBuilder EndTag()
    {
        tagBuilder.InnerHtml.AppendHtml(stringBuilder.ToString());
        stringBuilder.Clear();
        parent.AppendContent(this.ToString());
        return parent;
    }

    /// <summary>
    /// Appends <paramref name="content"/> to the text that will become this element's inner HTML.
    /// </summary>
    /// <param name="content">The text to append. It is not HTML-encoded by this method.</param>
    /// <returns>This builder, so calls can be chained.</returns>
    public FluentTagBuilder AppendContent(string content)
    {
        stringBuilder.Append(content);
        //tagBuilder.InnerHtml += content;
        return this;
    }

    /// <summary>
    /// Appends a formatted string to the text that will become this element's inner HTML.
    /// </summary>
    /// <param name="format">The composite format string.</param>
    /// <param name="args">The values to format.</param>
    /// <returns>This builder, so calls can be chained.</returns>
    public FluentTagBuilder AppendContentFormat(string format, params object[] args)
    {
        stringBuilder.AppendFormat(format, args);
        //tagBuilder.InnerHtml += string.Format(format, args);
        return this;
    }

    /// <summary>
    /// Appends a formatted string to the text that will become this element's inner HTML.
    /// </summary>
    /// <param name="format">The composite format string.</param>
    /// <param name="args">The values to format.</param>
    /// <returns>This builder, so calls can be chained.</returns>
    public FluentTagBuilder AppendContentFormat(string format, ReadOnlySpan<object> args)
    {
        stringBuilder.AppendFormat(format, args);
        //tagBuilder.InnerHtml += string.Format(format, args);
        return this;
    }

    /// <summary>
    /// Adds <paramref name="value"/> to the element's <c>class</c> attribute.
    /// </summary>
    /// <param name="value">The CSS class name to add.</param>
    /// <returns>This builder, so calls can be chained.</returns>
    public FluentTagBuilder AddCssClass(string value)
    {
        tagBuilder.AddCssClass(value);
        return this;
    }

    /// <summary>
    /// Returns an HTML id with invalid characters replaced.
    /// </summary>
    /// <param name="originalId">The id to sanitize.</param>
    /// <param name="invalidCharReplacement">The replacement for invalid characters. The default is an underscore.</param>
    /// <returns>The id produced by <see cref="TagBuilder.CreateSanitizedId(string, string)"/>.</returns>
    public static string CreateSanitizedId(string originalId, string invalidCharReplacement = "_") => TagBuilder.CreateSanitizedId(originalId, invalidCharReplacement);

    /// <summary>
    /// Sets this element's <c>id</c> from <paramref name="name"/>, replacing invalid characters.
    /// </summary>
    /// <param name="name">The field name used to generate the id.</param>
    /// <param name="invalidCharReplacement">The replacement for invalid characters. The default is an underscore.</param>
    /// <returns>This builder, so calls can be chained.</returns>
    public FluentTagBuilder GenerateId(string name, string invalidCharReplacement = "_")
    {
        tagBuilder.GenerateId(name, invalidCharReplacement);
        return this;
    }

    /// <summary>
    /// Merges HTML attributes from an anonymous object. Existing attributes are kept.
    /// </summary>
    /// <param name="attributes">An anonymous object whose property names are attribute names, or <see langword="null"/>.</param>
    /// <returns>This builder, so calls can be chained.</returns>
    public FluentTagBuilder MergeAttributes(object attributes)
    {
        var htmlAttributes = HtmlHelper.AnonymousObjectToHtmlAttributes(attributes);
        tagBuilder.MergeAttributes(htmlAttributes);
        return this;
    }

    /// <summary>
    /// Merges HTML attributes from an anonymous object.
    /// </summary>
    /// <param name="attributes">An anonymous object whose property names are attribute names, or <see langword="null"/>.</param>
    /// <param name="replaceExisting"><see langword="true"/> to overwrite an attribute that is already present.</param>
    /// <returns>This builder, so calls can be chained.</returns>
    public FluentTagBuilder MergeAttributes(object attributes, bool replaceExisting)
    {
        var htmlAttributes = HtmlHelper.AnonymousObjectToHtmlAttributes(attributes);
        tagBuilder.MergeAttributes(htmlAttributes, replaceExisting);
        return this;
    }

    /// <summary>
    /// Adds an attribute when it is not already present.
    /// </summary>
    /// <param name="key">The attribute name.</param>
    /// <param name="value">The attribute value.</param>
    /// <returns>This builder, so calls can be chained.</returns>
    public FluentTagBuilder MergeAttribute(string key, string value)
    {
        tagBuilder.MergeAttribute(key, value);
        return this;
    }

    /// <summary>
    /// Adds an attribute when it is not already present. The value is converted with <see cref="object.ToString"/>.
    /// </summary>
    /// <param name="key">The attribute name.</param>
    /// <param name="value">The attribute value.</param>
    /// <returns>This builder, so calls can be chained.</returns>
    public FluentTagBuilder MergeAttribute(string key, object value)
    {
        tagBuilder.MergeAttribute(key, value.ToString());
        return this;
    }

    /// <summary>
    /// Adds or replaces an attribute.
    /// </summary>
    /// <param name="key">The attribute name.</param>
    /// <param name="value">The attribute value.</param>
    /// <param name="replaceExisting"><see langword="true"/> to overwrite the attribute when it is already present.</param>
    /// <returns>This builder, so calls can be chained.</returns>
    public FluentTagBuilder MergeAttribute(string key, string value, bool replaceExisting)
    {
        tagBuilder.MergeAttribute(key, value, replaceExisting);
        return this;
    }

    /// <summary>
    /// Merges attributes from a dictionary. Existing attributes are kept.
    /// </summary>
    /// <typeparam name="TKey">The type of the attribute name.</typeparam>
    /// <typeparam name="TValue">The type of the attribute value.</typeparam>
    /// <param name="attributes">The attributes to merge.</param>
    /// <returns>This builder, so calls can be chained.</returns>
    public FluentTagBuilder MergeAttributes<TKey, TValue>(IDictionary<TKey, TValue> attributes)
    {
        tagBuilder.MergeAttributes(attributes);
        return this;
    }

    /// <summary>
    /// Merges attributes from a dictionary.
    /// </summary>
    /// <typeparam name="TKey">The type of the attribute name.</typeparam>
    /// <typeparam name="TValue">The type of the attribute value.</typeparam>
    /// <param name="attributes">The attributes to merge.</param>
    /// <param name="replaceExisting"><see langword="true"/> to overwrite an attribute that is already present.</param>
    /// <returns>This builder, so calls can be chained.</returns>
    public FluentTagBuilder MergeAttributes<TKey, TValue>(IDictionary<TKey, TValue> attributes, bool replaceExisting)
    {
        tagBuilder.MergeAttributes(attributes, replaceExisting);
        return this;
    }

    /// <summary>
    /// Appends <paramref name="innerHtml"/> to the element's inner HTML.
    /// </summary>
    /// <param name="innerHtml">The HTML to append. It is not encoded, and existing inner HTML is not cleared.</param>
    /// <returns>This builder, so calls can be chained.</returns>
    public FluentTagBuilder SetInnerHtml(string innerHtml)
    {
        tagBuilder.InnerHtml.AppendHtml(innerHtml);
        return this;
    }

    /// <summary>
    /// Writes any pending content into the element and renders it.
    /// </summary>
    /// <returns>The element's HTML, encoded with <see cref="System.Text.Encodings.Web.HtmlEncoder.Default"/>.</returns>
    public override string ToString()
    {
        string content = stringBuilder.ToString();
        if (!string.IsNullOrEmpty(content))
        {
            tagBuilder.InnerHtml.AppendHtml(content);
        }
        return tagBuilder.Build();
    }
}