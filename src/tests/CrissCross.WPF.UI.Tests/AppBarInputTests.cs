// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Controls.BBCode;
using CrissCross.Reactive.WPF.UI.Extensions;
using CrissCross.Reactive.WPF.UI.Storage;
using Size = System.Windows.Size;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Controls.BBCode;
using CrissCross.WPF.UI.Extensions;
using CrissCross.WPF.UI.Storage;
using Size = System.Windows.Size;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>AppBarInput</c>.</summary>
public sealed class AppBarInputTests
{
    /// <summary>Either Windows key counts, and only the answer asked for is carried out.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Input_AsksToShowOrHide()
    {
        var calls = new List<string>();

        AppBarInput.Apply(true, calls, static log => log.Add("show"), static log => log.Add("hide"));
        AppBarInput.Apply(null, calls, static log => log.Add("show"), static log => log.Add("hide"));

        await Assert.That(string.Join(",", calls)).IsEqualTo("show");
        await Assert.That(AppBarInput.IsWindowsKeyDown(static key => key == Key.RWin)).IsTrue();
        await Assert.That(AppBarInput.IsWindowsKeyDown(static key => key == Key.A)).IsFalse();
    }
}
