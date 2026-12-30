// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Storage;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Storage;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <content>Saves of a property that needs type information.</content>
public sealed partial class TrackingConfigurationTests
{
    /// <summary>A save through a store that has read nothing writes a value of the application's own type.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Persist_BeforeAnyRead_SavesAPropertyWithTypeInformation()
    {
        using var folder = new TemporaryFolder();
        const int width = 7;
        var layout = new SubjectLayout(width, "wide");
        var first = new SettingsSubject { Layout = layout };
        ConfigureLayout(new(new JsonFileStore(folder.Path)), first).Persist(first);
        var second = new SettingsSubject();

        ConfigureLayout(new(new JsonFileStore(folder.Path)), second).Apply(second);

        await Assert.That(second.Layout).IsEqualTo(layout);
    }

    /// <summary>Tracks the layout of a subject with its type information.</summary>
    /// <param name="tracker">The tracker.</param>
    /// <param name="subject">The subject.</param>
    /// <returns>The configuration.</returns>
    private static Configuration.TrackingConfiguration ConfigureLayout(Tracker tracker, SettingsSubject subject)
    {
        var configuration = tracker.Configure(subject);
        _ = configuration.Id(static _ => Id);
        _ = configuration.Property<SettingsSubject, SubjectLayout?>(
            nameof(SettingsSubject.Layout),
            static s => s.Layout,
            static (s, v) => s.Layout = v,
            SubjectJsonContext.Default.SubjectLayout!);
        return configuration;
    }
}
