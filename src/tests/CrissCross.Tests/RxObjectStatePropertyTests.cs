// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks <see cref="RxObjectState"/>.</summary>
public sealed class RxObjectStatePropertyTests
{
    /// <summary>Checks equality follows the display name and the resource set.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Equals_FollowsNameAndResources()
    {
        var checkedInputs = PropertyCheck.Holds(
            Gen.Select(Generators.OptionalText, Generators.OptionalText, Gen.Bool, Drawn.Of),
            static input =>
            {
                var (first, second, shared) = input;
                using var disposables = new CompositeDisposable();
                using var other = new CompositeDisposable();
                var left = new RxObjectState(disposables, first);
                var right = new RxObjectState(shared ? disposables : other, second);

                return left.Equals(right) == (shared && first == second)
                    && left.DisplayName == first
                    && ReferenceEquals(left.Disposables, disposables);
            });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
