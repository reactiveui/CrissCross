// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <see cref="NavigationResolution"/>.</summary>
public sealed partial class NavigationResolutionTests
{
    /// <summary>Checks navigation results and requests reject missing parts.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigationResults_RejectMissingParts()
    {
        using var model = new RecordingViewModel("model");
        using var view = new RecordingView();

        await Assert.That(() => new NavigationResolution(null!, view, null, null, NavigationType.New)).Throws<ArgumentNullException>();
        await Assert.That(() => new NavigationResolution(model, null!, null, null, NavigationType.New)).Throws<ArgumentNullException>();
        await Assert.That(static () => new NavigationResolution<RecordingViewModel, TypedView>(null!, new(), null, null, NavigationType.New)).Throws<ArgumentNullException>();
        await Assert.That(() => new NavigationResolution<RecordingViewModel, TypedView>(model, null!, null, null, NavigationType.New)).Throws<ArgumentNullException>();
        await Assert.That(static () => new NavigationRequest(NavigationSourceKind.View, null, null!, null, null, NavigationType.New, CancellationToken.None)).Throws<ArgumentNullException>();
    }

    /// <summary>A view for a known view model type.</summary>
    private sealed class TypedView : IViewFor<RecordingViewModel>
    {
        /// <inheritdoc/>
        public RecordingViewModel? ViewModel { get; set; }

        /// <inheritdoc/>
        object? IViewFor.ViewModel
        {
            get => ViewModel;
            set => ViewModel = value as RecordingViewModel;
        }
    }
}
