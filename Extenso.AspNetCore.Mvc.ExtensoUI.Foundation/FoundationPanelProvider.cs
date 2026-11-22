using Extenso.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Extenso.AspNetCore.Mvc.ExtensoUI.Foundation;

/// <summary>
/// Writes Foundation 6 callout markup for panels.
/// </summary>
public class FoundationPanelProvider : IPanelProvider
{
    #region IPanelProvider Members

    /// <summary>
    /// Writes the opening <c>div</c> for a Foundation 6 callout.
    /// Adds <c>callout alert</c> for <see cref="State.Danger"/>, <c>callout secondary</c> for <see cref="State.Info"/> and <see cref="State.Inverse"/>, <c>callout primary</c> for <see cref="State.Primary"/>, <c>callout success</c> for <see cref="State.Success"/>, <c>callout warning</c> for <see cref="State.Warning"/>, and <c>callout</c> for <see cref="State.Default"/> and any other value.
    /// </summary>
    /// <param name="panel">The panel whose <see cref="Panel.State"/> selects the callout classes and whose attributes are written on the <c>div</c>.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    public void BeginPanel(Panel panel, TextWriter writer)
    {
        switch (panel.State)
        {
            case State.Danger: panel.EnsureClass("callout alert"); break;
            case State.Info: panel.EnsureClass("callout secondary"); break;
            case State.Inverse: panel.EnsureClass("callout secondary"); break;
            case State.Primary: panel.EnsureClass("callout primary"); break;
            case State.Success: panel.EnsureClass("callout success"); break;
            case State.Warning: panel.EnsureClass("callout warning"); break;
            case State.Default:
            default: panel.EnsureClass("callout"); break;
        }

        var builder = new FluentTagBuilder("div", TagRenderMode.StartTag)
            .MergeAttributes(panel.HtmlAttributes);

        string tag = builder.ToString();

        writer.Write(tag);
    }

    /// <summary>
    /// Writes the opening markup for a callout section.
    /// A heading writes a <c>div</c> with class <c>panel-heading</c> and an <c>h5</c> with class <c>panel-title</c> whose text is <paramref name="title"/>, and leaves the <c>div</c> open.
    /// A body writes an opening <c>div</c> with class <c>panel-body</c>.
    /// A footer writes an opening <c>div</c> with class <c>panel-footer</c>.
    /// </summary>
    /// <param name="sectionType">The section to open.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    /// <param name="title">The heading text. Body and footer sections do not write it.</param>
    public void BeginPanelSection(PanelSectionType sectionType, TextWriter writer, string title = null)
    {
        switch (sectionType)
        {
            case PanelSectionType.Heading:
                {
                    writer.Write($@"<div class=""panel-heading""><h5 class=""panel-title"">{title}</h5>");
                }
                break;

            case PanelSectionType.Body:
                writer.Write(@"<div class=""panel-body"">");
                break;

            case PanelSectionType.Footer:
                writer.Write(@"<div class=""panel-footer"">");
                break;
        }
    }

    /// <summary>
    /// Writes the closing <c>div</c> tag for the panel opened by <see cref="BeginPanel"/>.
    /// </summary>
    /// <param name="panel">The panel being closed. The value is not read.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    public void EndPanel(Panel panel, TextWriter writer) => writer.Write("</div>");

    /// <summary>
    /// Writes the closing <c>div</c> tag for the section opened by <see cref="BeginPanelSection"/>.
    /// </summary>
    /// <param name="sectionType">The section being closed. The value is not read.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    public void EndPanelSection(PanelSectionType sectionType, TextWriter writer) => writer.Write("</div>");

    #endregion IPanelProvider Members
}
