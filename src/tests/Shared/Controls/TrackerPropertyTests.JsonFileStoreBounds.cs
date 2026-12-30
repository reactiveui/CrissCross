// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Text.Json.Serialization.Metadata;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Configuration;
using CrissCross.Reactive.WinUI.UI.Storage;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Configuration;
using CrissCross.WinUI.UI.Storage;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Configuration;
using CrissCross.Reactive.WPF.UI.Storage;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Configuration;
using CrissCross.WPF.UI.Storage;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>Tracker</c>.</summary>
public sealed partial class TrackerPropertyTests
{
    /// <summary>The name the value is saved under.</summary>
    private const string Key = "text";

    /// <summary>Verifies the typed configuration refuses a missing accessor or type information at once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TypedProperties_RefuseMissingArgumentsAtOnce()
    {
        var configuration = new Tracker(new MemoryStore()).Configure(new TrackingRequest<TrackedModel>());
        var typeInfo = PlaceContext.Default.Place!;
        Func<TrackedModel, Place?> read = static _ => null;
        Action<TrackedModel, Place?> write = static (_, _) => { };

        using (Assert.Multiple())
        {
            await Assert.That(() => configuration.Property(Key, null!, write, typeInfo!)).Throws<ArgumentNullException>();
            await Assert.That(() => configuration.Property(Key, read, null!, typeInfo!)).Throws<ArgumentNullException>();
            await Assert.That(() => configuration.Property(Key, read, write, default(JsonTypeInfo<Place?>)!))
                .Throws<ArgumentNullException>();
            await Assert.That(() => configuration.Property(Key, null!, write, null, typeInfo!)).Throws<ArgumentNullException>();
            await Assert.That(() => configuration.Property(Key, read, null!, null, typeInfo!)).Throws<ArgumentNullException>();
            await Assert.That(() => configuration.Property(Key, null!, static (TrackedModel m, int v) => m.Width = v)).Throws<ArgumentNullException>();
            await Assert.That(() => configuration.Property(Key, static m => m.Width, null!, 0)).Throws<ArgumentNullException>();
        }
    }
}
