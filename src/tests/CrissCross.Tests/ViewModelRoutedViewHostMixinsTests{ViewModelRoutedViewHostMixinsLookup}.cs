// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <see cref="ViewModelRoutedViewHostMixins"/>.</summary>
public sealed partial class ViewModelRoutedViewHostMixinsTests
{
    /// <summary>Checks only a view with a routable view model supplies one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetRoutableViewModel_NeedsAViewWithAViewModel()
    {
        using var model = new RecordingViewModel("model");
        using var view = new RecordingView { ViewModel = model };
        using var empty = new RecordingView();
        using var other = new RecordingView { ViewModel = "text" };
        using var watcher = new NavigationWatcher();

        await Assert.That(ViewModelRoutedViewHostMixins.GetRoutableViewModel(view)).IsSameReferenceAs(model);
        await Assert.That(ViewModelRoutedViewHostMixins.GetRoutableViewModel(empty)).IsNull();
        await Assert.That(ViewModelRoutedViewHostMixins.GetRoutableViewModel(other)).IsNull();
        await Assert.That(ViewModelRoutedViewHostMixins.GetRoutableViewModel(watcher)).IsNull();
    }

    /// <summary>Checks view models match by name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HasSameName_ComparesNames()
    {
        using var first = new RecordingViewModel("same");
        using var second = new RecordingViewModel("same");
        using var different = new RecordingViewModel("different");

        await Assert.That(ViewModelRoutedViewHostMixins.HasSameName(first, second)).IsTrue();
        await Assert.That(ViewModelRoutedViewHostMixins.HasSameName(first, different)).IsFalse();
        await Assert.That(ViewModelRoutedViewHostMixins.HasSameName(first, null)).IsFalse();
        await Assert.That(ViewModelRoutedViewHostMixins.HasSameName(null, null)).IsTrue();
    }

    /// <summary>Watches navigation without being a view.</summary>
    private sealed class NavigationWatcher : INotifiyNavigation
    {
        /// <inheritdoc/>
        public bool ISetupNavigatedTo { get; set; }

        /// <inheritdoc/>
        public bool ISetupNavigatedFrom { get; set; }

        /// <inheritdoc/>
        public bool ISetupNavigating { get; set; }

        /// <inheritdoc/>
        public CompositeDisposable CleanUp { get; } = [];

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void Dispose() => CleanUp.Dispose();
    }
}
