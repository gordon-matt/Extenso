using System.Reflection;

namespace Extenso.Windows.Forms;

/// <summary>
/// Provides extension methods for <see cref="Control"/>.
/// </summary>
public static class ControlExtensions
{
    private delegate object GetControlPropertyThreadSafeDelegate(Control control, string propertyName, object[] args);

    private delegate void SetControlPropertyThreadSafeDelegate(Control control, string propertyName, object propertyValue);

    extension(Control control)
    {
        /// <summary>
        /// Reads a property on the thread that created the control.
        /// </summary>
        /// <param name="propertyName">The name of the property to read.</param>
        /// <param name="args">The arguments passed to an indexed property, or <see langword="null"/> when the property takes none.</param>
        /// <returns>The value returned by the property.</returns>
        /// <remarks>
        /// When <see cref="Control.InvokeRequired"/> is <see langword="true"/>, the call is marshaled with <see cref="Control.Invoke(Delegate, object[])"/> and the calling thread blocks until the control's thread finishes.
        /// The property is then read with <see cref="Type.InvokeMember(string, BindingFlags, Binder, object, object[])"/> using <see cref="BindingFlags.GetProperty"/>.
        /// </remarks>
        public object GetPropertyThreadSafe(string propertyName, object[] args) => control.InvokeRequired
            ? control.Invoke(new GetControlPropertyThreadSafeDelegate(
                GetPropertyThreadSafe),
                [control, propertyName, args])
            : control.GetType().InvokeMember(
                propertyName,
                BindingFlags.GetProperty,
                null,
                control,
                args);

        //FROM: http://dnpextensions.codeplex.com
        /// <summary>
        /// Determines whether the control or one of its parents is open in the Windows Forms designer.
        /// </summary>
        /// <returns>
        /// <see langword="true"/> when <see cref="Control.Site"/> is in design mode on the control or a parent; otherwise, <see langword="false"/>.
        /// </returns>
        /// <remarks>
        /// The designer sets design mode on the control it is designing.
        /// A child control does not report that its parent is in design mode, so this method walks <see cref="Control.Parent"/>.
        /// </remarks>
        /// <example>
        /// <code>
        /// bool designMode = this.button1.IsInWinDesignMode();
        /// </code>
        /// </example>
        public bool IsInWinDesignMode()
        {
            bool ret = false;

            var ctl = control;
            while (ctl is not null)
            {
                var site = ctl.Site;
                if (site is not null)
                {
                    if (site.DesignMode)
                    {
                        ret = true;
                        break;
                    }
                }
                ctl = ctl.Parent;
            }

            return ret;
        }

        /// <summary>
        /// Assigns a property on the thread that created the control.
        /// </summary>
        /// <param name="propertyName">The name of the property to assign.</param>
        /// <param name="propertyValue">The value to assign.</param>
        /// <remarks>
        /// When <see cref="Control.InvokeRequired"/> is <see langword="true"/>, the call is marshaled with <see cref="Control.Invoke(Delegate, object[])"/> and the calling thread blocks until the control's thread finishes.
        /// The property is then assigned with <see cref="Type.InvokeMember(string, BindingFlags, Binder, object, object[])"/> using <see cref="BindingFlags.SetProperty"/>.
        /// </remarks>
        public void SetPropertyThreadSafe(string propertyName, object propertyValue)
        {
            if (control.InvokeRequired)
            {
                control.Invoke(new SetControlPropertyThreadSafeDelegate(
                    SetPropertyThreadSafe),
                    [control, propertyName, propertyValue]);
            }
            else
            {
                control.GetType().InvokeMember(
                    propertyName,
                    BindingFlags.SetProperty,
                    null,
                    control,
                    [propertyValue]);
            }
        }
    }
}
