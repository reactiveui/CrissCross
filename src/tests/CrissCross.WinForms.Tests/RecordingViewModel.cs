// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinForms.Tests;
#else
namespace CrissCross.WinForms.Tests;
#endif

/// <summary>A view model that keeps the data passed with the navigations it hears about.</summary>
[System.Diagnostics.DebuggerDisplay("Arrived {Arrived.Count}")]
public sealed class RecordingViewModel : RxObject
{
    /// <summary>Gets the data received on each arrival.</summary>
    public List<object?> Arrived { get; } = [];

    /// <inheritdoc/>
    public override void WhenNavigatedTo(IViewModelNavigationEventArgs e, CompositeDisposable disposables) =>
        Arrived.Add(e.NavigationParameter);
}
