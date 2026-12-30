// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks the view model first request.</summary>
public sealed class ViewModelNavigationRequestPropertyTests
{
    /// <summary>Checks a request names its view type and keeps its view model and options.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Request_KeepsItsViewModel()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Generators.OptionalText, Gen.Bool, Drawn.Of), static input =>
        {
            var (contract, supplied) = input;
            using var model = supplied ? new RecordingViewModel("model") : null;
            var options = new NavigationRequestOptions { Contract = contract };
            var request = new ViewModelNavigationRequest<RecordingViewModel, IViewFor<RecordingViewModel>> { ViewModel = model, Options = options };
            return ReferenceEquals(request.ViewModel, model)
                && ReferenceEquals(request.Options, options)
                && request.ViewType == typeof(IViewFor<RecordingViewModel>)
                && new ViewModelNavigationRequest<RecordingViewModel, IViewFor<RecordingViewModel>>() is { ViewModel: null, Options.Contract: null };
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
