// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The column view behaviour of an <see cref="IColumnViewList"/>.</summary>
internal static class ListViewOperations
{
    /// <summary>Applies the grid view template while the column view is shown, and the style template otherwise.</summary>
    /// <param name="control">The list or item.</param>
    /// <param name="state">How the items are shown.</param>
    /// <param name="gridViewTemplate">The template of the column view.</param>
    internal static void ApplyViewTemplate(Control control, ListViewViewState state, ControlTemplate? gridViewTemplate)
    {
        if (state == ListViewViewState.GridView && gridViewTemplate is not null)
        {
            control.Template = gridViewTemplate;
            return;
        }

        control.ClearValue(Control.TemplateProperty);
    }

    /// <summary>Gets how a list with a view shows its items.</summary>
    /// <param name="view">The view, or <see langword="null"/>.</param>
    /// <returns>The view state.</returns>
    internal static ListViewViewState GetViewState(object? view) =>
        view is null ? ListViewViewState.Default : ListViewViewState.GridView;

    /// <summary>Gives the container of an item the view of its list.</summary>
    /// <param name="container">The container.</param>
    /// <param name="view">The view of the list.</param>
    /// <param name="state">How the list shows its items.</param>
    internal static void UpdateContainer(DependencyObject container, GridView? view, ListViewViewState state)
    {
        if (container is not ListViewItem item)
        {
            return;
        }

        item.View = view;
        item.ViewState = state;
    }

    /// <summary>Gives every container in the items panel the view of its list.</summary>
    /// <param name="panel">The items panel, or <see langword="null"/> before the template is applied.</param>
    /// <param name="view">The view of the list.</param>
    /// <param name="state">How the list shows its items.</param>
    internal static void UpdateContainers(Panel? panel, GridView? view, ListViewViewState state)
    {
        if (panel is null)
        {
            return;
        }

        foreach (var container in panel.Children)
        {
            UpdateContainer(container, view, state);
        }
    }

    /// <summary>Follows the scroll viewer and the header row of a template.</summary>
    /// <param name="viewer">The scroll viewer of the template.</param>
    /// <param name="headerRow">The header row of the template.</param>
    /// <param name="headerClick">Handles a click on a column header.</param>
    /// <param name="offsetChanged">Handles horizontal scrolling.</param>
    /// <returns>The attached parts.</returns>
    internal static ListViewState Attach(
        ScrollViewer? viewer,
        GridViewHeaderRowPresenter? headerRow,
        EventHandler<RoutedEventArgs> headerClick,
        DependencyPropertyChangedCallback offsetChanged)
    {
        headerRow?.HeaderClick += headerClick;
        var token = viewer?.RegisterPropertyChangedCallback(ScrollViewer.HorizontalOffsetProperty, offsetChanged) ?? 0;
        return new() { ScrollViewer = viewer, HeaderRow = headerRow, OffsetToken = token };
    }

    /// <summary>Stops following the parts of a template.</summary>
    /// <param name="state">The attached parts.</param>
    /// <param name="headerClick">The handler given to <see cref="Attach"/>.</param>
    /// <returns>The state without parts.</returns>
    internal static ListViewState Detach(ListViewState state, EventHandler<RoutedEventArgs> headerClick)
    {
        state.HeaderRow?.HeaderClick -= headerClick;
        state.ScrollViewer?.UnregisterPropertyChangedCallback(ScrollViewer.HorizontalOffsetProperty, state.OffsetToken);
        return default;
    }

    /// <summary>Gives the header row the view and the scroll position.</summary>
    /// <param name="state">The attached parts.</param>
    /// <param name="view">The view of the list.</param>
    internal static void UpdateHeaderRow(ListViewState state, GridView? view)
    {
        if (state.HeaderRow is not { } headerRow)
        {
            return;
        }

        headerRow.View = view;
        headerRow.HorizontalOffset = state.ScrollViewer?.HorizontalOffset ?? 0D;
    }
}
