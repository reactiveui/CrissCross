// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media.Effects;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
using ReactiveUI;

#if REACTIVE_SHIM
using static ReactiveUI.Reactive.TransitioningContentControl;
#else
using static ReactiveUI.TransitioningContentControl;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF;
#else
namespace CrissCross.WPF;
#endif

/// <summary>Displays WebView2 content with a WPF routed navigation window layered above it.</summary>
/// <seealso cref="ContentControl" />
/// <seealso cref="IDisposable" />
[System.Diagnostics.DebuggerDisplay("NavigationWebView: {CanNavigateBack}")]
public class NavigationWebView : ContentControl, IDisposable, IUseNavigation, IActivatableView
{
    /// <summary>The automatic dispose property.</summary>
    public static readonly DependencyProperty AutoDisposeProperty = DependencyProperty.Register(
        nameof(AutoDispose),
        typeof(bool),
        typeof(NavigationWebView),
        new(true, AutoDisposePropertyChanged));

    /// <summary>The navigate back is enabled property.</summary>
    public static readonly DependencyProperty NavigateBackIsEnabledProperty = DependencyProperty.Register(
        nameof(NavigateBackIsEnabled),
        typeof(bool?),
        typeof(NavigationWebView),
        new(true, NavigateBackChanged));

    /// <summary>The navigation frame property.</summary>
    public static readonly DependencyProperty NavigationFrameProperty = DependencyProperty.Register(
        nameof(NavigationFrame),
        typeof(ViewModelRoutedViewHost),
        typeof(NavigationWebView),
        new(NavigationFrameChanged));

    /// <summary>The transition property.</summary>
    public static readonly DependencyProperty TransitionProperty = DependencyProperty.Register(
        nameof(Transition),
        typeof(TransitionType),
        typeof(NavigationWebView),
        new(TransitionType.Fade, TransitionChanged));

    /// <summary>The source property.</summary>
    public static readonly DependencyProperty SourceProperty = DependencyProperty.Register(
        nameof(Source),
        typeof(Uri),
        typeof(NavigationWebView),
        new(SourceChanged));

    /// <summary>The dependency property for <see cref="ZoomFactor"/>.</summary>
    public static readonly DependencyProperty ZoomFactorProperty = DependencyProperty.Register(
        nameof(ZoomFactor),
        typeof(double),
        typeof(NavigationWebView),
        new(1.0, ZoomFactorPropertyChanged));

    /// <summary>The dependency property for the control's <see cref="Content"/>.</summary>
    public static new readonly DependencyProperty ContentProperty = DependencyProperty.Register(
        nameof(Content),
        typeof(object),
        typeof(NavigationWebView),
        new(null, ContentChanged));

    /// <summary>The default background color property.</summary>
    public static readonly DependencyProperty DefaultBackgroundColorProperty = DependencyProperty.Register(
        nameof(DefaultBackgroundColor),
        typeof(System.Drawing.Color),
        typeof(NavigationWebView),
        new(System.Drawing.Color.White, DefaultBackgroundColorPropertyChanged));

    /// <summary>The allow external drop property.</summary>
    public static readonly DependencyProperty AllowExternalDropProperty = DependencyProperty.Register(
        nameof(AllowExternalDrop),
        typeof(bool),
        typeof(NavigationWebView),
        new(true, AllowExternalDropPropertyChanged));

    /// <summary>The design mode foreground color property.</summary>
    public static readonly DependencyProperty DesignModeForegroundColorProperty = DependencyProperty.Register(
        nameof(DesignModeForegroundColor),
        typeof(System.Drawing.Color),
        typeof(NavigationWebView),
        new(System.Drawing.Color.Black, DesignModeForegroundColorChanged));

    /// <summary>Stores the web browser.</summary>
    private readonly WebView2 _webBrowser;

    /// <summary>Holds the child window host that layers the routed navigation window over the browser.</summary>
    private NavigationOverlayState _state;

    /// <summary>Records whether disposal has started so cleanup runs only once.</summary>
    private int _disposedValue;

    /// <summary>Initializes a new instance of the <see cref="NavigationWebView"/> class.</summary>
    public NavigationWebView()
    {
        _webBrowser = new() { HorizontalAlignment = HorizontalAlignment.Stretch, VerticalAlignment = VerticalAlignment.Stretch, };

        // The browser changes these itself, so copy them back to keep this control's properties and bindings current.
        _webBrowser.SourceChanged += (_, _) => SetCurrentValue(SourceProperty, _webBrowser.Source);
        _webBrowser.ZoomFactorChanged += (_, _) => SetCurrentValue(ZoomFactorProperty, _webBrowser.ZoomFactor);
    }

