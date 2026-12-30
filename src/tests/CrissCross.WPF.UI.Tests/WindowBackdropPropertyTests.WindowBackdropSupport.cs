// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>WindowBackdrop</c>.</summary>
public sealed class WindowBackdropPropertyTests
{
    /// <summary>The first Windows 11 build.</summary>
    private const int MicaBuild = 22_000;

    /// <summary>The first build with the system backdrop attribute.</summary>
    private const int SystemBackdropBuild = 22_523;

    /// <summary>Generates builds, with the two boundaries and their neighbours drawn often.</summary>
    private static readonly Gen<int> Builds = Gen.OneOf(
        Gen.Int[0, 40_000],
        Gen.Int[0, 40_000],
        Gen.Int[0, 40_000],
        Gen.Int[MicaBuild - 1, MicaBuild],
        Gen.Int[SystemBackdropBuild - 1, SystemBackdropBuild]);

    /// <summary>Verifies each backdrop is supported exactly from the build that can show it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsSupported_FollowsTheWindowsBuild()
    {
        Gen.Select(Gen.Enum<WindowBackdropType>(), Builds, Drawn.Of).Sample(static (backdrop, build) =>
            WindowBackdrop.IsSupported(backdrop, build) == backdrop switch
            {
                WindowBackdropType.None => true,
                WindowBackdropType.Mica => build >= MicaBuild,
                _ => build >= SystemBackdropBuild,
            });
        Builds.Sample(static build => !WindowBackdrop.IsSupported((WindowBackdropType)(-1), build));
        await Task.CompletedTask;
    }

    /// <summary>Verifies a theme update clears the background only for a material the system attribute shows.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClearsBackgroundOnThemeUpdate_NeedsTheSystemBackdrop()
    {
        Gen.Select(Gen.Enum<WindowBackdropType>(), Builds, Drawn.Of).Sample(static (backdrop, build) =>
            WindowBackdrop.ClearsBackgroundOnThemeUpdate(backdrop, build)
                == (backdrop != WindowBackdropType.None && build >= SystemBackdropBuild));
        await Task.CompletedTask;
    }
}
