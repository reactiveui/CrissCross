// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Reactive.Tests;

/// <summary>Tests <see cref="NavigationKeyRequest{TViewModel}"/>.</summary>
public sealed partial class NavigationKeyRequestTests
{
    /// <summary>Verifies typed navigation requests and registrations expose their runtime keys and defaults.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TypedNavigationRequests_ProjectRuntimeKeysAndDefaults()
    {
        var keyRequest = new NavigationKeyRequest<ObservableItem>();
        var viewRequest = new ViewNavigationRequest<ObservableItem, ObservableView>();
        var viewModelRequest = new ViewModelNavigationRequest<ObservableItem, ObservableView>();
        var registration = new NavigationRegistration<ObservableItem, ObservableItem, ObservableView, ObservableView>(
            static _ => new ObservableItem(),
            static _ => new ObservableView());

        await Assert.That(keyRequest.Key).IsEqualTo(typeof(ObservableItem));
        await Assert.That(keyRequest.Options).IsNotNull();
        await Assert.That(viewRequest.ViewModelType).IsEqualTo(typeof(ObservableItem));
        await Assert.That(viewModelRequest.ViewType).IsEqualTo(typeof(ObservableView));
        await Assert.That(registration.ViewModelKey).IsEqualTo(typeof(ObservableItem));
        await Assert.That(registration.ViewKey).IsEqualTo(typeof(ObservableView));
    }

    /// <summary>Provides a property-notifying item for observable projection tests.</summary>
    private sealed class ObservableItem : RxObject
    {
        /// <summary>Gets or sets the projected value.</summary>
        public string? Value
        {
            get;
            set => this.RaiseAndSetIfChanged(ref field, value);
        }
    }

    /// <summary>Provides a paired view for typed navigation request coverage.</summary>
    private sealed class ObservableView : IViewFor<ObservableItem>
    {
        /// <inheritdoc/>
        public ObservableItem? ViewModel { get; set; }

        /// <inheritdoc/>
        object? IViewFor.ViewModel
        {
            get => ViewModel;
            set => ViewModel = (ObservableItem?)value;
        }
    }
}
