// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using CsCheck;

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Interop;
using CrissCross.Reactive.WPF.UI.Win32;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Interop;
using CrissCross.WPF.UI.Win32;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>Dwmapi</c>.</summary>
public sealed partial class DwmapiPropertyTests
{
    /// <summary>The first build of Windows 11.</summary>
    private const int Windows11 = 22_000;

    /// <summary>The first build with the system backdrop.</summary>
    private const int Backdrop = 22_523;

    /// <summary>Build numbers around each boundary, and any other.</summary>
    private static readonly Gen<int> Builds = Gen.OneOf(
        Gen.Int[Windows11 - 1, Windows11 + 1],
        Gen.Int[Backdrop - 1, Backdrop + 1],
        Gen.Int);

    /// <summary>Verifies each feature starts at its build.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Builds_UnlockTheirFeatures() =>
        await Assert.That(static () => Builds.Sample(static build =>
            Utilities.IsWindows11OrNewer(build) == (build >= Windows11)
            && Utilities.HasSystemBackdrop(build) == (build >= Backdrop)
            && UnsafeNativeMethods.DarkModeAttribute(build) == (build >= Backdrop
                ? Dwmapi.WindowAttribute.DWMWA_USE_IMMERSIVE_DARK_MODE
                : Dwmapi.WindowAttribute.DMWA_USE_IMMERSIVE_DARK_MODE_OLD))).ThrowsNothing();
}
