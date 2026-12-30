// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks the flags of a busy operation.</summary>
public sealed class BusyOperationPropertyTests
{
    /// <summary>A progress just outside the normalized range, below it.</summary>
    private const double JustBelowZero = -1e-9;

    /// <summary>A progress just outside the normalized range, above it.</summary>
    private const double JustAboveOne = 1.0000001;

    /// <summary>Checks a busy operation is active with a title, and determinate only with a normalized progress.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BusyOperation_DerivesItsFlags()
    {
        var progress = Gen.OneOf(Gen.OneOf((double?)null, -0.0, 0, 1, double.NaN, double.PositiveInfinity, JustBelowZero, JustAboveOne), Gen.Double[-2, 2].Nullable());
        var inputs = Gen.Select(Generators.OptionalText, Generators.OptionalText, progress, Generators.OptionalCommand, Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (title, message, value, cancel) = input;
            var operation = new BusyOperation(title!, message, value, cancel);
            return operation.Title == title
                && operation.Message == message
                && operation.Progress.Equals(value)
                && ReferenceEquals(operation.CancelCommand, cancel)
                && operation.IsActive == !string.IsNullOrWhiteSpace(title)
                && operation.IsDeterminate == (value >= 0 && value <= 1)
                && operation.IsCancellable == cancel is not null;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks a missing title is kept and leaves the operation inactive.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NullTitle_IsKeptAndInactive()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Generators.OptionalText, Generators.OptionalCommand, Drawn.Of), static input =>
        {
            var (message, command) = input;
            return new BusyOperation(null!, message, null, command) is { Title: null, IsActive: false };
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
