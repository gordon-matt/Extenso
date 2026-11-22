using System.Drawing.Imaging;
using Extenso.Windows.Forms.Win32;

namespace Extenso.Windows.Forms;

/// <summary>
/// Provides extension methods that capture a <see cref="WebBrowser"/> document as a bitmap.
/// </summary>
public static class WebBrowserExtensions
{
    extension(WebBrowser webBrowser)
    {
        /// <summary>
        /// Captures the loaded document as a bitmap.
        /// </summary>
        /// <returns>A new bitmap of the document. The caller owns the bitmap and should dispose it.</returns>
        public Bitmap GetScreenshot() => webBrowser.GetScreenshot(null);

        /// <summary>
        /// Captures the loaded document as a bitmap.
        /// </summary>
        /// <param name="size">This value is not applied. The image uses the document body, expanded so that neither side is smaller than the primary screen.</param>
        /// <returns>A new bitmap of the document. The caller owns the bitmap and should dispose it.</returns>
        /// <remarks>
        /// Call this method on the thread that created the browser. The browser must already have a loaded document.
        /// The capture temporarily removes the browser from its parent, turns scroll bars off, and restores the parent, dock, and scroll bars afterward.
        /// </remarks>
        public Bitmap GetScreenshot(Size? size) => webBrowser.GenerateScreenshot(size);

        /// <summary>
        /// Saves a capture of the loaded document to a file, choosing the image format from the file extension.
        /// </summary>
        /// <param name="fileName">The path of the file to create. The directory is created when it does not exist.</param>
        public void SaveScreenshot(string fileName)
        {
            new DirectoryInfo(Path.GetDirectoryName(fileName)).EnsureExists();
            using var screenshot = webBrowser.GetScreenshot(null);
            screenshot.Save(fileName);
        }

        /// <summary>
        /// Saves a capture of the loaded document to a file in the specified image format.
        /// </summary>
        /// <param name="fileName">The path of the file to create. The directory is created when it does not exist.</param>
        /// <param name="imageFormat">The format used to encode the bitmap.</param>
        public void SaveScreenshot(string fileName, ImageFormat imageFormat)
        {
            new DirectoryInfo(Path.GetDirectoryName(fileName)).EnsureExists();
            using var screenshot = webBrowser.GetScreenshot(null);
            screenshot.Save(fileName, imageFormat);
        }

        /// <summary>
        /// Saves a capture of the loaded document to a file, choosing the image format from the file extension.
        /// </summary>
        /// <param name="fileName">The path of the file to create. The directory is created when it does not exist.</param>
        /// <param name="size">This value is not applied. The image uses the document body, expanded so that neither side is smaller than the primary screen.</param>
        public void SaveScreenshot(string fileName, Size? size)
        {
            new DirectoryInfo(Path.GetDirectoryName(fileName)).EnsureExists();
            using var screenshot = webBrowser.GetScreenshot(size);
            screenshot.Save(fileName);
        }

        /// <summary>
        /// Saves a capture of the loaded document to a file in the specified image format.
        /// </summary>
        /// <param name="fileName">The path of the file to create. The directory is created when it does not exist.</param>
        /// <param name="size">This value is not applied. The image uses the document body, expanded so that neither side is smaller than the primary screen.</param>
        /// <param name="imageFormat">The format used to encode the bitmap.</param>
        public void SaveScreenshot(string fileName, Size? size, ImageFormat imageFormat)
        {
            new DirectoryInfo(Path.GetDirectoryName(fileName)).EnsureExists();
            using var screenshot = webBrowser.GetScreenshot(size);
            screenshot.Save(fileName, imageFormat);
        }

        //Working for most websites now, but not all
        //Many thanks to mariscn: http://www.codeproject.com/KB/graphics/html2image.aspx
        private Bitmap GenerateScreenshot(Size? size)
        {
            Application.DoEvents();

            var parent = webBrowser.Parent;
            var dockStyle = webBrowser.Dock;
            bool scrollbarsEnabled = webBrowser.ScrollBarsEnabled;

            parent?.Controls.Remove(webBrowser);

            var screen = Screen.PrimaryScreen.Bounds;
            Size? imageSize = null;

            var body = webBrowser.Document.Body.ScrollRectangle;

            //check if the document width/height is greater than screen width/height
            var docRectangle = new Rectangle
            {
                Location = new Point(0, 0),
                Size = new Size(
                    body.Width > screen.Width ? body.Width : screen.Width,
                    body.Height > screen.Height ? body.Height : screen.Height)
            };
            //set the width and height of the WebBrowser object
            webBrowser.ScrollBarsEnabled = false;
            webBrowser.Size = new Size(docRectangle.Width, docRectangle.Height);

            //Cannot update scrollrectangle. Wehn web browser size changed, only width of body changed; not height
            //webBrowser.Document.Body.ScrollRectangle.Width = webBrowser.Width;
            //webBrowser.Document.Body.ScrollRectangle.Height = webBrowser.Height;

            //if the imgsize is null, the size of the image will
            //be the same as the size of webbrowser object
            //otherwise  set the image size to imgsize
            var imgRectangle = imageSize == null
                ? docRectangle
                : new Rectangle()
                {
                    Location = new Point(0, 0),
                    Size = imageSize.Value
                };
            //create a bitmap object
            var bitmap = new Bitmap(imgRectangle.Width, imgRectangle.Height);
            //get the viewobject of the WebBrowser
            var viewObject = webBrowser.Document.DomDocument as IViewObject;

            using (var g = Graphics.FromImage(bitmap))
            {
                //get the handle to the device context and draw
                nint hdc = g.GetHdc();
                viewObject.Draw(1, -1, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, hdc, ref imgRectangle, ref docRectangle, IntPtr.Zero, 0);
                g.ReleaseHdc(hdc);
            }

            if (parent != null)
            {
                parent.Controls.Add(webBrowser);
                webBrowser.Dock = dockStyle;
            }
            webBrowser.ScrollBarsEnabled = scrollbarsEnabled;

            return bitmap;
        }
    }
}
