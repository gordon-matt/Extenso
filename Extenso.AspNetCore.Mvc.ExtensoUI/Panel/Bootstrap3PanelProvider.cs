using Extenso.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Extenso.AspNetCore.Mvc.ExtensoUI;

/// <summary>
/// Writes Bootstrap 3 panel markup.
/// </summary>
public class Bootstrap3PanelProvider : IPanelProvider
{
    #region IPanelProvider Members

    /// <summary>
    /// Writes the opening <c>div</c> for a Bootstrap 3 panel.
    /// Adds classes <c>panel</c> and one state class: <c>panel-default</c>, <c>panel-danger</c>, <c>panel-info</c>, <c>panel-inverse</c>, <c>panel-primary</c>, <c>panel-success</c>, or <c>panel-warning</c>.
    /// </summary>
    /// <param name="panel">The panel whose <see cref="Panel.State"/> selects the state class and whose attributes are written on the <c>div</c>.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    public void BeginPanel(Panel panel, TextWriter writer)
    {
        switch (panel.State)
        {
            case State.Default: panel.EnsureClass("panel panel-default"); break;
            case State.Danger: panel.EnsureClass("panel panel-danger"); break;
            case State.Info: panel.EnsureClass("panel panel-info"); break;
            case State.Inverse: panel.EnsureClass("panel panel-inverse"); break;
            case State.Primary: panel.EnsureClass("panel panel-primary"); break;
            case State.Success: panel.EnsureClass("panel panel-success"); break;
            case State.Warning: panel.EnsureClass("panel panel-warning"); break;
        }

        var builder = new FluentTagBuilder("div", TagRenderMode.StartTag)
            .MergeAttributes(panel.HtmlAttributes);

        string tag = builder.ToString();

        writer.Write(tag);
    }

    /// <summary>
    /// Writes the opening markup for a Bootstrap 3 panel section.
    /// A heading writes a <c>div</c> with class <c>panel-heading</c> and an <c>h3</c> with class <c>panel-title</c> whose text is <paramref name="title"/>, and leaves the <c>div</c> open.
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
                    writer.Write($@"<div class=""panel-heading""><h3 class=""panel-title"">{title}</h3>");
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
