// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks the base view model.</summary>
public sealed class RxObjectPropertyTests
{
    /// <summary>The largest number of operations in a sequence.</summary>
    private const int MaximumSteps = 20;

    /// <summary>Checks the display name only notifies on a change, and disposal happens once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RxObject_NotifiesChangesAndDisposesOnce()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Generators.OptionalText.Array[0, MaximumSteps], Gen.Int[0, 3], Drawn.Of), static input =>
        {
            var (names, disposals) = input;
            var model = new PlainObject();
            var notified = 0;
            var expected = 0;
            string? current = null;
            model.PropertyChanged += (_, _) => notified++;
            foreach (var name in names)
            {
                expected += name == current ? 0 : 1;
                current = name;
                model.DisplayName = name;
            }

            // The base handlers do nothing, so an override need not call them.
            var args = new ViewModelNavigatingEventArgs(null, model, NavigationType.New, null, current);
            using var disposables = new CompositeDisposable();
            model.WhenNavigating(args);
            model.WhenNavigatedTo(args, []);
            model.WhenNavigatedFrom(args);
            var startedDisposed = model.IsDisposed;
            for (var index = 0; index < disposals; index++)
            {
                model.Dispose();
            }

            return model.DisplayName == current
                && notified == expected
                && !startedDisposed
                && model.IsDisposed == disposals > 0
                && model.Releases == disposals
                && model.Name == typeof(PlainObject).FullName;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks the base lifecycle handlers ignore missing arguments.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BaseHandlers_IgnoreNullArguments()
    {
        var checkedInputs = PropertyCheck.Holds(Generators.OptionalText, static name =>
        {
            using var model = new PlainObject { DisplayName = name };
            model.WhenNavigating(null!);
            model.WhenNavigatedTo(null!, null!);
            model.WhenNavigatedFrom(null!);
            return model.DisplayName == name && !model.IsDisposed;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks everything added to the resource collection is released with the view model.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Disposables_AreReleasedWithTheViewModel()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Int[0, MaximumSteps], static count =>
        {
            var model = new PlainObject();
            var released = new List<int>();
            for (var index = 0; index < count; index++)
            {
                model.Owned.Add(Scope.Create(released, static list => list.Add(list.Count)));
            }

            var early = released.Count;
            model.Dispose();

            return early == 0 && released.Count == count;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>A view model that counts calls to release it.</summary>
    private sealed class PlainObject : RxObject
    {
        /// <summary>Gets the number of release calls.</summary>
        public int Releases { get; private set; }

        /// <summary>Gets the resources released with the view model.</summary>
        public CompositeDisposable Owned => Disposables;

        /// <inheritdoc/>
        protected override void Dispose(bool disposing)
        {
            Releases++;
            base.Dispose(disposing);
        }
    }
}
