// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>The reactive selection and containers, shared with the CrissCross TreeView.</content>
public partial class ReactiveTreeView : System.Windows.Controls.TreeView, IReactiveTreeSelection
{
    /// <summary>Property for <see cref="SelectedItem"/>.</summary>
    public static new readonly DependencyProperty SelectedItemProperty = TreeView.SelectedItemProperty.AddOwner(typeof(ReactiveTreeView));

    /// <summary>Gets or sets the selected item.</summary>
    public new ReactiveTreeItem? SelectedItem
    {
        get => (ReactiveTreeItem?)GetValue(SelectedItemProperty);
        set => SetValue(SelectedItemProperty, value);
    }

    /// <inheritdoc />
    protected override DependencyObject GetContainerForItemOverride() => new TreeViewItem();

    /// <inheritdoc />
    protected override bool IsItemItsOwnContainerOverride(object item) => item is TreeViewItem;

    /// <inheritdoc />
    protected override void OnSelectedItemChanged(RoutedPropertyChangedEventArgs<object> e)
    {
        ArgumentExceptionHelper.ThrowIfNull(e);
        base.OnSelectedItemChanged(e);
        SetCurrentValue(SelectedItemProperty, e.NewValue as ReactiveTreeItem);
    }
}
