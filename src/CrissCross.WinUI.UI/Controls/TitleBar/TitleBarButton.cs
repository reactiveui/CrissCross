// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Automation.Provider;
using Microsoft.UI.Xaml.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A button of a title bar. Its type selects the picture it shows.</summary>
/// <seealso cref="Button" />
[TemplateVisualState(Name = nameof(TitleBarButtonType.Unknown), GroupName = ButtonTypeStates)]
[TemplateVisualState(Name = nameof(TitleBarButtonType.Minimize), GroupName = ButtonTypeStates)]
[TemplateVisualState(Name = nameof(TitleBarButtonType.Close), GroupName = ButtonTypeStates)]
[TemplateVisualState(Name = nameof(TitleBarButtonType.Maximize), GroupName = ButtonTypeStates)]
[TemplateVisualState(Name = nameof(TitleBarButtonType.Restore), GroupName = ButtonTypeStates)]
[TemplateVisualState(Name = nameof(TitleBarButtonType.Help), GroupName = ButtonTypeStates)]
[DebuggerDisplay("TitleBarButton: {ButtonType}")]
public partial class TitleBarButton : Microsoft.UI.Xaml.Controls.Button
{
    /// <summary>The visual states for the picture on the button.</summary>
    private const string ButtonTypeStates = "ButtonTypeStates";

    /// <summary>Initializes a new instance of the <see cref="TitleBarButton"/> class.</summary>
    public TitleBarButton() => DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(TitleBarButton));

    /// <summary>Shows the hover colors.</summary>
    public void Hover()
    {
        if (IsHovered)
        {
            return;
        }

        IsHovered = true;
        var normalBackground = ReadLocalValue(BackgroundProperty);
        _state = _state with { NormalBackground = normalBackground };
        Background = MouseOverBackground;
        UpdateForeground();
    }

    /// <summary>Shows the normal colors.</summary>
    public void RemoveHover()
    {
        if (!IsHovered)
        {
            return;
        }

        IsHovered = false;
        if (_state.NormalBackground is Brush brush)
        {
            Background = brush;
        }
        else
        {
            ClearValue(BackgroundProperty);
        }

        _state = _state with { NormalBackground = null };
        UpdateForeground();
    }

    /// <summary>Clicks the button.</summary>
    public void InvokeClick()
    {
        if (FrameworkElementAutomationPeer.CreatePeerForElement(this).GetPattern(PatternInterface.Invoke)
            is not IInvokeProvider provider)
        {
            return;
        }

        provider.Invoke();
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        UpdateIconState();
        UpdateButtonType();
        UpdateForeground();
    }

    /// <inheritdoc />
    protected override void OnPointerEntered(PointerRoutedEventArgs e)
    {
        base.OnPointerEntered(e);
        Hover();
    }

    /// <inheritdoc />
    protected override void OnPointerExited(PointerRoutedEventArgs e)
    {
        base.OnPointerExited(e);
        RemoveHover();
    }

    /// <inheritdoc />
    [ExcludeFromCodeCoverage]
    protected override void OnPointerCanceled(PointerRoutedEventArgs e)
    {
        base.OnPointerCanceled(e);
        RemoveHover();
    }

    /// <summary>The default and the change callback of <see cref="ButtonType"/>.</summary>
    /// <returns>The metadata.</returns>
    private static PropertyMetadata ButtonTypeMetadata() =>
        new(TitleBarButtonType.Unknown, static (d, _) => ((TitleBarButton)d).UpdateButtonType());

    /// <summary>The default and the change callback of <see cref="ButtonsForeground"/>.</summary>
    /// <returns>The metadata.</returns>
    private static PropertyMetadata ButtonsForegroundMetadata() =>
        new(null, static (d, _) => ((TitleBarButton)d).UpdateForeground());

    /// <summary>The default and the change callback of <see cref="MouseOverButtonsForeground"/>.</summary>
    /// <returns>The metadata.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static PropertyMetadata MouseOverButtonsForegroundMetadata() =>
        ButtonsForegroundMetadata();

    /// <summary>The default and the change callback of <see cref="RenderButtonsForeground"/>.</summary>
    /// <returns>The metadata.</returns>
    private static PropertyMetadata RenderButtonsForegroundMetadata() =>
        new(null);

    /// <summary>Shows the picture of the role.</summary>
    private void UpdateButtonType()
    {
        CommandParameter = ButtonType;
        _ = VisualStateManager.GoToState(this, ButtonType.ToString(), false);
    }

    /// <summary>Selects the color of the picture.</summary>
    private void UpdateForeground() =>
        RenderButtonsForeground = ForegroundFor(IsHovered, MouseOverButtonsForeground, ButtonsForeground);
}