    /// <inheritdoc/>
    string? IUseNavigation.Name => NavigationFrame?.HostName ?? Name;

    /// <inheritdoc/>
    string? IUseHostedNavigation.Name => NavigationFrame?.HostName ?? Name;

    /// <summary>Gets an observable that reports whether the hosted navigator can return to a previous view.</summary>
    /// <remarks>Access this property after the control finishes loading and the navigation host is ready.</remarks>
    public IObservable<bool?> CanNavigateBack => _state.WindowHost!.Window.CanNavigateBack;

    /// <summary>Gets or sets a value indicating whether [navigate back is enabled].</summary>
    /// <value>
    ///   <c>true</c> if [navigate back is enabled]; otherwise, <c>false</c>.
    /// </value>
    [Category("Common")]
    public bool? NavigateBackIsEnabled
    {
        get => (bool?)GetValue(NavigateBackIsEnabledProperty);
        set => SetValue(NavigateBackIsEnabledProperty, value);
    }

    /// <summary>Gets or sets the color of the design mode foreground.</summary>
    /// <value>
    /// The color of the design mode foreground.
    /// </value>
    [Category("Common")]
    public System.Drawing.Color DesignModeForegroundColor
    {
        get => (System.Drawing.Color)GetValue(DesignModeForegroundColorProperty);
        set => SetValue(DesignModeForegroundColorProperty, value);
    }

