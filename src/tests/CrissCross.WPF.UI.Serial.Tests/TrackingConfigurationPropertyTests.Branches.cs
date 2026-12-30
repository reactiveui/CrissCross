// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Configuration;
#else
using CrissCross.WPF.UI.Configuration;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Takes both sides of the choices in <c>TrackingConfiguration</c>.</summary>
public sealed class TrackingConfigurationPropertyTests
{
    /// <summary>A saved enumeration comes back from its name or its number.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_ReadsAnEnumerationFromTextOrNumber()
    {
        const int tuesday = 2;
        var named = TrackingConfiguration.Convert("Monday", "day", typeof(DayOfWeek));
        var numbered = TrackingConfiguration.Convert(tuesday, "day", typeof(DayOfWeek));
        await Assert.That(Equals(named, DayOfWeek.Monday) && Equals(numbered, DayOfWeek.Tuesday)).IsTrue();
    }

    /// <summary>A save event that the attributes mark twice is listened to once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Configure_FromAccessors_ListsEachSaveEventOnce()
    {
        const string saved = "Saved";
        var marked = TrackedEventAccessor.Create<System.Text.StringBuilder>(saved, static (_, _) => null!);
        TrackedTypeRegistry.Register(typeof(System.Text.StringBuilder), new(null, [], [marked, marked], []));

        var configuration = new Tracker().Configure(typeof(System.Text.StringBuilder));

        await Assert.That(configuration.PersistTriggers.Count).IsEqualTo(1);
    }
}
