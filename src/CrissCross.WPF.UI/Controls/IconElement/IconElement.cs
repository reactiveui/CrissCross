// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Provides shared layout and foreground handling for WPF icons.</summary>
[System.Diagnostics.DebuggerDisplay("IconElement: {Foreground}")]
public abstract class IconElement : FrameworkElement, IIconElement
{
    /// <summary>Property for <see cref="Foreground"/>.</summary>
    public static readonly DependencyProperty ForegroundProperty = System.Windows.Documents.TextElement.ForegroundProperty.AddOwner(
        typeof(IconElement),
        IconElements.ForegroundMetadata(static (d, args) => ((IconElement)d).OnForegroundChanged(args)));

    /// <summary>The single child of the icon.</summary>
    private IconElementState _layout;

    /// <summary>Initializes static members of the <see cref="IconElement"/> class.</summary>
    static IconElement() => IconElements.RemoveFromTabOrder(typeof(IconElement));

    /// <summary>Gets or sets the brush that colors the icon.</summary>
    [System.ComponentModel.Bindable(true)]
    [System.ComponentModel.Category("Appearance")]
    public Brush Foreground
    {
        get => (Brush)GetValue(ForegroundProperty);
        set => SetValue(ForegroundProperty, value);
    }

    /// <inheritdoc />
    protected override int VisualChildrenCount => 1;

    /// <summary>Turns an icon source element into its icon, and rejects anything that is not an icon.</summary>
    /// <param name="o">The object whose property is set.</param>
    /// <param name="baseValue">The value set.</param>
    /// <returns>The icon, or <see langword="null"/>.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static object? Coerce(DependencyObject o, object? baseValue) => IconElements.Coerce(o, baseValue);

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

    /// <summary>Creates what the icon draws.</summary>
    /// <returns>The element.</returns>
    protected abstract UIElement InitializeChildren();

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
