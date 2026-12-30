// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A custom Fluent Window with more convenience methods.</summary>
/// <remarks>
/// This is a simplified version for Avalonia. Platform-specific features
/// like Windows Mica backdrop are not available cross-platform.
/// </remarks>
[System.Diagnostics.DebuggerDisplay("FluentWindow: {ExtendsContentIntoTitleBar}")]
public class FluentWindow : global::Avalonia.Controls.Window, IFluentWindow
{
    /// <summary>Property for <see cref="ExtendsContentIntoTitleBar"/>.</summary>
    public static readonly StyledProperty<bool> ExtendsContentIntoTitleBarProperty =
        AvaloniaProperty.Register<FluentWindow, bool>(
            nameof(ExtendsContentIntoTitleBar),
            false);

    /// <summary>Initializes a new instance of the <see cref="FluentWindow"/> class.</summary>
    public FluentWindow() => TransparencyLevelHint = FluentWindowOperations.Backdrop();

    /// <summary>Gets or sets a value indicating whether the content extends into the title bar area.</summary>
    public bool ExtendsContentIntoTitleBar
    {
        get => GetValue(ExtendsContentIntoTitleBarProperty);
        set => SetValue(ExtendsContentIntoTitleBarProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => GetType();

    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        ArgumentExceptionHelper.ThrowIfNull(change);

        base.OnPropertyChanged(change);

        if (change.Property != ExtendsContentIntoTitleBarProperty)
        {
            return;
        }

        FluentWindowOperations.ApplyExtendedClientArea(this, change.GetNewValue<bool>());
    }
}
