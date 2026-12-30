// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive;
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Storage;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Storage;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive;
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Storage;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Storage;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks how a type with registered accessors is tracked, and a type with nothing to track.</summary>
public sealed partial class TrackingConfigurationPropertyTests
{
    /// <summary>The start of the name of a folder of settings.</summary>
    internal const string FolderPrefix = "crisscross-tracking-";

    /// <summary>Verifies applying to a type with nothing to track does nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NothingTracked_AppliesNothing()
    {
        var folder = Directory.CreateTempSubdirectory(FolderPrefix);
        try
        {
            Tracker tracker = new(new JsonFileStore(folder.FullName));
            var applied = 0;
            object target = new();
            _ = tracker.Configure(typeof(object)).WhenAppliedState(_ => applied++);
            tracker.Apply(target);
            tracker.ApplyDefaults(target);

            await Assert.That(applied).IsEqualTo(0);
        }
        finally
        {
            folder.Delete(true);
        }
    }
}
