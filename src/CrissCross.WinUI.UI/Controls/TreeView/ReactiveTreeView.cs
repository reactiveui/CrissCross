// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ReactiveUI;
using Splat;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Displays a tree whose root items follow the active view model.</summary>
/// <remarks>Each item shows the view that is registered for its <see cref="ReactiveTreeItem.ViewModel"/>.</remarks>
[DebuggerDisplay("{GetType().Name,nq}, {ViewModel?.Children.Count ?? 0,nq} root items")]
public partial class ReactiveTreeView : Microsoft.UI.Xaml.Controls.TreeView, IReactiveTreeSelection, IViewFor<ReactiveTreeViewModel>
{
    /// <summary>Identifies the <see cref="SelectedItem"/> dependency property.</summary>
    public static new readonly DependencyProperty SelectedItemProperty = DependencyProperty.Register(
        nameof(SelectedItem),
        typeof(ReactiveTreeItem),
        typeof(ReactiveTreeView),
        new(null, static (d, e) =>
        {
            var tree = (ReactiveTreeView)d;
            TreeSelection.Apply(tree, e.OldValue, e.NewValue, ref tree._isPushingSelection);
        }));

    /// <summary>Identifies the <see cref="ViewModel"/> dependency property.</summary>
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
        nameof(ViewModel),
        typeof(ReactiveTreeViewModel),
        typeof(ReactiveTreeView),
        new(null, static (d, e) => ((ReactiveTreeView)d).ItemsSource = (e.NewValue as ReactiveTreeViewModel)?.Children.Items));

    /// <summary>Whether the tree is passing its selection on to the WinUI tree.</summary>
    private bool _isPushingSelection;

    /// <summary>Initializes static members of the <see cref="ReactiveTreeView"/> class.</summary>
    static ReactiveTreeView() =>
        AppLocator.CurrentMutable.Register<IViewFor<ReactiveTreeViewModel>>(static () => new ReactiveTreeView());

    /// <summary>Initializes a new instance of the <see cref="ReactiveTreeView"/> class with an empty view model.</summary>
    public ReactiveTreeView()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(ReactiveTreeView));
        BorderThickness = new(0);
        ViewModel = new();
        SelectionChanged += OnSelectionChanged;

        if (DerivedControlStyles.IsSubclass(GetType(), typeof(ReactiveTreeView)))
        {
            Loading += static (sender, _) => DerivedControlStyles.Apply(sender, typeof(ReactiveTreeView));
        }
    }

    /// <summary>Gets or sets the selected item. A new value selects the item and expands its ancestors.</summary>
    public new ReactiveTreeItem? SelectedItem
    {
        get => (ReactiveTreeItem?)GetValue(SelectedItemProperty);
        set => SetValue(SelectedItemProperty, value);
    }

    /// <summary>Gets or sets the view model for this tree view.</summary>
    public ReactiveTreeViewModel? ViewModel
    {
        get => (ReactiveTreeViewModel?)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    /// <summary>Gets the model available to reactive bindings, or null when none is assigned.</summary>
    public ReactiveTreeViewModel? BindingRoot => ViewModel;

    /// <inheritdoc/>
    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (ReactiveTreeViewModel?)value;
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
