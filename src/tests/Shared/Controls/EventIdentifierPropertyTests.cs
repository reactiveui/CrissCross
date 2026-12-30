// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>EventIdentifier</c>.</summary>
public sealed class EventIdentifierPropertyTests
{
    /// <summary>The current value is read back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Current_ReadsBackWhatWasSet()
    {
        const long Stamp = 7;
        var identifier = new EventIdentifier { Current = Stamp };

        await Assert.That(identifier.Current).IsEqualTo(Stamp);
    }
}
