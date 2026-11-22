using Extenso.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Extenso.AspNetCore.Mvc.ExtensoUI;

/// <summary>
/// Writes Bootstrap 5 card markup for panels.
/// </summary>
public class Bootstrap5PanelProvider : IPanelProvider
{
    private Panel panel;

    #region IPanelProvider Members

    /// <summary>
    /// Writes the opening <c>div</c> for a Bootstrap 5 panel and adds the <c>card</c> class.
    /// </summary>
    /// <param name="panel">The panel whose attributes are written on the <c>div</c>. Its <see cref="Panel.State"/> is stored for the heading.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    public void BeginPanel(Panel panel, TextWriter writer)
    {
        this.panel = panel;

        switch (panel.State)
        {
            case State.Default: panel.EnsureClass("card"); break;
            default: panel.EnsureClass("card"); break;
        }

        var builder = new FluentTagBuilder("div", TagRenderMode.StartTag)
            .MergeAttributes(panel.HtmlAttributes);

        string tag = builder.ToString();

        writer.Write(tag);
    }

    /// <summary>
    /// Writes the opening markup for a Bootstrap 5 card section.
    /// A heading writes an opening <c>div</c> with classes <c>card-header</c> and <c>text-white</c>, plus <c>bg-light</c>, <c>bg-danger</c>, <c>bg-info</c>, <c>bg-dark</c>, <c>bg-success</c>, <c>bg-warning</c>, or <c>bg-primary</c> from the panel state, and then writes <paramref name="title"/>.
    /// A body writes an opening <c>div</c> with class <c>card-body</c>.
    /// A footer writes an opening <c>div</c> with class <c>card-footer</c>.
    /// </summary>
    /// <param name="sectionType">The section to open.</param>
    /// <param name="writer">The writer that receives the markup.</param>
    /// <param name="title">The heading text. Body and footer sections do not write it.</param>
    /// <remarks>
    /// Call <see cref="BeginPanel"/> first. The heading color is taken from the panel stored by that method.
    /// <see cref="State.Default"/> uses <c>bg-light</c>, <see cref="State.Danger"/> uses <c>bg-danger</c>, <see cref="State.Info"/> uses <c>bg-info</c>, <see cref="State.Inverse"/> uses <c>bg-dark</c>, <see cref="State.Success"/> uses <c>bg-success</c>, <see cref="State.Warning"/> uses <c>bg-warning</c>, and <see cref="State.Primary"/> uses <c>bg-primary</c>.
    /// </remarks>
    public void BeginPanelSection(PanelSectionType sectionType, TextWriter writer, string title = null)
    {
        string headerClass = panel.State switch
        {
            State.Default => "bg-light",
            State.Danger => "bg-danger",
            State.Info => "bg-info",
            State.Inverse => "bg-dark",
            State.Success => "bg-success",
            State.Warning => "bg-warning",
            _ => "bg-primary",
        };

        switch (sectionType)
        {
            case PanelSectionType.Heading:
                writer.Write($@"<div class=""card-header {headerClass} text-white"">{title}");
                break;

            case PanelSectionType.Body:
                writer.Write(@"<div class=""card-body"">");
                break;

            case PanelSectionType.Footer:
                writer.Write(@"<div class=""card-footer"">");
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
