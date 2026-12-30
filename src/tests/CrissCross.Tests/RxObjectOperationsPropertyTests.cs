// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks <see cref="RxObjectOperations"/> against a plain model.</summary>
public sealed class RxObjectOperationsPropertyTests
{
    /// <summary>The largest number of names in a sequence.</summary>
    private const int MaximumSteps = 20;

    /// <summary>Checks the display name is the last one set, and each real change notifies once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetDisplayName_NotifiesOncePerChange()
    {
        var checkedInputs = PropertyCheck.Holds(Generators.OptionalText.Array[0, MaximumSteps], static names =>
        {
            using var model = new ForwardingViewModel();
            var changing = 0;
            var changed = 0;
            var expected = 0;
            var current = default(string);
            model.PropertyChanging += (_, _) => changing++;
            model.PropertyChanged += (_, _) => changed++;
            foreach (var name in names)
            {
                expected += name == current ? 0 : 1;
                current = name;
                model.DisplayName = name;
            }

            return model.DisplayName == current && changing == expected && changed == expected;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks an object is disposed exactly when a managed disposal has happened.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_IsDisposedAfterAnyManagedDisposal()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Bool.Array[0, MaximumSteps], static calls =>
        {
            var state = RxObjectOperations.CreateState();
            var expected = false;
            foreach (var disposing in calls)
            {
                RxObjectOperations.Dispose(in state, disposing);
                expected |= disposing;
                if (RxObjectOperations.IsDisposed(in state) != expected)
                {
                    return false;
                }
            }

            return RxObjectOperations.IsDisposed(in state) == expected;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks creating a state and naming an owner give independent, consistent results.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateStateAndGetName_AreIndependentPerObject()
    {
        var checkedInputs = PropertyCheck.Holds(Generators.OptionalText, static text =>
        {
            var first = RxObjectOperations.CreateState();
            var second = RxObjectOperations.CreateState();
            RxObjectOperations.Dispose(in first, true);
            var owner = (object?)text ?? first;

            return !RxObjectOperations.IsDisposed(in second)
                && RxObjectOperations.GetName(owner) == owner.GetType().FullName;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
