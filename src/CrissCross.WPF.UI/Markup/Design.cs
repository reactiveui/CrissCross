// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Markup;
#else
namespace CrissCross.WPF.UI.Markup;
#endif

/// <summary>Applies design-time brushes in the XAML designer without changing the runtime appearance.</summary>
public static class Design
{
    /// <summary>The process name prefix used to detect Visual Studio.</summary>
    private const string DesignProcessName = "devenv";

    /// <summary>The values that change after start up.</summary>
    private static DesignState _state;

    /// <summary>Gets the attached property that holds a design-time background brush.</summary>
    public static DependencyProperty BackgroundProperty { get; } =
        DependencyProperty.RegisterAttached(
            "Background",
            typeof(Brush),
            typeof(Design),
            new(OnBackgroundPropertyChanged));

    /// <summary>Gets the attached property that holds a design-time foreground brush.</summary>
    public static DependencyProperty ForegroundProperty { get; } =
        DependencyProperty.RegisterAttached(
            "Foreground",
            typeof(Brush),
            typeof(Design),
            new(OnForegroundPropertyChanged));

    /// <summary>Gets a value indicating whether WPF reports design mode or the process name identifies Visual Studio.</summary>
    private static bool InDesignMode
    {
        get
        {
            if (_state.InDesignMode.HasValue)
            {
                return _state.InDesignMode.Value;
            }

            var inDesignMode = IsDesignerHost(
                (bool)DependencyPropertyDescriptor
                    .FromProperty(DesignerProperties.IsInDesignModeProperty, typeof(FrameworkElement))
                    .Metadata.DefaultValue,
                Process.GetCurrentProcess().ProcessName);

            _state = _state with { InDesignMode = inDesignMode };
            return inDesignMode;
        }
    }

    /// <summary>Gets the design-time background brush.</summary>
    /// <param name="dependencyObject">The object whose attached brush to read.</param>
    /// <returns>The attached brush, or <see langword="null"/> if none is set.</returns>
    public static Brush? GetBackground(DependencyObject dependencyObject) =>
        dependencyObject?.GetValue(BackgroundProperty) as Brush;

    /// <summary>Sets the background brush to apply in the XAML designer.</summary>
    /// <param name="dependencyObject">The object on which to set the attached brush.</param>
    /// <param name="value">The brush to apply, or <see langword="null"/> for no brush.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void SetBackground(DependencyObject dependencyObject, Brush? value) =>
        dependencyObject?.SetValue(BackgroundProperty, value);

    /// <summary>Gets the design-time foreground brush.</summary>
    /// <param name="dependencyObject">The object whose attached brush to read.</param>
    /// <returns>The attached brush, or <see langword="null"/> if none is set.</returns>
    public static Brush? GetForeground(DependencyObject dependencyObject) =>
        dependencyObject?.GetValue(ForegroundProperty) as Brush;

    /// <summary>Sets the foreground brush to apply in the XAML designer.</summary>
    /// <param name="dependencyObject">The object on which to set the attached brush.</param>
    /// <param name="value">The brush to apply, or <see langword="null"/> for no brush.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void SetForeground(DependencyObject dependencyObject, Brush? value) =>
        dependencyObject?.SetValue(ForegroundProperty, value);

    /// <summary>Decides whether the process is a designer.</summary>
    /// <param name="designModeDefault">What WPF reports as the default of its design mode property.</param>
    /// <param name="processName">The name of the process.</param>
    /// <returns>True when WPF reports design mode or the name is that of the Visual Studio designer.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsDesignerHost(bool designModeDefault, string processName) =>
        designModeDefault || processName.StartsWith(DesignProcessName, System.StringComparison.Ordinal);

    /// <summary>Copies an attached brush to the element's own property while designing.</summary>
    /// <param name="d">The element.</param>
    /// <param name="property">The name of the property.</param>
    /// <param name="value">The brush.</param>
    /// <param name="designing">Whether a designer is showing the element.</param>
    internal static void Mirror(DependencyObject? d, string property, object? value, bool designing)
    {
        if (!designing || d is null)
        {
            return;
        }

        if (KnownProperty(d, property) is { } known)
        {
            d.SetValue(known, value);
            return;
        }

        // Other types can have a property of this name too.
        (d as IDesignBrushTarget)?.ApplyDesignBrush(property, value as Brush);
    }

    /// <summary>Finds the brush property of the WPF types that have one.</summary>
    /// <param name="d">The element.</param>
    /// <param name="property">The name of the property, "Background" or "Foreground".</param>
    /// <returns>The dependency property, or <see langword="null"/> for other types.</returns>
    internal static DependencyProperty? KnownProperty(DependencyObject d, string property) =>
        property switch
        {
            "Background" => d switch
            {
                System.Windows.Controls.Control => System.Windows.Controls.Control.BackgroundProperty,
                System.Windows.Controls.Panel => System.Windows.Controls.Panel.BackgroundProperty,
                System.Windows.Controls.Border => System.Windows.Controls.Border.BackgroundProperty,
                System.Windows.Controls.TextBlock => System.Windows.Controls.TextBlock.BackgroundProperty,
                System.Windows.Documents.TextElement => System.Windows.Documents.TextElement.BackgroundProperty,
                _ => null,
            },
            "Foreground" => d switch
            {
                System.Windows.Controls.Control => System.Windows.Controls.Control.ForegroundProperty,
                System.Windows.Controls.TextBlock => System.Windows.Controls.TextBlock.ForegroundProperty,
                System.Windows.Documents.TextElement => System.Windows.Documents.TextElement.ForegroundProperty,
                _ => null,
            },
            _ => null,
        };

    /// <summary>Copies the attached brush to the object's background property in design mode.</summary>
    /// <param name="d">The object whose attached background changed.</param>
    /// <param name="e">The change that supplies the new brush.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnBackgroundPropertyChanged(DependencyObject? d, DependencyPropertyChangedEventArgs e) =>
        Mirror(d, "Background", e.NewValue, InDesignMode);

    /// <summary>Copies the attached brush to the object's foreground property in design mode.</summary>
    /// <param name="d">The object whose attached foreground changed.</param>
    /// <param name="e">The change that supplies the new brush.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnForegroundPropertyChanged(DependencyObject? d, DependencyPropertyChangedEventArgs e) =>
        Mirror(d, "Foreground", e.NewValue, InDesignMode);
}
