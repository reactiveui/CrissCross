// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks the cancellable navigation event arguments.</summary>
public sealed class ViewModelNavigatingEventArgsPropertyTests
{
    /// <summary>Checks the arguments keep their values and start uncancelled.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EventArgs_StartUncancelled()
    {
        var inputs = Gen.Select(Gen.Enum<NavigationType>(), Generators.OptionalText, Gen.OneOf((object?)null, "parameter"), Gen.Bool, Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (type, host, parameter, cancel) = input;
            using var to = new RecordingViewModel("to");
            using var from = new RecordingViewModel("from");
            var previous = cancel ? from : null;
            var args = new ViewModelNavigatingEventArgs(previous, to, type, null, host, parameter);
            var bare = new ViewModelNavigatingEventArgs(null, to, type, null, host);
            var startedCancelled = args.Cancel;
            args.Cancel = cancel;
            return !startedCancelled
                && args.Cancel == cancel
                && ReferenceEquals(args.From, previous)
                && ReferenceEquals(args.To, to)
                && args.View is null
                && args.NavigationType == type
                && args.HostName == host
                && ReferenceEquals(args.NavigationParameter, parameter)
                && bare.NavigationParameter is null;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
