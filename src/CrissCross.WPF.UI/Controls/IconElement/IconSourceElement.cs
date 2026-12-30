// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Markup;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Represents an icon that uses an IconSource as its content.</summary>
[ContentProperty(nameof(IconSource))]
[DebuggerDisplay("{ToString(),nq}")]
public class IconSourceElement : FrameworkElement, IIconElement
{
    /// <summary>Property for <see cref="Foreground"/>.</summary>
    public static readonly DependencyProperty ForegroundProperty = System.Windows.Documents.TextElement.ForegroundProperty.AddOwner(
        typeof(IconSourceElement),
        IconElements.ForegroundMetadata(static (d, args) => ((IconSourceElement)d).OnForegroundChanged(args)));

    /// <summary>Identifies the <see cref="IconSource"/> dependency property.</summary>
    public static readonly DependencyProperty IconSourceProperty = DependencyProperty.Register(
        nameof(IconSource),
        typeof(IIconSource),
        typeof(IconSourceElement),
        new FrameworkPropertyMetadata(null));

    /// <summary>The single child of the icon.</summary>
    private IconElementState _layout;

    /// <summary>Initializes static members of the <see cref="IconSourceElement"/> class.</summary>
    static IconSourceElement() => IconElements.RemoveFromTabOrder(typeof(IconSourceElement));

    /// <summary>Gets or sets the brush that colors the icon.</summary>
    [System.ComponentModel.Bindable(true)]
    [System.ComponentModel.Category("Appearance")]
    public Brush Foreground
    {
        get => (Brush)GetValue(ForegroundProperty);
        set => SetValue(ForegroundProperty, value);
    }

    /// <summary>Gets or sets <see cref="IconSource"/>.</summary>
    public IIconSource? IconSource
    {
        get => (IIconSource?)GetValue(IconSourceProperty);
        set => SetValue(IconSourceProperty, value);
    }

    /// <inheritdoc />
    protected override int VisualChildrenCount => 1;

    /// <summary>Creates the icon element.</summary>
    /// <returns>An IconElement.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IIconElement? CreateIconElement() => IconSource?.CreateIconElement();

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

    /// <summary>Initializes the children.</summary>
    /// <returns>A UIElement.</returns>
    /// <exception cref="System.InvalidOperationException">Use {nameof(CreateIconElement)}.</exception>
    protected virtual UIElement InitializeChildren()
    {
        // TODO: Come up with an elegant solution
        throw new InvalidOperationException($"Use {nameof(CreateIconElement)}");
    }

    /// <summary>Runs when the foreground changes.</summary>
    /// <param name="args">The change.</param>
    protected virtual void OnForegroundChanged(DependencyPropertyChangedEventArgs args)
    {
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
