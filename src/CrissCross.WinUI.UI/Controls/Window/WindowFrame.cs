// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Windowing;
using WinRT.Interop;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Gives a window a name and a size in effective pixels, and shows its content in a themed root.</summary>
internal sealed class WindowFrame
{
    /// <summary>The largest difference between two display scales that are the same.</summary>
    private const double ScaleTolerance = 0.001;

    /// <summary>The window.</summary>
    private readonly Microsoft.UI.Xaml.Window _window;

    /// <summary>The root of its content.</summary>
    private readonly Microsoft.UI.Xaml.Controls.ContentControl _chrome;

    /// <summary>The values that change.</summary>
    private WindowFrameState _state;

    /// <summary>Initializes a new instance of the <see cref="WindowFrame"/> class.</summary>
    /// <param name="window">The window.</param>
    /// <param name="chrome">The root of its content.</param>
    internal WindowFrame(Microsoft.UI.Xaml.Window window, Microsoft.UI.Xaml.Controls.ContentControl chrome)
    {
        _window = window;
        _chrome = chrome;
    }

    /// <summary>Gets the root whose display scale is followed.</summary>
    internal XamlRoot? WatchedRoot => _state.Root;

    /// <summary>Gets or sets the name that message requests use to find the window. It is unique by default.</summary>
    internal string Name
    {
        get;
        set
        {
            ArgumentExceptionHelper.ThrowIfNullOrWhiteSpace(value);
            field = value;
        }
    } = $"CrissCrossWindow_{Guid.NewGuid():N}";

    /// <summary>Gets the native handle of the window.</summary>
    internal nint Handle => WindowNative.GetWindowHandle(_window);

    /// <summary>Gets or sets the width of the window in effective pixels.</summary>
    internal double Width
    {
        get => _window.AppWindow.Size.Width / GetScale();
        set => Resize(value, Height);
    }

    /// <summary>Gets or sets the height of the window in effective pixels.</summary>
    internal double Height
    {
        get => _window.AppWindow.Size.Height / GetScale();
        set => Resize(Width, value);
    }

    /// <summary>Gets or sets the smallest width in effective pixels.</summary>
    internal double MinWidth
    {
        get => _state.MinWidth;
        set
        {
            _state = _state with { MinWidth = value };
            ApplyMinimum();
        }
    }

    /// <summary>Gets or sets the smallest height in effective pixels.</summary>
    internal double MinHeight
    {
        get => _state.MinHeight;
        set
        {
            _state = _state with { MinHeight = value };
            ApplyMinimum();
        }
    }

    /// <summary>Shows the themed root in the window and registers the window with the application.</summary>
    internal void Attach()
    {
        ApplicationThemeManager.Apply(_chrome);
        _window.Content = _chrome;
        UiApplication.Current.RegisterWindow(_window);
        _chrome.Loaded += OnLoaded;

        // Destroying rather than Closed: a handler of Closed can still keep the window open.
        _window.AppWindow.Destroying += OnDestroying;
    }

    /// <summary>Sets the size and the smallest size of the window.</summary>
    /// <param name="width">The width in effective pixels.</param>
    /// <param name="height">The height in effective pixels.</param>
    /// <param name="minWidth">The smallest width in effective pixels.</param>
    /// <param name="minHeight">The smallest height in effective pixels.</param>
    internal void SetSize(double width, double height, double minWidth, double minHeight)
    {
        _state = _state with { MinWidth = minWidth, MinHeight = minHeight };
        ApplyMinimum();
        Resize(width, height);
    }

    /// <summary>Hides the title bar that Windows draws, together with its buttons.</summary>
    internal void HideTitleBar()
    {
        _window.ExtendsContentIntoTitleBar = true;
        _window.AppWindow.TitleBar.PreferredHeightOption = TitleBarHeightOption.Collapsed;
    }

    /// <summary>Follows the display scale of a root, and stops following the earlier one.</summary>
    /// <param name="root">The root, or null to follow none.</param>
    internal void Watch(XamlRoot? root)
    {
        if (_state.IsClosed || ReferenceEquals(_state.Root, root))
        {
            return;
        }

        _state.Root?.Changed -= OnRootChanged;
        root?.Changed += OnRootChanged;
        _state = _state with { Root = root };
    }

    /// <summary>Applies the smallest size again if the display scale has changed.</summary>
    /// <param name="scale">The display scale of the root.</param>
    internal void ApplyScale(double scale)
    {
        // A closed window has no AppWindow left to apply the size to.
        if (_state.IsClosed || Math.Abs(scale - _state.Scale) < ScaleTolerance)
        {
            return;
        }

        ApplyMinimum();
    }

    /// <summary>Resizes the window.</summary>
    /// <param name="width">The width in effective pixels.</param>
    /// <param name="height">The height in effective pixels.</param>
    internal void Resize(double width, double height)
    {
        var scale = GetScale();
        _window.AppWindow.Resize(new(WindowPlacement.ToPixels(width, scale), WindowPlacement.ToPixels(height, scale)));
    }

    /// <summary>Gets the display scale of the monitor that shows the window.</summary>
    /// <returns>The number of physical pixels in one effective pixel.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private double GetScale() => WindowPlacement.GetScale(NativeMethods.GetDpiForWindow(Handle));

    /// <summary>Applies the smallest size for the current display scale.</summary>
    private void ApplyMinimum()
    {
        var scale = GetScale();
        _state = _state with { Scale = scale };
        if (_window.AppWindow.Presenter is not OverlappedPresenter presenter)
        {
            return;
        }

        presenter.PreferredMinimumWidth = WindowPlacement.ToPixels(_state.MinWidth, _state.Scale);
        presenter.PreferredMinimumHeight = WindowPlacement.ToPixels(_state.MinHeight, _state.Scale);
    }

    /// <summary>Starts following the display scale.</summary>
    /// <param name="sender">The root of the content.</param>
    /// <param name="e">The event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnLoaded(object sender, RoutedEventArgs e) => Watch(((FrameworkElement)sender).XamlRoot);

    /// <summary>Applies the smallest size again when the display scale changes.</summary>
    /// <param name="sender">The root of the visual tree.</param>
    /// <param name="args">The event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnRootChanged(XamlRoot sender, XamlRootChangedEventArgs args) => ApplyScale(sender.RasterizationScale);

    /// <summary>Stops following the root of a window that is being destroyed.</summary>
    /// <param name="sender">The window.</param>
    /// <param name="args">The event data.</param>
    private void OnDestroying(AppWindow sender, object args)
    {
        Watch(null);
        _state = _state with { IsClosed = true };
    }
}
