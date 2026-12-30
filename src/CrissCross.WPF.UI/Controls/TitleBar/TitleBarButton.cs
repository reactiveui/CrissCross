// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Extensions;
#else
using CrissCross.WPF.UI.Extensions;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Represents TitleBarButton.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public partial class TitleBarButton : System.Windows.Controls.Button, IStyledButton
{
    /// <summary>The transparent background used when the pointer is not over the button.</summary>
    private readonly Brush _defaultBackgroundBrush = Brushes.Transparent; // TODO: Should it be transparent?

    /// <summary>Initializes a new instance of the <see cref="TitleBarButton"/> class.</summary>
    public TitleBarButton()
    {
        Loaded += (_, _) => TitleBarButton_Loaded();
        Unloaded += (_, _) => TitleBarButton_Unloaded();
    }

    /// <summary>Forces button background to change.</summary>
    public void Hover()
    {
        if (IsHovered)
        {
            return;
        }

        Background = MouseOverBackground;
        if (MouseOverButtonsForeground is not null)
        {
            RenderButtonsForeground = MouseOverButtonsForeground;
        }

        IsHovered = true;
    }

    /// <summary>Forces button background to change.</summary>
    public void RemoveHover()
    {
        if (!IsHovered)
        {
            return;
        }

        Background = _defaultBackgroundBrush;
        RenderButtonsForeground = ButtonsForeground;

        IsHovered = false;
        _state = _state with { IsClickedDown = false };
    }

    /// <summary>Invokes click on the button.</summary>
    public void InvokeClick()
    {
        if (new ButtonAutomationPeer(this).GetPattern(PatternInterface.Invoke) is IInvokeProvider invokeProvider)
        {
            invokeProvider.Invoke();
        }

        _state = _state with { IsClickedDown = false };
    }

    /// <summary>Updates hover and press state for native mouse messages and clicks after a release over the button.</summary>
    /// <param name="msg">The native window message.</param>
    /// <param name="messageParameter">The native message parameter containing mouse coordinates for hit tests.</param>
    /// <param name="returnIntPtr">Receives the button's native hit-test code, or zero for other messages.</param>
    /// <returns><see langword="true"/> if the button handles the message; otherwise, <see langword="false"/>.</returns>
    internal bool ReactToHwndHook(User32.WindowMessage msg, IntPtr messageParameter, out IntPtr returnIntPtr)
    {
        returnIntPtr = IntPtr.Zero;

        return msg switch
        {
            User32.WindowMessage.NCHITTEST when this.IsMouseOverElement(messageParameter) =>
                HoverAndReturnHitTest(out returnIntPtr),
            User32.WindowMessage.NCHITTEST or User32.WindowMessage.NCMOUSELEAVE => RemoveHoverAndReturnFalse(),
            User32.WindowMessage.NCLBUTTONDOWN when this.IsMouseOverElement(messageParameter) => SetClickedDownAndReturnTrue(),
            User32.WindowMessage.NCLBUTTONUP when _state.IsClickedDown && this.IsMouseOverElement(messageParameter) => ClickAndReturnTrue(),
            _ => false,
        };
    }

    /// <summary>Updates the native hit-test code when the button role changes.</summary>
    /// <param name="d">The button whose role changed.</param>
    /// <param name="e">The dependency property change that supplies the new role.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ButtonTypePropertyCallback(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((TitleBarButton)d).UpdateReturnValue((TitleBarButtonType)e.NewValue);

    /// <summary>The default and the change callback of <see cref="ButtonType"/>.</summary>
    /// <returns>The metadata.</returns>
    private static PropertyMetadata ButtonTypeMetadata() =>
        new(TitleBarButtonType.Unknown, ButtonTypePropertyCallback);

    /// <summary>The default and the change callback of <see cref="ButtonsForeground"/>.</summary>
    /// <returns>The metadata.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static FrameworkPropertyMetadata ButtonsForegroundMetadata() =>
        new(SystemColors.ControlTextBrush, FrameworkPropertyMetadataOptions.Inherits);

    /// <summary>The default and the change callback of <see cref="MouseOverButtonsForeground"/>.</summary>
    /// <returns>The metadata.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static FrameworkPropertyMetadata MouseOverButtonsForegroundMetadata() =>
        ButtonsForegroundMetadata();

    /// <summary>The default and the change callback of <see cref="RenderButtonsForeground"/>.</summary>
    /// <returns>The metadata.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static FrameworkPropertyMetadata RenderButtonsForegroundMetadata() =>
        MouseOverButtonsForegroundMetadata();

    /// <summary>Applies hover state and returns a hit-test result.</summary>
    /// <param name="returnIntPtr">The native hit-test return pointer.</param>
    /// <returns><see langword="true"/>.</returns>
    private bool HoverAndReturnHitTest(out IntPtr returnIntPtr)
    {
        Hover();
        returnIntPtr = (IntPtr)_state.ReturnValue;
        return true;
    }

    /// <summary>Removes hover state and reports the message as unhandled.</summary>
    /// <returns><see langword="false"/>.</returns>
    private bool RemoveHoverAndReturnFalse()
    {
        RemoveHover();
        return false;
    }

    /// <summary>Stores the native mouse-down state.</summary>
    /// <returns><see langword="true"/>.</returns>
    private bool SetClickedDownAndReturnTrue()
    {
        _state = _state with { IsClickedDown = true };
        return true;
    }

    /// <summary>Invokes the click command.</summary>
    /// <returns><see langword="true"/>.</returns>
    private bool ClickAndReturnTrue()
    {
        InvokeClick();
        return true;
    }

    /// <summary>Stops listening for foreground brush changes when the button unloads.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void TitleBarButton_Unloaded() =>
        DependencyPropertyDescriptor
            .FromProperty(ButtonsForegroundProperty, typeof(Brush))
            .RemoveValueChanged(this, OnButtonsForegroundChanged);

    /// <summary>Applies the current foreground brush and starts listening for changes when the button loads.</summary>
    private void TitleBarButton_Loaded()
    {
        RenderButtonsForeground = ButtonsForeground;
        DependencyPropertyDescriptor
            .FromProperty(ButtonsForegroundProperty, typeof(Brush))
            .AddValueChanged(this, OnButtonsForegroundChanged);
    }

    /// <summary>Applies the normal or hover foreground brush when the normal brush changes.</summary>
    /// <param name="sender">The source of the foreground change.</param>
    /// <param name="e">The foreground change event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnButtonsForegroundChanged(object? sender, EventArgs e) =>
        SetCurrentValue(RenderButtonsForegroundProperty, ForegroundFor(IsHovered, MouseOverButtonsForeground, ButtonsForeground));

    /// <summary>Maps a title bar button role to its native hit-test code.</summary>
    /// <param name="buttonType">The role to map. Restore and maximize use the same native code.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="buttonType"/> is not a defined button role.</exception>
    private void UpdateReturnValue(TitleBarButtonType buttonType)
    {
        var returnValue = buttonType switch
        {
            TitleBarButtonType.Unknown => User32.HitTest.HTNOWHERE,
            TitleBarButtonType.Help => User32.HitTest.HTHELP,
            TitleBarButtonType.Minimize => User32.HitTest.HTMINBUTTON,
            TitleBarButtonType.Close => User32.HitTest.HTCLOSE,
            TitleBarButtonType.Restore or TitleBarButtonType.Maximize => User32.HitTest.HTMAXBUTTON,
            _ => throw new ArgumentOutOfRangeException(nameof(buttonType), buttonType, null),
        };
        _state = _state with { ReturnValue = returnValue };
    }
}
