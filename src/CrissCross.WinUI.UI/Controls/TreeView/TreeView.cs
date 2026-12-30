// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows a hierarchy of items and reports the selected <see cref="ReactiveTreeItem"/>.</summary>
[DebuggerDisplay("{GetType().Name,nq}, {SelectedItem,nq}")]
public partial class TreeView : Microsoft.UI.Xaml.Controls.TreeView, IReactiveTreeSelection
{
    /// <summary>Identifies the <see cref="SelectedItem"/> dependency property.</summary>
    public static new readonly DependencyProperty SelectedItemProperty = DependencyProperty.Register(
        nameof(SelectedItem),
        typeof(ReactiveTreeItem),
        typeof(TreeView),
        new(null, OnSelectedItemPropertyChanged));

    /// <summary>Whether the tree is passing its selection on to the WinUI tree.</summary>
    private bool _isPushingSelection;

    /// <summary>Initializes a new instance of the <see cref="TreeView"/> class.</summary>
    public TreeView()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(TreeView));
        SelectionChanged += OnSelectionChanged;

        if (DerivedControlStyles.IsSubclass(GetType(), typeof(TreeView)))
        {
            Loading += static (sender, _) => DerivedControlStyles.Apply(sender, typeof(TreeView));
        }
    }

    /// <summary>Gets or sets the currently selected item in the tree.</summary>
    /// <remarks>
    /// If no item is selected, the property value is <see langword="null"/>. A new value selects the item and expands
    /// its ancestors.
    /// </remarks>
    public new ReactiveTreeItem? SelectedItem
    {
        get => (ReactiveTreeItem?)GetValue(SelectedItemProperty);
        set => SetValue(SelectedItemProperty, value);
    }

    /// <summary>Selects the new item in the tree and updates the state of both items.</summary>
    /// <param name="d">The tree whose selection changed.</param>
    /// <param name="e">The old and new items.</param>
    private static void OnSelectedItemPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var tree = (TreeView)d;

        // The WinUI tree clears its selection before it selects the new item, and reports the empty selection as a change.
        TreeSelection.Apply(tree, e.OldValue, e.NewValue, ref tree._isPushingSelection);
    }

    /// <summary>Takes over the item that the user selected.</summary>
    /// <param name="sender">The tree.</param>
    /// <param name="args">The added and removed items.</param>
    private void OnSelectionChanged(
        Microsoft.UI.Xaml.Controls.TreeView sender,
        Microsoft.UI.Xaml.Controls.TreeViewSelectionChangedEventArgs args)
    {
        if (_isPushingSelection)
        {
            return;
        }

        SelectedItem = sender.SelectedItem as ReactiveTreeItem;
    }
}
