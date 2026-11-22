namespace Extenso.Windows.Forms;

/// <summary>
/// Provides extension methods for <see cref="Form"/>.
/// </summary>
public static class FormExtensions
{
    extension(Form form)
    {
        /// <summary>
        /// Moves the form so that it is centered over another form.
        /// </summary>
        /// <param name="parentForm">The form to center over. When this is <see langword="null"/>, the location is left unchanged.</param>
        /// <remarks>
        /// The method sets <see cref="Form.Location"/>. A parent whose location or size is <see cref="Point.Empty"/> or <see cref="Size.Empty"/> is ignored by the overload that performs the placement.
        /// </remarks>
        public void CenterToParent(Form parentForm)
        {
            if (parentForm is not null)
            {
                CenterToParent(form, parentForm.Location, parentForm.Size);
            }
        }

        /// <summary>
        /// Moves the form so that it is centered over a rectangle.
        /// </summary>
        /// <param name="parentLocation">The upper-left corner of the rectangle to center over.</param>
        /// <param name="parentSize">The size of the rectangle to center over.</param>
        public void CenterToParent(Point parentLocation, Size parentSize) =>
            CenterToParent(form, parentLocation, new Point(parentSize));

        /// <summary>
        /// Moves the form so that it is centered over a rectangle.
        /// </summary>
        /// <param name="parentLocation">The upper-left corner of the rectangle to center over.</param>
        /// <param name="parentSize">The width (<see cref="Point.X"/>) and height (<see cref="Point.Y"/>) of the rectangle to center over.</param>
        /// <remarks>
        /// The location is left unchanged when <paramref name="parentLocation"/> or <paramref name="parentSize"/> equals the default <see cref="Point"/>.
        /// Coordinates are calculated with integer division.
        /// </remarks>
        public void CenterToParent(Point parentLocation, Point parentSize)
        {
            if (parentLocation != default && parentSize != default)
            {
                int centerX = parentLocation.X + (parentSize.X / 2);
                int centerY = parentLocation.Y + (parentSize.Y / 2);

                int x = centerX - (form.Size.Width / 2);
                int y = centerY - (form.Size.Height / 2);

                form.Location = new Point(x, y);
            }
        }
    }
}
