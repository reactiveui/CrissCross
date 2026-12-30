// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif
using ReactiveUI.SourceGenerators;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Describes a navigation item that opens a view or toggles the expanded state of its group.</summary>
[DebuggerDisplay("NavigationModel: {Name}")]
[WinRT.GeneratedBindableCustomProperty]
public partial class NavigationModel
{
    /// <summary>Maps selection changes to the selection indicator's visibility.</summary>
    /// <returns>A stream that shows the indicator for a selected item and collapses it otherwise.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IObservable<Visibility> ObserveIsSelectedVisible() =>
        this.WhenAnyValue(static x => x.IsSelected).Select(static x => x ? Visibility.Visible : Visibility.Collapsed);

    /// <summary>Navigates then marks the destination selected. An expander with no destination toggles each item instead.</summary>
    private void Navigate()
    {
        if (_viewModel is null)
        {
            if (IsExpander)
            {
                foreach (var item in _navigationModels)
                {
                    item.IsExpanded = !item.IsExpanded;
                }
            }

            return;
        }

        foreach (var item in _navigationModels)
        {
            item.IsSelected = false;
        }

        if (_navigationService is BreadcrumbBar breadcrumbBar)
        {
            breadcrumbBar.NavigateTo(_viewModel, null, Parameter, Name);
        }
        else
        {
            var navigationParameter = Parameter;
            _navigationService.NavigateToView(
                _viewModel,
                new() { HostName = NavigationHost, Parameter = navigationParameter });
        }

        IsSelected = true;
    }
}
