// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks which name a screen reader says for a control with a header.</summary>
public sealed class AutomationNamesTests
{
    /// <summary>The peer's name wins, then the assigned name, then the name or the text of the header.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task OfHeaderedControl_TakesTheFirstNameThereIs()
    {
        var shown = string.Empty;
        var named = new Grid();
        AutomationProperties.SetName(named, "assigned");
        var header = new Grid();
        AutomationProperties.SetName(header, "header");
        var plain = new Grid();
        shown = string.Join(
            '|',
            AutomationNames.OfHeaderedControl("own", named, header),
            AutomationNames.OfHeaderedControl(string.Empty, named, header),
            AutomationNames.OfHeaderedControl(null, plain, header),
            AutomationNames.OfHeaderedControl(null, plain, "text"),
            AutomationNames.OfHeaderedControl(null, plain, 1));

        await Assert.That(shown).IsEqualTo("own|assigned|header|text|");
    }
}
