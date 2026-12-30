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

/// <summary>Checks <c>ClientAreaBorder</c>.</summary>
public sealed partial class ClientAreaBorderPropertyTests
{
    /// <summary>Verifies the window border is drawn only before Windows 11, in the color of the app theme.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DefaultWindowBorder_IsGivenOnlyBeforeWindows11()
    {
        const int Windows11 = 22_000;
        Gen.Select(Gen.Int[Windows11 - 1, Windows11 + 1], Gen.Enum<ApplicationTheme>(), Drawn.Of).Sample(static (build, theme) =>
        {
            var expected = theme == ApplicationTheme.Light ? (byte)0x7A : (byte)0x3A;
            var color = ClientAreaBorder.DefaultWindowBorder(build, theme);
            return build < Windows11 ? color == Color.FromArgb(0xFF, expected, expected, expected) : color is null;
        });
        await Task.CompletedTask;
    }
}
