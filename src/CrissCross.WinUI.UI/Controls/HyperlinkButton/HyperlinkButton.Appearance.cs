// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <content>The appearance and icon members.</content>
public partial class HyperlinkButton : IAppearanceControl, IIconControl
{
    /// <summary>Property for <see cref="Icon"/>.</summary>
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
        nameof(Icon),
        typeof(IconElement),
        typeof(HyperlinkButton),
        new(null, static (d, _) => ((HyperlinkButton)d).UpdateIconState()));

    /// <summary>Property for <see cref="Appearance"/>.</summary>
    public static readonly DependencyProperty AppearanceProperty = DependencyProperty.Register(
        nameof(Appearance),
        typeof(ControlAppearance),
        typeof(HyperlinkButton),
        new(ControlAppearance.Secondary, static (d, e) => ((HyperlinkButton)d).GetBrushes().Apply((ControlAppearance)e.NewValue)));

    /// <summary>Property for <see cref="MouseOverBackground"/>.</summary>
    public static readonly DependencyProperty MouseOverBackgroundProperty = DependencyProperty.Register(
        nameof(MouseOverBackground),
        typeof(Brush),
        typeof(HyperlinkButton),
        new(null));

    /// <summary>Property for <see cref="MouseOverBorderBrush"/>.</summary>
    public static readonly DependencyProperty MouseOverBorderBrushProperty = DependencyProperty.Register(
        nameof(MouseOverBorderBrush),
        typeof(Brush),
        typeof(HyperlinkButton),
        new(null));

    /// <summary>Property for <see cref="PressedForeground"/>.</summary>
    public static readonly DependencyProperty PressedForegroundProperty = DependencyProperty.Register(
        nameof(PressedForeground),
        typeof(Brush),
        typeof(HyperlinkButton),
        new(null));

    /// <summary>Property for <see cref="PressedBackground"/>.</summary>
    public static readonly DependencyProperty PressedBackgroundProperty = DependencyProperty.Register(
        nameof(PressedBackground),
        typeof(Brush),
        typeof(HyperlinkButton),
        new(null));

    /// <summary>Property for <see cref="PressedBorderBrush"/>.</summary>
    public static readonly DependencyProperty PressedBorderBrushProperty = DependencyProperty.Register(
        nameof(PressedBorderBrush),
        typeof(Brush),
        typeof(HyperlinkButton),
        new(null));

    /// <summary>The brushes of the appearance, once one is needed.</summary>
    private AppearanceBrushes? _brushes;

    /// <summary>Gets or sets the icon shown beside the content.</summary>
    [Bindable(true)]
    [Category("Appearance")]
    public IconElement? Icon
    {
        get => (IconElement?)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Gets or sets the appearance.</summary>
    [Bindable(true)]
    [Category("Appearance")]
    public ControlAppearance Appearance
    {
        get => (ControlAppearance)GetValue(AppearanceProperty);
        set => SetValue(AppearanceProperty, value);
    }

    /// <summary>Gets or sets the background while the pointer is over the button.</summary>
    [Bindable(true)]
    [Category("Appearance")]
    public Brush MouseOverBackground
    {
        get => (Brush)GetValue(MouseOverBackgroundProperty);
        set => SetValue(MouseOverBackgroundProperty, value);
    }

    /// <summary>Gets or sets the border while the pointer is over the button.</summary>
    [Bindable(true)]
    [Category("Appearance")]
    public Brush MouseOverBorderBrush
    {
        get => (Brush)GetValue(MouseOverBorderBrushProperty);
        set => SetValue(MouseOverBorderBrushProperty, value);
    }

    /// <summary>Gets or sets the foreground while the button is pressed.</summary>
    [Bindable(true)]
    [Category("Appearance")]
    public Brush PressedForeground
    {
        get => (Brush)GetValue(PressedForegroundProperty);
        set => SetValue(PressedForegroundProperty, value);
    }

    /// <summary>Gets or sets the background while the button is pressed.</summary>
    [Bindable(true)]
    [Category("Appearance")]
    public Brush PressedBackground
    {
        get => (Brush)GetValue(PressedBackgroundProperty);
        set => SetValue(PressedBackgroundProperty, value);
    }

    /// <summary>Gets or sets the border while the button is pressed.</summary>
    [Bindable(true)]
    [Category("Appearance")]
    public Brush PressedBorderBrush
    {
        get => (Brush)GetValue(PressedBorderBrushProperty);
        set => SetValue(PressedBorderBrushProperty, value);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        UpdateIconState();
    }

    /// <inheritdoc />
    protected override void OnContentChanged(object oldContent, object newContent)
    {
        base.OnContentChanged(oldContent, newContent);
        UpdateIconState();
    }

    /// <summary>Gets the brushes that follow the appearance.</summary>
    /// <returns>The brushes.</returns>
    private AppearanceBrushes GetBrushes() => _brushes ??= ButtonAppearance.CreateBrushes(
        this,
        new(MouseOverBackgroundProperty, PressedBackgroundProperty, PressedForegroundProperty, PressedBorderBrushProperty));

    /// <summary>Shows the icon and content arrangement.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void UpdateIconState() => IconStates.Update(this, Icon, Content);
}
