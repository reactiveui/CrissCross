// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Converters;
#else
using CrissCross.WPF.UI.Converters;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Inherited from the Button, adding SymbolRegular.</summary>
/// <remarks>
/// The <see cref="Button"/> class inherits from the base <see cref="System.Windows.Controls.Button"/> class.
/// </remarks>
/// <example>
/// <code lang="xml">
/// &lt;ui:Button
///     Appearance="Primary"
///     Content="WPF button with font icon"
///     Icon="{ui:SymbolIcon Symbol=Fluent24}" /&gt;
/// </code>
/// <code lang="xml">
/// &lt;ui:Button
///     Appearance="Primary"
///     Content="WPF button with font icon"
///     Icon="{ui:FontIcon '&#x1F308;'}" /&gt;
/// </code>
/// </example>
[DebuggerDisplay("{ToString(),nq}")]
public partial class Button : System.Windows.Controls.Button, IStyledButton
{
    /// <summary>Property for <see cref="Icon"/>.</summary>
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
        nameof(Icon),
        typeof(IIconElement),
        typeof(Button),
        IconMetadata());

    /// <summary>Property for <see cref="Appearance"/>.</summary>
    public static readonly DependencyProperty AppearanceProperty = DependencyProperty.Register(
        nameof(Appearance),
        typeof(ControlAppearance),
        typeof(Button),
        new(ControlAppearance.Primary));

    /// <summary>Property for <see cref="MouseOverBackground"/>.</summary>
    public static readonly DependencyProperty MouseOverBackgroundProperty = DependencyProperty.Register(
        nameof(MouseOverBackground),
        typeof(Brush),
        typeof(Button),
        new(Border.BackgroundProperty.DefaultMetadata.DefaultValue));

    /// <summary>Property for <see cref="MouseOverBorderBrush"/>.</summary>
    public static readonly DependencyProperty MouseOverBorderBrushProperty = DependencyProperty.Register(
        nameof(MouseOverBorderBrush),
        typeof(Brush),
        typeof(Button),
        new(Border.BorderBrushProperty.DefaultMetadata.DefaultValue));

    /// <summary>Property for <see cref="PressedForeground"/>.</summary>
    public static readonly DependencyProperty PressedForegroundProperty = DependencyProperty.Register(
        nameof(PressedForeground),
        typeof(Brush),
        typeof(Button),
        PressedForegroundMetadata());

    /// <summary>Property for <see cref="PressedBackground"/>.</summary>
    public static readonly DependencyProperty PressedBackgroundProperty = DependencyProperty.Register(
        nameof(PressedBackground),
        typeof(Brush),
        typeof(Button),
        new(Border.BackgroundProperty.DefaultMetadata.DefaultValue));

    /// <summary>Property for <see cref="PressedBorderBrush"/>.</summary>
    public static readonly DependencyProperty PressedBorderBrushProperty = DependencyProperty.Register(
        nameof(PressedBorderBrush),
        typeof(Brush),
        typeof(Button),
        new(Border.BorderBrushProperty.DefaultMetadata.DefaultValue));

    /// <summary>Property for <see cref="CornerRadius"/>.</summary>
    public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.Register(
        nameof(CornerRadius),
        typeof(CornerRadius),
        typeof(Button),
        CornerRadiusMetadata());

    /// <summary>Gets or sets a value that represents the degree to which the corners of a Border are rounded.</summary>
    public CornerRadius CornerRadius
    {
        get => (CornerRadius)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, (object)value);
    }

    /// <summary>The icon, with an icon source turned into its element.</summary>
    /// <returns>New metadata.</returns>
    internal static PropertyMetadata IconMetadata() =>
        new(null, null, IconSourceElementConverter.ConvertToIconElement);

    /// <summary>The pressed foreground, which children inherit.</summary>
    /// <returns>New metadata.</returns>
    internal static FrameworkPropertyMetadata PressedForegroundMetadata() =>
        new(SystemColors.ControlTextBrush, FrameworkPropertyMetadataOptions.Inherits);

    /// <summary>The corner radius, which changes the layout.</summary>
    /// <returns>New metadata.</returns>
    internal static FrameworkPropertyMetadata CornerRadiusMetadata() =>
        new(default(CornerRadius), FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender);
}
