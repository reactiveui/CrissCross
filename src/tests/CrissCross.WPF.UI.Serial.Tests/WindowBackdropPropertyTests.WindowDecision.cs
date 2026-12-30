// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using CsCheck;

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Markup;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Markup;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>WindowBackdrop</c>.</summary>
public sealed partial class WindowBackdropPropertyTests
{
    /// <summary>Verifies every backdrop can be asked for the older way and the newer way.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyBackdropForBuild_NeverAppliesNoBackdropTheOlderWay()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            const int Older = 22_000;
            const int Newer = 22_621;
            var window = new System.Windows.Window();
            try
            {
                var handle = new WindowInteropHelper(window).EnsureHandle();
                Gen.Select(Gen.Enum<WindowBackdropType>(), Gen.Bool, Drawn.Of).Sample(
                    (type, newer) =>
                    {
                        var applied = WindowBackdrop.ApplyBackdropForBuild(handle, type, newer ? Newer : Older);
                        return newer || type != WindowBackdropType.None || !applied;
                    },
                    threads: 1);
                return true;
            }
            finally
            {
                window.Close();
            }
        }
    }
}
