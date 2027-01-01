// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Markup;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Configuration;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Extensions;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Configuration;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Extensions;
#endif
using Border = System.Windows.Controls.Border;
using Trigger = CrissCross.
#if REACTIVELIST_REACTIVE
    Reactive.
#endif
    WPF.UI.Configuration.Trigger;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>AppBarInput</c>.</summary>
public sealed partial class AppBarInputPropertyTests
{
    /// <summary>A press does only what it asks for.</summary>
    /// <param name="asked">What the press asks.</param>
    /// <param name="expected">The calls made.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true, "show")]
    [Arguments(false, "hide")]
    [Arguments(null, "")]
    public async Task AppBarInput_AppliesWhatWasAsked(bool? asked, string expected)
    {
        var calls = new System.Text.StringBuilder();
        AppBarInput.Apply(asked, calls, static log => log.Append("show"), static log => log.Append("hide"));

        await Assert.That(calls.ToString()).IsEqualTo(expected);
    }

    /// <summary>Either Windows key counts as held.</summary>
    /// <param name="held">The held key.</param>
    /// <param name="expected">Whether a Windows key is held.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(System.Windows.Input.Key.LWin, true)]
    [Arguments(System.Windows.Input.Key.RWin, true)]
    [Arguments(System.Windows.Input.Key.Z, false)]
    public async Task AppBarInput_SeesEitherWindowsKey(System.Windows.Input.Key held, bool expected) =>
        await Assert.That(AppBarInput.IsWindowsKeyDown(key => key == held)).IsEqualTo(expected);
}
