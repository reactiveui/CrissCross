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

/// <summary>A Fluent Window with integrated navigation support.</summary>
[System.Diagnostics.DebuggerDisplay("FluentNavigationWindow: {NavigationView}")]
public class FluentNavigationWindow : global::Avalonia.Controls.Window, IFluentWindow
{
    /// <summary>Property for <see cref="NavigationView"/>.</summary>
    public static readonly StyledProperty<NavigationView?> NavigationViewProperty =
        AvaloniaProperty.Register<FluentNavigationWindow, NavigationView?>(
            nameof(NavigationView));

    /// <summary>Property for <see cref="ExtendsContentIntoTitleBar"/>.</summary>
    public static readonly StyledProperty<bool> ExtendsContentIntoTitleBarProperty =
        FluentWindow.ExtendsContentIntoTitleBarProperty.AddOwner<FluentNavigationWindow>();

    /// <summary>Initializes a new instance of the <see cref="FluentNavigationWindow"/> class.</summary>
    public FluentNavigationWindow() => TransparencyLevelHint = FluentWindowOperations.Backdrop();

    /// <summary>Gets or sets the navigation view for this window.</summary>
    public NavigationView? NavigationView
    {
        get => GetValue(NavigationViewProperty);
        set => SetValue(NavigationViewProperty, value);
    }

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
