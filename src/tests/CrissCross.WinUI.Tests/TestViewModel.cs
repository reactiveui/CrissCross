// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>Records lifecycle information for navigation checks.</summary>
internal sealed class TestViewModel : RxObject
{
    /// <summary>Gets or sets a value indicating whether the next request is rejected.</summary>
    public bool CancelNavigation { get; set; }

    /// <summary>Gets the parameter supplied to a pending request.</summary>
    public object? PendingParameter { get; private set; }

    /// <summary>Gets the parameter supplied to an accepted route.</summary>
    public object? ArrivalParameter { get; private set; }

    /// <inheritdoc/>
    public override void WhenNavigating(IViewModelNavigatingEventArgs e)
    {
        PendingParameter = e.NavigationParameter;
        e.Cancel = CancelNavigation;
    }

    /// <inheritdoc/>
    public override void WhenNavigatedTo(IViewModelNavigationEventArgs e, CompositeDisposable disposables) => ArrivalParameter = e.NavigationParameter;
}
