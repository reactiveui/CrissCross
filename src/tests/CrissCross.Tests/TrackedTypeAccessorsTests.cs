// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Uses the accessors that the settings generator wrote for this project's types.</summary>
public sealed class TrackedTypeAccessorsTests
{
    /// <summary>The number of saved properties that <see cref="TrackedWindow"/> has, including its base type's.</summary>
    private const int TrackedPropertyCount = 5;

    /// <summary>The default that <see cref="TrackedWindow.Width"/> declares.</summary>
    private const double DeclaredWidth = 1.5;

    /// <summary>The default that <see cref="TrackedWindow.Count"/> declares.</summary>
    private const long DeclaredCount = 5;

    /// <summary>Checks the generated accessors read, write and describe the same members that direct access reaches.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Accessors_AgreeWithDirectAccess()
    {
        var target = new TrackedWindow();
        var members = new Dictionary<string, Member>(StringComparer.Ordinal)
        {
            [nameof(TrackedShape.Title)] = new(typeof(string), false, null, "saved", static window => window.Title),
            [nameof(TrackedWindow.Width)] = new(typeof(double), true, DeclaredWidth, DeclaredWidth, static window => window.Width),
            [nameof(TrackedWindow.Count)] = new(typeof(long), true, DeclaredCount, DeclaredCount, static window => window.Count),
            [nameof(TrackedWindow.Layout)] = new(typeof(TrackedLayout), true, TrackedLayout.Narrow, TrackedLayout.Narrow, static window => window.Layout),
            [nameof(TrackedWindow.Optional)] = new(typeof(int?), true, null, null, static window => window.Optional),
        };

        var registered = TrackedTypeRegistry.TryGet(typeof(TrackedWindow), out var accessors);

        await Assert.That(registered).IsTrue();
        await Assert.That(accessors!.ReadId!(target)).IsEqualTo("7");
        await Assert.That(accessors.Properties.Count).IsEqualTo(TrackedPropertyCount);
        foreach (var accessor in accessors.Properties)
        {
            var member = members[accessor.Name];
            await Assert.That(accessor.Type).IsEqualTo(member.Type);
            await Assert.That(accessor.HasDefault).IsEqualTo(member.HasDefault);
            await Assert.That(accessor.DefaultValue).IsEqualTo(member.Default);
            accessor.Setter(target, member.Written);
            await Assert.That(member.Read(target)).IsEqualTo(member.Written);
            await Assert.That(accessor.Getter(target)).IsEqualTo(member.Written);
        }
    }

    /// <summary>Checks a generated event accessor subscribes and unsubscribes, whatever the event's signature.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EventAccessors_SubscribeAndUnsubscribe()
    {
        var target = new TrackedWindow();
        _ = TrackedTypeRegistry.TryGet(typeof(TrackedWindow), out var accessors);

        await Assert.That(CountCalls(accessors!.PersistEvents[0], target, target.Move)).IsEqualTo(1);
        await Assert.That(CountCalls(accessors.StopEvents[0], target, target.Close)).IsEqualTo(1);
        await Assert.That(accessors.PersistEvents[0].Name).IsEqualTo(nameof(TrackedWindow.Moved));
        await Assert.That(accessors.StopEvents[0].Name).IsEqualTo(nameof(TrackedShape.Closed));
    }

    /// <summary>Raises an event while subscribed, and again after the subscription is disposed.</summary>
    /// <param name="accessor">The event's accessor.</param>
    /// <param name="target">The object that raises it.</param>
    /// <param name="raise">Raises the event.</param>
    /// <returns>The number of times the handler ran.</returns>
    private static int CountCalls(TrackedEventAccessor accessor, object target, Action raise)
    {
        var calls = 0;
        var subscription = accessor.Subscribe(target, () => calls++);
        raise();
        subscription.Dispose();
        subscription.Dispose();
        raise();
        return calls;
    }

    /// <summary>What a saved member of <see cref="TrackedWindow"/> declares, and how code reads it.</summary>
    /// <param name="Type">The property type.</param>
    /// <param name="HasDefault">Whether it declares a default.</param>
    /// <param name="Default">The declared default.</param>
    /// <param name="Written">The value to write through the accessor.</param>
    /// <param name="Read">Reads the property directly.</param>
    private sealed record Member(Type Type, bool HasDefault, object? Default, object? Written, Func<TrackedWindow, object?> Read);
}
