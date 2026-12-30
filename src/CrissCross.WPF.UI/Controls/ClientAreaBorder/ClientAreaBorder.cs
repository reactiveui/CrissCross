// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Shell;
using Size = System.Windows.Size;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Keeps a window's content within the usable area when custom window chrome extends beyond it.</summary>
/// <remarks>
/// Place this border around the content presenter in a window template that uses <see cref="WindowChrome"/>.
/// The border adds padding when the window is maximized. The window style does not need a separate margin trigger for that state.
/// </remarks>
/// <example>
/// <code lang="xml">
/// &lt;Style
///     x:Key="MyWindowCustomStyle"
///     BasedOn="{StaticResource {x:Type Window}}"
///     TargetType="{x:Type controls:FluentWindow}"&gt;
///     &lt;Setter Property="Template" &gt;
///         &lt;Setter.Value&gt;
///             &lt;ControlTemplate TargetType="{x:Type Window}"&gt;
///                 &lt;AdornerDecorator&gt;
///                     &lt;controls:ClientAreaBorder
///                         Background="{TemplateBinding Background}"
///                         BorderBrush="{TemplateBinding BorderBrush}"
///                         BorderThickness="{TemplateBinding BorderThickness}"&gt;
///                         &lt;ContentPresenter x:Name="ContentPresenter" /&gt;
///                     &lt;/controls:ClientAreaBorder&gt;
///                 &lt;/AdornerDecorator&gt;
///             &lt;/ControlTemplate&gt;
///         &lt;/Setter.Value&gt;
///     &lt;/Setter&gt;
/// &lt;/Style&gt;
/// </code>
/// </example>
[DebuggerDisplay("{ToString(),nq}")]
public class ClientAreaBorder : System.Windows.Controls.Border, IThemeControl
{
    /// <summary>The system frame sizes, read once for the process.</summary>
    private static ClientAreaFrameState _frameMetrics;

    /// <summary>Caches the per-instance padded border metrics.</summary>
    private readonly Lazy<Thickness> _paddedBorderThickness;

    /// <summary>The values that change while the instance is in use.</summary>
    private ClientAreaBorderState _state;

    /// <summary>Initializes a new instance of the <see cref="ClientAreaBorder"/> class.</summary>
    public ClientAreaBorder()
    {
        _paddedBorderThickness = new(CreatePaddedBorderThickness);
        ApplicationTheme = ApplicationThemeManager.GetAppTheme();
        ApplicationThemeManager.Changed += OnThemeChanged;
    }

    /// <summary>Gets the cached horizontal and vertical system resize frame widths in device-independent units.</summary>
    /// <remarks>These widths correspond to the Windows resize frame metrics <c>SM_CXFRAME</c> and <c>SM_CYFRAME</c>.</remarks>
    public static Thickness ResizeFrameBorderThickness
    {
        get
        {
            if (_frameMetrics.ResizeFrame is { } known)
            {
                return known;
            }

            var frame = new Thickness(
                SystemParameters.ResizeFrameVerticalBorderWidth,
                SystemParameters.ResizeFrameHorizontalBorderHeight,
                SystemParameters.ResizeFrameVerticalBorderWidth,
                SystemParameters.ResizeFrameHorizontalBorderHeight);
            _frameMetrics = _frameMetrics with { ResizeFrame = frame };
            return frame;
        }
    }

    /// <summary>Gets or sets the application theme used when choosing the fallback window border brush.</summary>
    public ApplicationTheme ApplicationTheme { get; set; } = ApplicationTheme.Unknown;

    /// <summary>Gets the system's extra window frame padding in device-independent units.</summary>
    /// <remarks>This border reads the <c>SM_CXPADDEDBORDER</c> metric and converts it using the display scale.</remarks>
    public Thickness PaddedBorderThickness => _paddedBorderThickness.Value;

    /// <summary>Gets the padding that offsets the non-client frame when the window is maximized.</summary>
    /// <remarks>
    /// The value adds the resize frame and padded border metrics so the maximized window's content can fill the usable screen.
    /// Windows does not report the combined value directly.
    /// </remarks>
    public Thickness WindowChromeNonClientFrameThickness
    {
        get
        {
            if (_frameMetrics.NonClientFrame is { } known)
            {
                return known;
            }

            // Reading the resize frame can change the state, so the value is made before the state is copied.
            var frame = new Thickness(
                ResizeFrameBorderThickness.Left + PaddedBorderThickness.Left,
                ResizeFrameBorderThickness.Top + PaddedBorderThickness.Top,
                ResizeFrameBorderThickness.Right + PaddedBorderThickness.Right,
                ResizeFrameBorderThickness.Bottom + PaddedBorderThickness.Bottom);
            CacheNonClientFrame(frame);
            return frame;
        }
    }

    /// <summary>Chooses the border a window is given before Windows 11, which draws its own.</summary>
    /// <param name="build">The Windows build.</param>
    /// <param name="theme">The theme of the window.</param>
    /// <returns>The border color, or null to leave the window as it is.</returns>
    internal static Color? DefaultWindowBorder(int build, ApplicationTheme theme)
    {
        if (Win32.Utilities.IsWindows11OrNewer(build))
        {
            return null;
        }

        return theme == ApplicationTheme.Light
            ? Color.FromArgb(0xFF, 0x7A, 0x7A, 0x7A)
            : Color.FromArgb(0xFF, 0x3A, 0x3A, 0x3A);
    }

