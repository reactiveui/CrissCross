// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Scrolls its content and passes the wheel to the parent when the content cannot use it.</summary>
[TemplatePart(Name = PartScrollViewer, Type = typeof(ScrollViewer))]
[TemplatePart(Name = PartContent, Type = typeof(UIElement))]
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
public partial class PassiveScrollViewer : ContentControl, IPassiveScrollHost
{
    /// <summary>Property for <see cref="IsScrollSpillEnabled"/>.</summary>
    public static readonly DependencyProperty IsScrollSpillEnabledProperty = DependencyProperty.Register(
        nameof(IsScrollSpillEnabled),
        typeof(bool),
        typeof(PassiveScrollViewer),
        new(true, static (d, _) => PassiveScrolling.Apply((PassiveScrollViewer)d)));

    /// <summary>Property for <see cref="VerticalScrollBarVisibility"/>.</summary>
    public static readonly DependencyProperty VerticalScrollBarVisibilityProperty = DependencyProperty.Register(
        nameof(VerticalScrollBarVisibility),
        typeof(ScrollBarVisibility),
        typeof(PassiveScrollViewer),
        new(ScrollBarVisibility.Visible, static (d, _) => PassiveScrolling.Apply((PassiveScrollViewer)d)));

    /// <summary>Property for <see cref="HorizontalScrollBarVisibility"/>.</summary>
    public static readonly DependencyProperty HorizontalScrollBarVisibilityProperty = DependencyProperty.Register(
        nameof(HorizontalScrollBarVisibility),
        typeof(ScrollBarVisibility),
        typeof(PassiveScrollViewer),
        new(ScrollBarVisibility.Disabled, static (d, _) => PassiveScrolling.Apply((PassiveScrollViewer)d)));

    /// <summary>Property for <see cref="VerticalScrollMode"/>.</summary>
    public static readonly DependencyProperty VerticalScrollModeProperty = DependencyProperty.Register(
        nameof(VerticalScrollMode),
        typeof(ScrollMode),
        typeof(PassiveScrollViewer),
        new(ScrollMode.Auto, static (d, _) => PassiveScrolling.Apply((PassiveScrollViewer)d)));

    /// <summary>Property for <see cref="HorizontalScrollMode"/>.</summary>
    public static readonly DependencyProperty HorizontalScrollModeProperty = DependencyProperty.Register(
        nameof(HorizontalScrollMode),
        typeof(ScrollMode),
        typeof(PassiveScrollViewer),
        new(ScrollMode.Auto, static (d, _) => PassiveScrolling.Apply((PassiveScrollViewer)d)));

    /// <summary>Property for <see cref="ComputedVerticalScrollBarVisibility"/>.</summary>
    public static readonly DependencyProperty ComputedVerticalScrollBarVisibilityProperty = DependencyProperty.Register(
        nameof(ComputedVerticalScrollBarVisibility),
        typeof(Visibility),
        typeof(PassiveScrollViewer),
        new(Visibility.Collapsed));

    /// <summary>Property for <see cref="ComputedHorizontalScrollBarVisibility"/>.</summary>
    public static readonly DependencyProperty ComputedHorizontalScrollBarVisibilityProperty = DependencyProperty.Register(
        nameof(ComputedHorizontalScrollBarVisibility),
        typeof(Visibility),
        typeof(PassiveScrollViewer),
        new(Visibility.Collapsed));

    /// <summary>The name of the scroll viewer in the template.</summary>
    private const string PartScrollViewer = "PART_ScrollViewer";

    /// <summary>The name of the content in the template.</summary>
    private const string PartContent = "PART_Content";

    /// <summary>The template parts, handlers and last metrics.</summary>
    private PassiveScrollViewerState _scrolling;

    /// <summary>Initializes a new instance of the <see cref="PassiveScrollViewer"/> class.</summary>
    public PassiveScrollViewer()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(PassiveScrollViewer));
        _scrolling = PassiveScrolling.CreateState(this);
    }

    /// <inheritdoc/>
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        PassiveScrolling.Attach(this, GetTemplateChild(PartScrollViewer) as ScrollViewer, GetTemplateChild(PartContent) as UIElement);
    }

    /// <summary>Raises <see cref="ScrollChanged"/>.</summary>
    /// <param name="e">The event data.</param>
    protected virtual void OnScrollChanged(ScrollChangedEventArgs e) => ScrollChanged?.Invoke(this, e);

    /// <inheritdoc/>
    void IPassiveScrollHost.SetComputedScrollBarVisibility(Visibility vertical, Visibility horizontal)
    {
        ComputedVerticalScrollBarVisibility = vertical;
        ComputedHorizontalScrollBarVisibility = horizontal;
    }

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    void IPassiveScrollHost.RaiseScrollChanged(ScrollChangedEventArgs e) => OnScrollChanged(e);
}
