// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Checks the view first request.</summary>
public sealed class ViewNavigationRequestPropertyTests
{
    /// <summary>Checks a request names its view model type and keeps its view and options.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Request_KeepsItsView()
    {
        var checkedInputs = PropertyCheck.Holds(Generators.OptionalText, static contract =>
        {
            var options = new NavigationRequestOptions { Contract = contract };
            var request = new ViewNavigationRequest<RecordingViewModel, IViewFor<RecordingViewModel>> { Options = options };
            return request.View is null
                && ReferenceEquals(request.Options, options)
                && request.ViewModelType == typeof(RecordingViewModel)
                && new ViewNavigationRequest<RecordingViewModel, IViewFor<RecordingViewModel>>() is { View: null, Options.Contract: null };
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
