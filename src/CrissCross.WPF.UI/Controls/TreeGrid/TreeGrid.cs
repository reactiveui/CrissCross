// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Provides a WPF selector with configurable headers for a tree grid.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public class TreeGrid : System.Windows.Controls.Primitives.Selector
{
    /// <summary>Property for <see cref="Headers"/>.</summary>
    public static readonly DependencyProperty HeadersProperty = DependencyProperty.Register(
        nameof(Headers),
        typeof(ObservableCollection<TreeGridHeader>),
        typeof(TreeGrid),
        new(null, OnHeadersChanged));

    /// <summary>Set once construction has given the grid its own header collection.</summary>
    private readonly bool _constructed;

    /// <summary>Initializes a new instance of the <see cref="TreeGrid"/> class with its own header collection.</summary>
    public TreeGrid()
    {
        SetCurrentValue(HeadersProperty, new ObservableCollection<TreeGridHeader>());
        _constructed = true;
    }

    /// <summary>Gets or sets the collection of headers for the grid.</summary>
    [Bindable(true)]
    public ObservableCollection<TreeGridHeader> Headers
    {
        get => (GetValue(HeadersProperty) as ObservableCollection<TreeGridHeader>)!;
        set => SetValue(HeadersProperty, value);
    }

    /// <summary>Lets a derived grid respond when the header collection is replaced.</summary>
    protected virtual void OnHeadersChanged() { }

    /// <summary>Provides a hook for a derived grid to respond to content changes.</summary>
    protected virtual void OnContentChanged() { }

    /// <summary>Notifies the grid that its header collection has changed.</summary>
    /// <param name="d">The object whose header collection changed.</param>
    /// <param name="_">Unused event arguments required by the dependency property callback.</param>
    private static void OnHeadersChanged(DependencyObject d, DependencyPropertyChangedEventArgs _)
    {
        if (d is not TreeGrid { _constructed: true } treeGrid)
        {
            return;
        }

        treeGrid.OnHeadersChanged();
    }
}
