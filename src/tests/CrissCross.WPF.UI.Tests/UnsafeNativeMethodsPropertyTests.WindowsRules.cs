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

/// <summary>Checks <c>UnsafeNativeMethods</c>.</summary>
public sealed class UnsafeNativeMethodsPropertyTests
{
    /// <summary>The bits that make a color opaque.</summary>
    private const uint Opaque = 0xFF00_0000;

    /// <summary>Verifies the accent color comes from composition, or from the registry when composition fails.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ResolveAccentColor_FallsBackToTheRegistryThenTheDefault() =>
        await Assert.That(static () => Gen.Select(Gen.UInt, Gen.Int, Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (composed, kept, composes, stored) =>
            {
                var color = UnsafeNativeMethods.ResolveAccentColor(
                    () => composes ? composed : throw new InvalidOperationException("No composition."),
                    () => stored ? kept : null);
                var actual = ((uint)color.A << 24) | ((uint)color.R << 16) | ((uint)color.G << 8) | color.B;
                if (composes)
                {
                    return actual == (composed | Opaque);
                }

                return actual == (stored ? (uint)kept | Opaque : 0xFF00_78D7);
            })).ThrowsNothing();
}
