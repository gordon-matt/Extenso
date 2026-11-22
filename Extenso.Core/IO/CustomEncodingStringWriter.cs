using System.Text;

namespace Extenso.IO;

/// <summary>
/// Inherits from <see cref="StringWriter"/>, but allows the encoding to be specified.
/// </summary>
public class CustomEncodingStringWriter : StringWriter
{
    private readonly Encoding encoding;

    /// <summary>
    /// Gets the <see cref="Encoding"/> in which the output is written.
    /// </summary>
    public override Encoding Encoding => encoding ?? base.Encoding;

    /// <summary>
    /// Initializes a new instance of the <see cref="CustomEncodingStringWriter"/> class with the specified <see cref="Encoding"/>.
    /// </summary>
    /// <param name="encoding">The <see cref="Encoding"/> in which the output should be written.</param>
    public CustomEncodingStringWriter(Encoding encoding)
        : base()
    {
        this.encoding = encoding;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="CustomEncodingStringWriter"/> class with the specified <see cref="Encoding"/> and format provider.
    /// </summary>
    /// <param name="encoding">The <see cref="Encoding"/> in which the output should be written.</param>
    /// <param name="formatProvider">An <see cref="IFormatProvider"/> object that controls formatting.</param>
    public CustomEncodingStringWriter(Encoding encoding, IFormatProvider formatProvider)
        : base(formatProvider)
    {
        this.encoding = encoding;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="CustomEncodingStringWriter"/> class with the specified <see cref="Encoding"/> that writes to the specified <see cref="StringBuilder"/>.
    /// </summary>
    /// <param name="encoding">The <see cref="Encoding"/> in which the output should be written.</param>
    /// <param name="sb">The <see cref="StringBuilder"/> object to write to.</param>
    public CustomEncodingStringWriter(Encoding encoding, StringBuilder sb)
        : base(sb)
    {
        this.encoding = encoding;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="CustomEncodingStringWriter"/> class that writes to the specified <see cref="StringBuilder"/> and has the specified <see cref="Encoding"/> and format provider.
    /// </summary>
    /// <param name="encoding">The <see cref="Encoding"/> in which the output should be written.</param>
    /// <param name="sb">The <see cref="StringBuilder"/> object to write to.</param>
    /// <param name="formatProvider">An <see cref="IFormatProvider"/> object that controls formatting.</param>
    public CustomEncodingStringWriter(Encoding encoding, StringBuilder sb, IFormatProvider formatProvider)
        : base(sb, formatProvider)
    {
        this.encoding = encoding;
    }
}