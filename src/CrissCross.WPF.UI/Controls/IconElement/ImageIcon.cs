// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Draws an icon from an image source.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public class ImageIcon : FrameworkElement, IIconElement
{
    /// <summary>Property for <see cref="Foreground"/>.</summary>
    public static readonly DependencyProperty ForegroundProperty = System.Windows.Documents.TextElement.ForegroundProperty.AddOwner(
        typeof(ImageIcon),
        IconElements.ForegroundMetadata(static (d, args) => ((ImageIcon)d).OnForegroundChanged(args)));

    /// <summary>Property for <see cref="Source"/>.</summary>
    public static readonly DependencyProperty SourceProperty = DependencyProperty.Register(
        nameof(Source),
        typeof(ImageSource),
        typeof(ImageIcon),
        new FrameworkPropertyMetadata(
            null,
            FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender,
            OnSourcePropertyChanged));

    /// <summary>The single child of the icon.</summary>
    private IconElementState _layout;

    /// <summary>The values that change while the instance is in use.</summary>
    private ImageIconState _state;

    /// <summary>Initializes static members of the <see cref="ImageIcon"/> class.</summary>
    static ImageIcon() => IconElements.RemoveFromTabOrder(typeof(ImageIcon));

    /// <summary>Gets or sets the brush that colors the icon.</summary>
    [System.ComponentModel.Bindable(true)]
    [System.ComponentModel.Category("Appearance")]
    public Brush Foreground
    {
        get => (Brush)GetValue(ForegroundProperty);
        set => SetValue(ForegroundProperty, value);
    }

    /// <summary>Gets or sets the image drawn inside the icon, or null for an empty icon.</summary>
    public ImageSource? Source
    {
        get => (ImageSource)GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    /// <inheritdoc />
    protected override int VisualChildrenCount => 1;

    /// <summary>Gets or sets the child that draws the source. It is null before the child is created.</summary>
    protected System.Windows.Controls.Image? Image
    {
        get => _state.Image;
        set => _state = _state with { Image = value };
    }

    /// <inheritdoc />
    protected override Visual GetVisualChild(int index)
    {
        IconElements.RequireFirstChild(index);
        return EnsureLayoutRoot();
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize) => IconElements.Measure(EnsureLayoutRoot(), availableSize);

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize) => IconElements.Arrange(EnsureLayoutRoot(), finalSize);

    /// <summary>Creates the image child and configures it to fill the bounds without stretching out of proportion.</summary>
    /// <returns>The WPF image that renders the icon's source.</returns>
    protected virtual UIElement InitializeChildren()
    {
        var image = new System.Windows.Controls.Image { Source = Source, Stretch = Stretch.UniformToFill };
        _state = _state with { Image = image };

        return image;
    }

    /// <summary>Runs when the foreground changes.</summary>
    /// <param name="args">The change.</param>
    protected virtual void OnForegroundChanged(DependencyPropertyChangedEventArgs args)
    {
    }

    /// <summary>Updates the image source when the icon's image child exists.</summary>
    /// <param name="d">The icon whose source changed.</param>
    /// <param name="e">The change data that supplies the new source.</param>
    private static void OnSourcePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var self = (ImageIcon)d;
        if (self._state.Image is null)
        {
            return;
        }

        self._state.Image.Source = (ImageSource)e.NewValue;
    }

    /// <summary>Creates the single child the first time it is needed.</summary>
    /// <returns>The layout root.</returns>
    private Grid EnsureLayoutRoot()
    {
        if (_layout.LayoutRoot is { } existing)
        {
            return existing;
        }

        var root = IconElements.CreateLayoutRoot(InitializeChildren());
        _layout = _layout with { LayoutRoot = root };
        AddVisualChild(root);
        return root;
    }
}
