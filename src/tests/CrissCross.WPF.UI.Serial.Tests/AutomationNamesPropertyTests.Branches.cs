// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
#else
using CrissCross.WPF.UI;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Takes both sides of the choices in <c>AutomationNames</c>.</summary>
public sealed class AutomationNamesPropertyTests
{
    /// <summary>The control's own name comes first, and the header's text stands in when there is none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OfHeaderedControl_PrefersTheControlsOwnName()
    {
        const string header = "header";
        Border owner = new();
        await Assert.That(AutomationNames.OfHeaderedControl("own", owner, header) == "own"
            && AutomationNames.OfHeaderedControl(null, owner, header) == header).IsTrue();
    }
}
