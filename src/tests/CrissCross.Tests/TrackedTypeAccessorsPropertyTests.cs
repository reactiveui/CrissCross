// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks the accessors of a tracked type.</summary>
public sealed class TrackedTypeAccessorsPropertyTests
{
    /// <summary>Checks the record keeps the delegate and lists it describes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Accessors_KeepWhatTheyDescribe()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Generators.OptionalText, Gen.Bool, Drawn.Of), static input =>
        {
            var (id, identified) = input;
            Func<object, string?>? readId = identified ? _ => id : null;
            TrackedPropertyAccessor[] properties = [];
            TrackedEventAccessor[] persist = [];
            TrackedEventAccessor[] stop = [];
            var type = new TrackedTypeAccessors(readId, properties, persist, stop);
            return ReferenceEquals(type.ReadId, readId)
                && (!identified || type.ReadId!(new()) == id)
                && ReferenceEquals(type.Properties, properties)
                && ReferenceEquals(type.PersistEvents, persist)
                && ReferenceEquals(type.StopEvents, stop);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks the record compares, copies, prints and deconstructs by its parts, which may be missing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Record_BehavesByValue()
    {
        var checkedInputs = PropertyCheck.Holds(Generators.OptionalText, static id =>
        {
            var first = new TrackedTypeAccessors(_ => id, [], [], []);
            var same = first with { };
            var changed = first with { ReadId = null };
            var (readId, properties, persist, stop) = first;
            var empty = new TrackedTypeAccessors(null, null!, null!, null!);
            return first == same
                && first.Equals((object)same)
                && first.Equals(same)
                && first.GetHashCode() == same.GetHashCode()
                && first != changed
                && first.ToString().StartsWith(nameof(TrackedTypeAccessors), StringComparison.Ordinal)
                && readId == first.ReadId
                && ReferenceEquals(properties, first.Properties)
                && ReferenceEquals(persist, first.PersistEvents)
                && ReferenceEquals(stop, first.StopEvents)
                && empty is { Properties: null, PersistEvents: null, StopEvents: null };
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks a typed property accessor reads, writes and describes the property, with or without a default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PropertyFactory_ReadsAndWritesTheProperty()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Generators.OptionalText, Gen.Int, Gen.Int, Drawn.Of), static input =>
        {
            var (name, initial, value) = input;
            var target = new Box { Value = initial };
            var plain = TrackedPropertyAccessor.Create<Box, int>(nameof(Box.Value), static box => box.Value, static (box, next) => box.Value = next);
            var defaulted = TrackedPropertyAccessor.Create<Box, string?>(
                nameof(Box.Text),
                static box => box.Text,
                static (box, next) => box.Text = next,
                name);
            var read = plain.Getter(target);
            plain.Setter(target, value);
            defaulted.Setter(target, name);
            return read is int first
                && first == initial
                && target.Value == value
                && Equals(defaulted.Getter(target), name)
                && plain is { Name: nameof(Box.Value), HasDefault: false, DefaultValue: null }
                && plain.Type == typeof(int)
                && defaulted.HasDefault
                && Equals(defaulted.DefaultValue, name)
                && defaulted.Type == typeof(string);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks a typed event accessor runs the action only while it is subscribed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EventFactory_SubscribesAndUnsubscribes()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Gen.Int[0, 3], Gen.Int[0, 3], Drawn.Of), static input =>
        {
            var (during, after) = input;
            var target = new Box();
            var runs = 0;
            var accessor = TrackedEventAccessor.Create<Box>(nameof(Box.Changed), Follow);
            var subscription = accessor.Subscribe(target, () => runs++);
            for (var i = 0; i < during; i++)
            {
                target.Raise();
            }

            subscription.Dispose();
            subscription.Dispose();
            for (var i = 0; i < after; i++)
            {
                target.Raise();
            }

            return accessor.Name == nameof(Box.Changed) && runs == during;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks the factories require a name and every delegate.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Factories_RejectMissingParts()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.OneOf(Gen.Const(string.Empty), Gen.Const(" "), Gen.Const("\t")), static blank =>
        {
            Func<Box, int> get = static box => box.Value;
            Action<Box, int> set = static (box, next) => box.Value = next;
            Func<Box, Action, IDisposable> follow = Follow;
            return Refused(() => TrackedPropertyAccessor.Create(blank, get, set))
                && Refused(() => TrackedPropertyAccessor.Create(null!, get, set))
                && Refused(() => TrackedPropertyAccessor.Create(nameof(Box.Value), null!, set))
                && Refused(() => TrackedPropertyAccessor.Create(nameof(Box.Value), get, null!))
                && Refused(() => TrackedEventAccessor.Create(blank, follow))
                && Refused(() => TrackedEventAccessor.Create(null!, follow))
                && Refused(static () => TrackedEventAccessor.Create<Box>(nameof(Box.Changed), null!));
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Runs an action when a box changes, until the result is disposed.</summary>
    /// <param name="box">The box.</param>
    /// <param name="action">The action.</param>
    /// <returns>Ends the subscription.</returns>
    private static IDisposable Follow(Box box, Action action)
    {
        EventHandler handler = (_, _) => action();
        box.Changed += handler;
        return Disposable.Create(Drawn.Of(box, handler), static state => state.First.Changed -= state.Second);
    }

    /// <summary>Gets whether a call is refused for its arguments.</summary>
    /// <param name="action">The call.</param>
    /// <returns>Whether it threw.</returns>
    private static bool Refused(Func<object> action)
    {
        try
        {
            _ = action();
            return false;
        }
        catch (ArgumentException)
        {
            return true;
        }
    }

    /// <summary>A type with a property and an event to describe.</summary>
    private sealed class Box
    {
        /// <summary>Raised by <see cref="Raise"/>.</summary>
        public event EventHandler? Changed;

        /// <summary>Gets or sets a number.</summary>
        public int Value { get; set; }

        /// <summary>Gets or sets a text.</summary>
        public string? Text { get; set; }

        /// <summary>Raises <see cref="Changed"/>.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void Raise() => Changed?.Invoke(this, EventArgs.Empty);
    }
}
