// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>ObservedWindow</c>.</summary>
public sealed class ObservedWindowPropertyTests
{
    /// <summary>A handle that no WPF window owns cannot be watched.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_WithoutAWindowSource_Throws()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            try
            {
                _ = new ObservedWindow(1, WindowBackdropType.None, false, false);
                return false;
            }
            catch (InvalidOperationException)
            {
                return true;
            }
        }
    }
}
