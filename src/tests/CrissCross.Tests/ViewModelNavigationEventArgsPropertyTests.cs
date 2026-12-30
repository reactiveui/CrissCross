// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks the navigation event arguments.</summary>
public sealed class ViewModelNavigationEventArgsPropertyTests
{
    /// <summary>Checks the arguments keep their values, and the host and view can be changed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EventArgs_KeepTheirValues()
    {
        var inputs = Gen.Select(Gen.Bool, Gen.Enum<NavigationType>(), Generators.OptionalText, Gen.OneOf((object?)null, "parameter"), Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (hasModels, type, host, parameter) = input;
            using var from = hasModels ? new RecordingViewModel("from") : null;
            using var to = hasModels ? new RecordingViewModel("to") : null;
            using var view = new RecordingView();
            var args = new ViewModelNavigationEventArgs(from, to, type, view, host, parameter);
            var kept = ReferenceEquals(args.From, from)
                && ReferenceEquals(args.To, to)
                && args.NavigationType == type
                && ReferenceEquals(args.View, view)
                && args.HostName == host
                && ReferenceEquals(args.NavigationParameter, parameter);
            args.HostName = "moved";
            args.View = null;
            return kept && args is { HostName: "moved", View: null };
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
