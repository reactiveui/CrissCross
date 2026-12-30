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

/// <summary>Checks <c>DownloadCache</c>.</summary>
public sealed partial class DownloadCacheTests
{
    /// <summary>A name the cache did not make is not one of its files.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsCacheFileName_RefusesOtherNames() =>
        await Assert.That(DownloadCache.IsCacheFileName("notes.txt")).IsFalse();
}
