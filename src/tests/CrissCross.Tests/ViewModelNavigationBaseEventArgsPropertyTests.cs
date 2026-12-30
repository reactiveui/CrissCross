// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks the base navigation event arguments.</summary>
public sealed class ViewModelNavigationBaseEventArgsPropertyTests
{
    /// <summary>Checks the arguments keep their values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EventArgs_KeepTheirValues()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Gen.Bool, Gen.Bool, Gen.OneOf((object?)null, "parameter"), Drawn.Of), static input =>
        {
            var (hasFrom, hasTo, parameter) = input;
            using var from = hasFrom ? new RecordingViewModel("from") : null;
            using var to = hasTo ? new RecordingViewModel("to") : null;
            var args = new ViewModelNavigationBaseEventArgs(from, to, parameter);
            return ReferenceEquals(args.From, from)
                && ReferenceEquals(args.To, to)
                && ReferenceEquals(args.NavigationParameter, parameter)
                && new ViewModelNavigationBaseEventArgs() is { From: null, To: null, NavigationParameter: null };
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
