// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Tests;
#else
namespace CrissCross.WPF.Tests;
#endif

/// <summary>A routed view model that records the parameters navigation hands it.</summary>
internal sealed class TestViewModel : RxObject
{
    /// <summary>Gets the parameter of each navigation to this view model, in order.</summary>
    public List<object?> Arrivals { get; } = [];

    /// <summary>Gets the parameter of each navigation away from this view model, in order.</summary>
    public List<object?> Departures { get; } = [];

    /// <inheritdoc/>
    public override void WhenNavigatedTo(IViewModelNavigationEventArgs e, CompositeDisposable disposables) =>
        Arrivals.Add(e.NavigationParameter);

    /// <inheritdoc/>
    public override void WhenNavigatedFrom(IViewModelNavigationEventArgs e) => Departures.Add(e.NavigationParameter);
}