    /// <summary>Draws a one unit border round a window.</summary>
    /// <param name="window">The window, or null when there is none.</param>
    /// <param name="color">The color of the border, or null when the window is to have none.</param>
    /// <returns><see langword="true"/> if the border was drawn.</returns>
    internal static bool ApplyWindowBorder(System.Windows.Window? window, Color? color)
    {
        if (window is null || color is not { } border)
        {
            return false;
        }

        window.BorderThickness = new(1);
        window.BorderBrush = new SolidColorBrush(border);
        return true;
    }

    /// <summary>Gets the window whose border is drawn again when the theme changes.</summary>
    /// <param name="state">The state of the border.</param>
    /// <returns>The window that was given a border, or null if none was.</returns>
    internal static System.Windows.Window? WindowToRefresh(in ClientAreaBorderState state) =>
        state.BorderBrushApplied ? state.OldWindow : null;

    /// <inheritdoc />
    protected override void OnVisualParentChanged(DependencyObject oldParent)
    {
        base.OnVisualParentChanged(oldParent);

        _state.WindowStateChangedSubscription?.Dispose();
        _state.WindowClosingSubscription?.Dispose();

        var newWindow = (System.Windows.Window?)System.Windows.Window.GetWindow(this);

        if (newWindow is not null)
        {
            var windowStateChangedSubscription = EventSignal
                .From<EventHandler, EventArgs>(
                    static handler => handler.Invoke,
                    handler => newWindow.StateChanged += handler,
                    handler => newWindow.StateChanged -= handler)
                .Subscribe(e => OnWindowStateChanged(newWindow, e));
            _state = _state with { WindowStateChangedSubscription = windowStateChangedSubscription };
            var windowClosingSubscription = EventSignal
                .From<CancelEventHandler, CancelEventArgs>(
                    static handler => handler.Invoke,
                    handler => newWindow.Closing += handler,
                    handler => newWindow.Closing -= handler)
                .Subscribe(OnWindowClosing);
            _state = _state with { WindowClosingSubscription = windowClosingSubscription };
        }

        _state = _state with { OldWindow = newWindow };

        ApplyDefaultWindowBorder();
    }

    /// <summary>Keeps the frame thickness for later borders.</summary>
    /// <param name="frame">The thickness read from the system.</param>
    private static void CacheNonClientFrame(Thickness frame) => _frameMetrics = _frameMetrics with { NonClientFrame = frame };

    /// <summary>Creates the padded-border metrics for the current window DPI.</summary>
    /// <returns>The padded-border metrics in device-independent units.</returns>
    private Thickness CreatePaddedBorderThickness()
    {
        var paddedBorder = User32.GetSystemMetrics(User32.SystemMetric.CXPADDEDBORDER);
        var dpi = GetDpi();
        var frameSize = new Size(paddedBorder, paddedBorder);
        var frameSizeInDips = new Size(frameSize.Width / dpi.DpiScaleX, frameSize.Height / dpi.DpiScaleY);
        return new(
            frameSizeInDips.Width,
            frameSizeInDips.Height,
            frameSizeInDips.Width,
            frameSizeInDips.Height);
    }

    /// <summary>Sets a themed one-unit border on the attached window on versions before Windows 11.</summary>
    private void ApplyDefaultWindowBorder()
    {
        var applied = ApplyWindowBorder(_state.OldWindow, DefaultWindowBorder(Win32.Utilities.Build, ApplicationTheme));
        _state = _state with { BorderBrushApplied = _state.BorderBrushApplied || applied };
    }

    /// <summary>Records the new theme and refreshes the fallback brush if the border set it.</summary>
    /// <param name="sender">The source of the theme change.</param>
    /// <param name="args">The new application theme.</param>
    private void OnThemeChanged(object? sender, ThemeChangedEventArgs args)
    {
        ApplicationTheme = args.CurrentApplicationTheme;

        _ = ApplyWindowBorder(WindowToRefresh(_state), DefaultWindowBorder(Win32.Utilities.Build, ApplicationTheme));
    }

    /// <summary>Stops listening for theme changes and window closing when the window starts closing.</summary>
    /// <param name="eventArgs">The close notification. The handler does not inspect whether closing was cancelled.</param>
    private void OnWindowClosing(CancelEventArgs eventArgs)
    {
        _ = eventArgs;

        ApplicationThemeManager.Changed -= OnThemeChanged;
        _state.WindowClosingSubscription!.Dispose();
    }

    /// <summary>Applies frame padding when maximized and clears the padding in other states.</summary>
    /// <param name="window">The attached window whose state controls the padding.</param>
    /// <param name="eventArgs">The state-change notification. The handler reads the state from the window.</param>
    private void OnWindowStateChanged(System.Windows.Window window, EventArgs eventArgs)
    {
        _ = eventArgs;

        Padding = window.WindowState switch
        {
            WindowState.Maximized => WindowChromeNonClientFrameThickness,
            _ => default,
        };
    }

    /// <summary>Reads the display scale for this visual, or the system scale if the visual is not connected.</summary>
    /// <returns>The horizontal and vertical ratios of device pixels to device-independent units.</returns>
    private DpiScale GetDpi()
    {
        if (PresentationSource.FromVisual(this) is { } source)
        {
            return new(
                source.CompositionTarget.TransformToDevice.M11, // Possible null reference
                source.CompositionTarget.TransformToDevice.M22);
        }

        var systemDPi = DpiHelper.GetSystemDpi();

        return new(systemDPi.DpiScaleX, systemDPi.DpiScaleY);
    }
}
