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

/// <summary>Checks <c>User32</c>.</summary>
public sealed partial class User32PropertyTests
{
    /// <summary>Verifies only a zero from the region function is a failure.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ThrowIfRegionNotSet_ThrowsOnlyForZero() =>
        await Assert.That(static () => Gen.OneOf(Gen.Const(0), Gen.Int).Sample(static result =>
        {
            try
            {
                User32.ThrowIfRegionNotSet(result);
                return result != 0;
            }
            catch (System.ComponentModel.Win32Exception)
            {
                return result == 0;
            }
        })).ThrowsNothing();
}