    /// <summary>Gets or sets the source.</summary>
    /// <value>
    /// The source.
    /// </value>
    [Category("Common")]
    public Uri Source
    {
        get => (Uri)GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    /// <summary>Gets or sets the default color of the background.</summary>
    /// <value>
    /// The default color of the background.
    /// </value>
    [Category("Common")]
    public System.Drawing.Color DefaultBackgroundColor
    {
        get => (System.Drawing.Color)GetValue(DefaultBackgroundColorProperty);
        set => SetValue(DefaultBackgroundColorProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether [allow external drop].</summary>
    /// <value>
    ///   <c>true</c> if [allow external drop]; otherwise, <c>false</c>.
    /// </value>
    [Category("Common")]
    public bool AllowExternalDrop
    {
        get => (bool)GetValue(AllowExternalDropProperty);
        set => SetValue(AllowExternalDropProperty, value);
    }

    /// <summary>
    /// Gets a value indicating whether this instance can go back.
    /// if the WebView can navigate to a previous page in the navigation
    ///     history. Wrapper around the Microsoft.Web.WebView2.Core.CoreWebView2.CanGoBack
    /// property of Microsoft.Web.WebView2.Wpf.WebView2.CoreWebView2. If
    /// Microsoft.Web.WebView2.Wpf.WebView2.CoreWebView2
    ///     isn't initialized yet then returns false.
    /// </summary>
    /// <value>
    ///   <c>true</c> if this instance can go back; otherwise, <c>false</c>.
    /// </value>
    [Browsable(false)]
    public bool CanGoBack => _webBrowser.CanGoBack;

    /// <summary>
    /// Gets a value indicating whether this instance can go forward.
    /// if the WebView can navigate to a next page in the navigation history.
    ///     Wrapper around the Microsoft.Web.WebView2.Core.CoreWebView2.CanGoForward property
    ///     of Microsoft.Web.WebView2.Wpf.WebView2.CoreWebView2. If Microsoft.Web.WebView2.Wpf.WebView2.CoreWebView2
    ///     isn't initialized yet then returns false.
    /// </summary>
    /// <value>
    ///   <c>true</c> if this instance can go forward; otherwise, <c>false</c>.
    /// </value>
    [Browsable(false)]
    public bool CanGoForward => _webBrowser.CanGoForward;

    /// <summary>Gets or sets a value indicating whether [zoom factor].</summary>
    /// <value>
    ///   <c>true</c> if [zoom factor]; otherwise, <c>false</c>.
    /// </value>
    [Category("Common")]
    public double ZoomFactor
    {
        get => (double)GetValue(ZoomFactorProperty);
        set => SetValue(ZoomFactorProperty, value);
    }

    /// <summary>Gets or sets the content of the XAML overlay />.</summary>
    [Bindable(true)]
    [Category("Content")]
    public new object Content
    {
        get => GetValue(ContentProperty);
        set => SetValue(ContentProperty, value);
    }

    /// <summary>Gets the opacity mask.</summary>
    /// <value>
    /// The opacity mask.
    /// </value>
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public new System.Windows.Media.Brush OpacityMask => _webBrowser.OpacityMask;

    /// <summary>Gets the opacity of the underlying browser control, from zero for transparent to one for opaque.</summary>
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public new double Opacity => _webBrowser.Opacity;

    /// <summary>Gets the visual effect applied to the underlying browser control.</summary>
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public new Effect Effect => _webBrowser.Effect;

    /// <summary>Gets the context menu.</summary>
    /// <value>
    /// The context menu.
    /// </value>
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public new ContextMenu ContextMenu => _webBrowser.ContextMenu;

    /// <summary>Gets the focus visual style.</summary>
    /// <value>
    /// The focus visual style.
    /// </value>
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public new Style FocusVisualStyle => _webBrowser.FocusVisualStyle;

    /// <summary>Gets the input scope.</summary>
    /// <value>
    /// The input scope.
    /// </value>
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public new InputScope InputScope => _webBrowser.InputScope;

    /// <summary>Gets the navigation frame.</summary>
    /// <value>
    /// The navigation frame.
    /// </value>
    /// <remarks>This is <see langword="null"/> until the hosted window's template supplies a frame.</remarks>
    public ViewModelRoutedViewHost NavigationFrame => (ViewModelRoutedViewHost)GetValue(NavigationFrameProperty);

    /// <summary>Gets or sets the transition.</summary>
    /// <value>
    /// The transition.
    /// </value>
    [Category("Common")]
    public TransitionType Transition
    {
        get => (TransitionType)GetValue(TransitionProperty);
        set => SetValue(TransitionProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether [automatic dispose].</summary>
    /// <value>
    ///   <c>true</c> if [automatic dispose]; otherwise, <c>false</c>.
    /// </value>
    public bool AutoDispose
    {
        get => (bool)GetValue(AutoDisposeProperty);
        set => SetValue(AutoDisposeProperty, value);
    }

    /// <summary>
    /// Navigates the WebView to the previous page in the navigation history. Equivalent
    /// to calling Microsoft.Web.WebView2.Core.CoreWebView2.GoBack on Microsoft.Web.WebView2.Wpf.WebView2.CoreWebView2
    ///     If CoreWebView2 hasn't been initialized yet then does nothing.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void GoBack() => _webBrowser.GoBack();

    /// <summary>
    /// Navigates the WebView to the next page in the navigation history. Equivalent
    /// to calling Microsoft.Web.WebView2.Core.CoreWebView2.GoForward on
    /// Microsoft.Web.WebView2.Wpf.WebView2.CoreWebView2
    ///     If CoreWebView2 hasn't been initialized yet then does nothing.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void GoForward() => _webBrowser.GoForward();

    /// <summary>
    /// Reloads the current page. Equivalent to calling Microsoft.Web.WebView2.Core.CoreWebView2.Reload
    ///     on Microsoft.Web.WebView2.Wpf.WebView2.CoreWebView2.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Reload() => _webBrowser.Reload();

    /// <summary>
    /// Stops all navigations and pending resource fetches. Equivalent to calling
    /// Microsoft.Web.WebView2.Core.CoreWebView2.Stop
    ///     on Microsoft.Web.WebView2.Wpf.WebView2.CoreWebView2.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Stop() => _webBrowser.Stop();

    /// <summary>
    /// Initiates a navigation to htmlContent as source HTML of a new document. Equivalent
    ///     to calling Microsoft.Web.WebView2.Core.CoreWebView2.NavigateToString(System.String)
    ///     on Microsoft.Web.WebView2.Wpf.WebView2.CoreWebView2.
    /// </summary>
    /// <param name="htmlContent">Content of the HTML.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void NavigateToString(string htmlContent) => _webBrowser.NavigateToString(htmlContent);

    /// <summary>
    /// Executes JavaScript code from the javaScript parameter in the current top level
    /// document rendered in the WebView. Equivalent to calling
    /// Microsoft.Web.WebView2.Core.CoreWebView2.ExecuteScriptAsync(System.String)
    ///     on Microsoft.Web.WebView2.Wpf.WebView2.CoreWebView2.
    /// </summary>
    /// <param name="javaScript">The java script.</param>
    /// <returns>A string.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task<string> ExecuteScriptAsync(string javaScript) => _webBrowser.ExecuteScriptAsync(javaScript);

    /// <summary>Ensures the core web view2 asynchronous.</summary>
    /// <returns>A Task that represents the background initialization process. When the task completes
    ///     then the Microsoft.Web.WebView2.Wpf.WebView2.CoreWebView2 property will be available
    /// for use (i.e. non-null). Note that the control's
    /// Microsoft.Web.WebView2.Wpf.WebView2.CoreWebView2InitializationCompleted
    ///     event will be invoked before the task completes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task EnsureCoreWebView2Async() => _webBrowser.EnsureCoreWebView2Async();

    /// <summary>Ensures the core web view is initialized with controller options.</summary>
    /// <param name="environment">The environment.</param>
    /// <param name="controllerOptions">The controller options.</param>
    /// <returns>A task that represents the initialization.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task EnsureCoreWebView2Async(
        CoreWebView2Environment? environment,
        CoreWebView2ControllerOptions? controllerOptions) =>
        _webBrowser.EnsureCoreWebView2Async(environment, controllerOptions);

    /// <summary>Ensures the core web view2 asynchronous.</summary>
    /// <param name="environment">The environment.</param>
    /// <returns>A Task that represents the background initialization process. When the task completes
    ///     then the Microsoft.Web.WebView2.Wpf.WebView2.CoreWebView2 property will be available
    /// for use (i.e. non-null). Note that the control's
    /// Microsoft.Web.WebView2.Wpf.WebView2.CoreWebView2InitializationCompleted
    ///     event will be invoked before the task completes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task EnsureCoreWebView2Async(CoreWebView2Environment environment) =>
        _webBrowser.EnsureCoreWebView2Async(environment);

    /// <summary>Disposes the browser and closes the hosted navigation window.</summary>
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Makes the control's navigation frame follow the hosted window's, which its template supplies.</summary>
    /// <param name="view">The control.</param>
    /// <param name="window">The hosted window.</param>
    internal static void BindFrame(NavigationWebView view, NavigationWindow window)
    {
        _ = BindingOperations.SetBinding(
            view,
            NavigationFrameProperty,
            new Binding { Source = window, Path = new(NavigationWindow.NavigationFrameProperty), Mode = BindingMode.OneWay });
        _ = window.ApplyTemplate();
    }

    /// <summary>Raises the <see cref="E:System.Windows.FrameworkElement.Initialized" /> event. This method is invoked
    /// whenever <see cref="P:System.Windows.FrameworkElement.IsInitialized" /> is set to <see langword="true" />
    /// internally.</summary>
    /// <param name="e">The <see cref="T:System.Windows.RoutedEventArgs" /> that contains the event data.</param>
    protected override void OnInitialized(EventArgs e)
    {
        base.OnInitialized(e);
        if (Volatile.Read(ref _disposedValue) != 0)
        {
            return;
        }

        WindowHost<NavigationWindow> windowHost = new(Name);
        _state = _state with { WindowHost = windowHost };
        var window = windowHost.Window;
        window.HorizontalAlignment = HorizontalAlignment;
        window.VerticalAlignment = VerticalAlignment;
        window.NavigateBackIsEnabled = NavigateBackIsEnabled;
        window.Transition = Transition;
        BindFrame(this, window);

        var layoutRoot = new Grid();
        _ = layoutRoot.Children.Add(_webBrowser);
        _ = layoutRoot.Children.Add(windowHost);

        // Content on this class is the overlay property; the visual tree belongs to the base property.
        base.Content = layoutRoot;
        UpdateAutoDispose(AutoDispose);
    }

    /// <summary>Releases unmanaged and - optionally - managed resources.</summary>
    /// <param name="disposing"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to release
    /// only unmanaged resources.</param>
    protected virtual void Dispose(bool disposing)
    {
        // A call without managed resources must leave the flag free for a later Dispose().
        if (!disposing || Interlocked.Exchange(ref _disposedValue, 1) != 0)
        {
            return;
        }

        _webBrowser.Dispose();
        _state.WindowHost?.Close();
        _state.WindowHost?.Dispose();
    }

    /// <summary>Puts the overlay content into a newly supplied frame.</summary>
    /// <param name="dependencyObject">The dependency object.</param>
    /// <param name="args">The dependency property changed event arguments.</param>
    private static void NavigationFrameChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
    {
        // The window template shows only the routed host, so overlay content goes into the host.
        if (args.NewValue is ViewModelRoutedViewHost frame && ((NavigationWebView)dependencyObject).Content is { } overlay)
        {
            frame.Content = overlay;
        }
    }

    /// <summary>Copies the new background color to the browser.</summary>
    /// <param name="dependencyObject">The dependency object.</param>
    /// <param name="args">The dependency property changed event arguments.</param>
    private static void DefaultBackgroundColorPropertyChanged(
        DependencyObject dependencyObject,
        DependencyPropertyChangedEventArgs args) =>
        ((NavigationWebView)dependencyObject)._webBrowser.DefaultBackgroundColor = (System.Drawing.Color)args.NewValue;

    /// <summary>Copies the new zoom factor to the browser.</summary>
    /// <param name="dependencyObject">The dependency object.</param>
    /// <param name="args">The dependency property changed event arguments.</param>
    private static void ZoomFactorPropertyChanged(
        DependencyObject dependencyObject,
        DependencyPropertyChangedEventArgs args) =>
        ((NavigationWebView)dependencyObject)._webBrowser.ZoomFactor = (double)args.NewValue;

    /// <summary>Updates whether the browser accepts items dragged from outside it.</summary>
    /// <param name="dependencyObject">The dependency object.</param>
    /// <param name="args">The dependency property changed event arguments.</param>
    private static void AllowExternalDropPropertyChanged(
        DependencyObject dependencyObject,
        DependencyPropertyChangedEventArgs args) =>
        ((NavigationWebView)dependencyObject)._webBrowser.AllowExternalDrop = (bool)args.NewValue;

    /// <summary>Copies the new design-time foreground color to the browser.</summary>
    /// <param name="dependencyObject">The dependency object.</param>
    /// <param name="args">The dependency property changed event arguments.</param>
    private static void DesignModeForegroundColorChanged(
        DependencyObject dependencyObject,
        DependencyPropertyChangedEventArgs args) =>
        ((NavigationWebView)dependencyObject)._webBrowser.DesignModeForegroundColor = (System.Drawing.Color)args.NewValue;

    /// <summary>Navigates the browser when the source changes to a non-null URI.</summary>
    /// <param name="dependencyObject">The dependency object.</param>
    /// <param name="args">The dependency property changed event arguments.</param>
    private static void SourceChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
    {
        if (dependencyObject is not NavigationWebView browser || args.NewValue is not Uri source)
        {
            return;
        }

        browser._webBrowser.Source = source;
    }

    /// <summary>Passes the new backward navigation setting to the hosted window, if present.</summary>
    /// <param name="dependencyObject">The dependency object.</param>
    /// <param name="args">The dependency property changed event arguments.</param>
    private static void NavigateBackChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
    {
        if (dependencyObject is not NavigationWebView { _state.WindowHost: { } host })
        {
            return;
        }

        host.Window.NavigateBackIsEnabled = (bool?)args.NewValue;
    }

    /// <summary>Copies the new view transition to the hosted navigation window, if present.</summary>
    /// <param name="dependencyObject">The dependency object.</param>
    /// <param name="args">The dependency property changed event arguments.</param>
    private static void TransitionChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
    {
        if (dependencyObject is not NavigationWebView { _state.WindowHost: { } host })
        {
            return;
        }

        host.Window.Transition = (TransitionType)args.NewValue;
    }

    /// <summary>Shows the new overlay content in the hosted navigation frame, if present.</summary>
    /// <param name="dependencyObject">The dependency object.</param>
    /// <param name="args">The dependency property changed event arguments.</param>
    private static void ContentChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
    {
        if (dependencyObject is not NavigationWebView { NavigationFrame: { } frame })
        {
            return;
        }

        frame.Content = args.NewValue;
    }

    /// <summary>Subscribes or unsubscribes the handler that disposes the control when the browser unloads.</summary>
    /// <param name="dependencyObject">The dependency object.</param>
    /// <param name="args">The dependency property changed event arguments.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void AutoDisposePropertyChanged(
        DependencyObject dependencyObject,
        DependencyPropertyChangedEventArgs args) =>
        ((NavigationWebView)dependencyObject).UpdateAutoDispose((bool)args.NewValue);

    /// <summary>Leaves at most one unload handler attached, and none when automatic disposal is off.</summary>
    /// <param name="autoDispose">Whether to dispose when the browser unloads.</param>
    private void UpdateAutoDispose(bool autoDispose)
    {
        _webBrowser.Unloaded -= OnWebBrowserUnloaded;
        if (!autoDispose)
        {
            return;
        }

        _webBrowser.Unloaded += OnWebBrowserUnloaded;
    }

    /// <summary>Disposes this control when the underlying browser unloads.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="e">The routed event arguments.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnWebBrowserUnloaded(object sender, RoutedEventArgs e) => Dispose();
}
