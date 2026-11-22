using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace Extenso.Windows.Forms.Win32;

/// <summary>
/// Provides the OLE <c>IViewObject</c> contract for drawing an object and receiving notifications when its view changes.
/// </summary>
[ComVisible(true), ComImport()]
[GuidAttribute("0000010d-0000-0000-C000-000000000046")]
[InterfaceTypeAttribute(ComInterfaceType.InterfaceIsIUnknown)]
public interface IViewObject
{
    /// <summary>
    /// Draws the specified aspect of the object into a device context.
    /// </summary>
    /// <param name="dwDrawAspect">The aspect to draw.</param>
    /// <param name="lindex">The index of the part to draw.</param>
    /// <param name="pvAspect">Additional information about the aspect.</param>
    /// <param name="ptd">A pointer to the target device description.</param>
    /// <param name="hdcTargetDev">The information context for the target device.</param>
    /// <param name="hdcDraw">The device context to draw into.</param>
    /// <param name="lprcBounds">The rectangle, in <paramref name="hdcDraw"/> coordinates, in which to draw.</param>
    /// <param name="lprcWBounds">The metafile bounds rectangle.</param>
    /// <param name="pfnContinue">A pointer to a callback that can continue or cancel drawing.</param>
    /// <param name="dwContinue">The value passed to <paramref name="pfnContinue"/>.</param>
    /// <returns>The COM status code for the draw operation.</returns>
    [return: MarshalAs(UnmanagedType.I4)]
    [PreserveSig]
    int Draw(
        [MarshalAs(UnmanagedType.U4)] uint dwDrawAspect,
        int lindex,
        IntPtr pvAspect,
        [In] IntPtr ptd,
        IntPtr hdcTargetDev,
        IntPtr hdcDraw,
        [MarshalAs(UnmanagedType.Struct)] ref Rectangle lprcBounds,
        [MarshalAs(UnmanagedType.Struct)] ref Rectangle lprcWBounds,
        IntPtr pfnContinue,
        [MarshalAs(UnmanagedType.U4)] uint dwContinue);

    /// <summary>
    /// Retrieves the color set used to draw the specified aspect.
    /// </summary>
    /// <param name="dwDrawAspect">The aspect whose colors are requested.</param>
    /// <param name="lindex">The index of the part to inspect.</param>
    /// <param name="pvAspect">Additional information about the aspect.</param>
    /// <param name="ptd">A pointer to the target device description.</param>
    /// <param name="hicTargetDev">The information context for the target device.</param>
    /// <param name="ppColorSet">Receives a pointer to the color set.</param>
    /// <returns>The COM status code for the request.</returns>
    [PreserveSig]
    int GetColorSet([In, MarshalAs(UnmanagedType.U4)] int dwDrawAspect,
       int lindex, IntPtr pvAspect, [In] IntPtr ptd,
        IntPtr hicTargetDev, [Out] IntPtr ppColorSet);

    /// <summary>
    /// Freezes the current presentation of an aspect so later draws keep that view.
    /// </summary>
    /// <param name="dwDrawAspect">The aspect to freeze.</param>
    /// <param name="lindex">The index of the part to freeze.</param>
    /// <param name="pvAspect">Additional information about the aspect.</param>
    /// <param name="pdwFreeze">Receives the key that <see cref="Unfreeze"/> uses to release the freeze.</param>
    /// <returns>The COM status code for the freeze.</returns>
    [PreserveSig]
    int Freeze([In, MarshalAs(UnmanagedType.U4)] int dwDrawAspect,
                    int lindex, IntPtr pvAspect, [Out] IntPtr pdwFreeze);

    /// <summary>
    /// Releases a presentation freeze created by <see cref="Freeze"/>.
    /// </summary>
    /// <param name="dwFreeze">The key previously returned through <c>pdwFreeze</c>.</param>
    /// <returns>The COM status code for releasing the freeze.</returns>
    [PreserveSig]
    int Unfreeze([In, MarshalAs(UnmanagedType.U4)] int dwFreeze);

    /// <summary>
    /// Registers an advise sink that is notified when a view aspect changes.
    /// </summary>
    /// <param name="aspects">The aspects for which notifications are requested.</param>
    /// <param name="advf">The advise flags that control how notifications are sent.</param>
    /// <param name="pAdvSink">The sink that receives the notifications.</param>
    void SetAdvise([In, MarshalAs(UnmanagedType.U4)] int aspects,
      [In, MarshalAs(UnmanagedType.U4)] int advf,
      [In, MarshalAs(UnmanagedType.Interface)] IAdviseSink pAdvSink);

    /// <summary>
    /// Retrieves the advise registration established by <see cref="SetAdvise"/>.
    /// </summary>
    /// <param name="paspects">Receives the aspects that are currently registered.</param>
    /// <param name="advf">Receives the advise flags for the current registration.</param>
    /// <param name="pAdvSink">Receives the sink that is currently registered.</param>
    void GetAdvise([In, Out, MarshalAs(UnmanagedType.LPArray)] int[] paspects,
      [In, Out, MarshalAs(UnmanagedType.LPArray)] int[] advf,
      [In, Out, MarshalAs(UnmanagedType.LPArray)] IAdviseSink[] pAdvSink);
}
