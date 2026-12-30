// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Markup;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A window without the title bar of Windows, with a corner shape and a material behind its content.</summary>
/// <remarks>Put a <see cref="TitleBar"/> in the content to let the user move, resize and close the window.</remarks>
/// <example>
/// <code lang="xml">
/// &lt;controls:FluentWindow
///     x:Class="MyApp.MainWindow"
///     xmlns:controls="using:CrissCross.WinUI.UI.Controls"
///     ExtendsContentIntoTitleBar="True"
///     WindowBackdropType="Mica"&gt;
///     &lt;Grid&gt;
///         &lt;controls:TitleBar Title="My app" /&gt;
///     &lt;/Grid&gt;
/// &lt;/controls:FluentWindow&gt;
/// </code>
/// </example>
[ContentProperty(Name = nameof(Content))]
[DebuggerDisplay("{GetType().Name,nq}: {Name}")]
public partial class FluentWindow : Microsoft.UI.Xaml.Window, IFluentWindow
{
    /// <summary>What has happened to the window.</summary>
    private FluentWindowState _fluent;

    /// <summary>Initializes a new instance of the <see cref="FluentWindow"/> class.</summary>
    public FluentWindow()
        : this(new FluentWindowChrome())
    {
    }

    /// <summary>Initializes a new instance of the <see cref="FluentWindow"/> class with a chrome of a derived window.</summary>
    /// <param name="chrome">The control at the root of the window.</param>
    protected FluentWindow(IWindowChrome chrome)
    {
        ArgumentExceptionHelper.ThrowIfNull(chrome);

        Chrome = chrome;
        Frame.Attach();
        FluentWindows.SetDefaultSize(Frame);
        HideTitleBar();
        chrome.Element.Loaded += OnChromeLoaded;
    }

    /// <summary>Gets the control at the root of the window.</summary>
    public IWindowChrome Chrome { get; }

    /// <summary>Gets or sets the background of the window.</summary>
    public Brush? Background
    {
        get => Chrome.Element.Background;
        set => Chrome.Element.Background = value;
    }

    /// <summary>Gets or sets the content of the window.</summary>
    public new UIElement? Content
    {
        get => Chrome.Element.Content as UIElement;
        set => Chrome.Element.Content = value;
    }

    /// <inheritdoc/>
    string ICanShowMessages.Owner => Name;

    /// <summary>Extends the content into the title bar.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    protected void HideTitleBar() => Frame.HideTitleBar();

    /// <summary>Applies new corners to the window.</summary>
    /// <param name="oldValue">The previous corners.</param>
    /// <param name="newValue">The new corners.</param>
    protected virtual void OnCornerPreferenceChanged(WindowCornerPreference oldValue, WindowCornerPreference newValue) =>
        FluentWindows.ApplyCorners(this, _fluent.IsLoaded, newValue);

    /// <summary>Applies a new backdrop material to the window.</summary>
    /// <param name="oldValue">The previous material.</param>
    /// <param name="newValue">The new material.</param>
    protected virtual void OnBackdropTypeChanged(WindowBackdropType oldValue, WindowBackdropType newValue) =>
        FluentWindows.ApplyBackdrop(this, Chrome.Element, _fluent.IsLoaded, ExtendsContentIntoTitleBar, newValue);

    /// <summary>Moves the title bar when the content starts or stops reaching into it.</summary>
    /// <param name="oldValue">The previous value.</param>
    /// <param name="newValue">The new value.</param>
    protected virtual void OnExtendsContentIntoTitleBarChanged(bool oldValue, bool newValue) => HideTitleBar();

    /// <summary>Applies the settings once the content is shown.</summary>
    /// <param name="sender">The content.</param>
    /// <param name="e">The event data.</param>
    private void OnChromeLoaded(object sender, RoutedEventArgs e)
    {
        Chrome.Element.Loaded -= OnChromeLoaded;
        _fluent = _fluent with { IsLoaded = true };
        OnCornerPreferenceChanged(default, WindowCornerPreference);
        OnExtendsContentIntoTitleBarChanged(default, ExtendsContentIntoTitleBar);
        OnBackdropTypeChanged(default, WindowBackdropType);
    }
}
