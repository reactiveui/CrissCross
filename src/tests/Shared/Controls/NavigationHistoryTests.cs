// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Border = Microsoft.UI.Xaml.Controls.Border;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Border = Microsoft.UI.Xaml.Controls.Border;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using System.Windows;
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using Border = System.Windows.Controls.Border;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using Border = System.Windows.Controls.Border;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>NavigationHistory</c>.</summary>
public sealed class NavigationHistoryTests
{
    /// <summary>A journal above its limit loses its oldest entries and keeps the current one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TrimJournal_DropsTheOldest()
    {
        List<string> journal = ["a", "b", "c"];
        var current = journal.Count - 1;

        NavigationHistory.TrimJournal(journal, ref current, journal.Count - 1);

        await Assert.That(string.Join(',', journal)).IsEqualTo("b,c");
        await Assert.That(journal[current]).IsEqualTo("c");
    }
}
