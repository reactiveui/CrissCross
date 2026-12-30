// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using ReactiveUI.Reactive;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using ReactiveUI;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using CrissCross.Reactive.WPF.UI.Controls;
using ReactiveUI.Reactive;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using CrissCross.WPF.UI.Controls;
using ReactiveUI;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks clicking, warnings and symbols of <c>CheckBoxModern</c>.</summary>
public sealed partial class CheckBoxModernPropertyTests
{
    /// <summary>Verifies each icon has its own glyph.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetIcon_GivesEachIconItsOwnGlyph()
    {
        Gen.Select(Gen.Enum<Icons>(), Gen.Enum<Icons>(), Drawn.Of).Sample(static (first, second) =>
            CheckBoxModern.GetIcon(first).Length == (first == Icons.None ? 0 : 1)
                && (CheckBoxModern.GetIcon(first) == CheckBoxModern.GetIcon(second)) == (first == second));
        await Task.CompletedTask;
    }

    /// <summary>Verifies a warning shows, then leaves the box in the requested state.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowWarning_EndsInTheRequestedState()
    {
        using var first = new CheckBoxModern { Checked = true };
        using var second = new CheckBoxModern();
        var plain = first.ShowWarning();
        var kept = second.ShowWarning(true);
        var shown = first.WarningVisible == Visibility.Visible;
        await plain;
        await kept;
        await Assert.That(shown && !first.Checked && second.Checked && first.WarningVisible == Visibility.Collapsed).IsTrue();
    }
}
