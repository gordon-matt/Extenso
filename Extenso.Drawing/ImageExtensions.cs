using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.Versioning;

namespace Extenso.Drawing;

/// <summary>
/// Provides extension methods for resizing an <see cref="Image"/>.
/// </summary>
public static class ImageExtensions
{
    extension(Image image)
    {
        /// <summary>
        /// Resizes the image so that its longest side equals <paramref name="targetSize"/> and saves it to a file.
        /// </summary>
        /// <param name="targetSize">The length, in pixels, of the longest side of the resized image.</param>
        /// <param name="fileName">The path of the file to write.</param>
        /// <param name="qualityPercent">The encoder quality passed to <see cref="Encoder.Quality"/>. The default is 80.</param>
        /// <param name="mimeType">The MIME type used to select an image encoder. The default is image/jpeg.</param>
        /// <remarks>The aspect ratio is preserved and each side is at least 1 pixel. The MIME type match is case-insensitive, and saving fails when no installed encoder uses that type.</remarks>
        [SupportedOSPlatform("windows")]
        public void ResizeToFile(int targetSize, string fileName, byte qualityPercent = 80, string mimeType = "image/jpeg")
        {
            var newSize = CalculateDimensions(image.Size, targetSize);

            using var stream = new MemoryStream();
            using var newBitmap = new Bitmap(newSize.Width, newSize.Height);
            using var g = Graphics.FromImage(newBitmap);
            g.SmoothingMode = SmoothingMode.HighQuality;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.CompositingQuality = CompositingQuality.HighQuality;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.DrawImage(image, 0, 0, newSize.Width, newSize.Height);

            var parameters = new EncoderParameters();
            parameters.Param[0] = new EncoderParameter(Encoder.Quality, (long)qualityPercent);

            var encoder = GetImageCodecInfoFromMimeType(mimeType);
            newBitmap.Save(fileName, encoder, parameters);
        }

        /// <summary>
        /// Resizes the image so that its longest side equals <paramref name="targetSize"/> and saves it to a memory stream.
        /// </summary>
        /// <param name="targetSize">The length, in pixels, of the longest side of the resized image.</param>
        /// <param name="qualityPercent">The encoder quality passed to <see cref="Encoder.Quality"/>. The default is 80.</param>
        /// <param name="mimeType">The MIME type used to select an image encoder. The default is image/jpeg.</param>
        /// <returns>The memory stream the resized image was saved to. The stream is disposed before the method returns.</returns>
        /// <remarks>The aspect ratio is preserved and each side is at least 1 pixel. The MIME type match is case-insensitive, and saving fails when no installed encoder uses that type.</remarks>
        [SupportedOSPlatform("windows")]
        public MemoryStream ResizeToStream(int targetSize, byte qualityPercent = 80, string mimeType = "image/jpeg")
        {
            var newSize = CalculateDimensions(image.Size, targetSize);

            using var stream = new MemoryStream();
            using var newBitmap = new Bitmap(newSize.Width, newSize.Height);
            using (var g = Graphics.FromImage(newBitmap))
            {
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.DrawImage(image, 0, 0, newSize.Width, newSize.Height);

                var parameters = new EncoderParameters();
                parameters.Param[0] = new EncoderParameter(Encoder.Quality, (long)qualityPercent);

                var encoder = GetImageCodecInfoFromMimeType(mimeType);
                newBitmap.Save(stream, encoder, parameters);
            }
            return stream;
        }
    }

    /// <summary>
    /// Calculates resized dimensions that keep the original aspect ratio.
    /// </summary>
    /// <param name="originalSize">The original image size.</param>
    /// <param name="targetSize">The length, in pixels, of the longest side.</param>
    /// <returns>
    /// The new size. The longest side equals <paramref name="targetSize"/>, the other side is scaled and truncated to an integer,
    /// and each side is at least 1. A square image is treated like a landscape image, so its width is the longest side.
    /// </returns>
    private static Size CalculateDimensions(Size originalSize, int targetSize)
    {
        var newSize = new Size();
        if (originalSize.Height > originalSize.Width) // portrait
        {
            newSize.Width = (int)(originalSize.Width * (float)(targetSize / (float)originalSize.Height));
            newSize.Height = targetSize;
        }
        else // landscape or square
        {
            newSize.Height = (int)(originalSize.Height * (float)(targetSize / (float)originalSize.Width));
            newSize.Width = targetSize;
        }

        if (newSize.Width < 1)
        {
            newSize.Width = 1;
        }
        if (newSize.Height < 1)
        {
            newSize.Height = 1;
        }

        return newSize;
    }

    /// <summary>
    /// Returns the first <see cref="ImageCodecInfo"/> whose MIME type matches <paramref name="mimeType"/>.
    /// </summary>
    /// <param name="mimeType">The MIME type to match. The comparison is case-insensitive.</param>
    /// <returns>The matching encoder, or <see langword="null"/> when no installed encoder uses that MIME type.</returns>
    [SupportedOSPlatform("windows")]
    private static ImageCodecInfo GetImageCodecInfoFromMimeType(string mimeType) => ImageCodecInfo.GetImageEncoders()
        .FirstOrDefault(ici => ici.MimeType.Equals(mimeType, StringComparison.OrdinalIgnoreCase));
}