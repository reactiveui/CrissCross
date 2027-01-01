// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !CRISSCROSS_AVALONIA
#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls.BBCode;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls.BBCode;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls.BBCode;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls.BBCode;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Tests for the line breaks of the pipe tables of <see cref="BbCodeRenderHelpers"/>.</summary>
public sealed class BbCodeRenderHelpersPipeRowTests
{
    /// <summary>Both line breaks end a row, a lone carriage return does not, and empty lines are left out.</summary>
    /// <param name="text">The table.</param>
    /// <param name="expected">The cells, with a comma between cells and a semicolon between rows.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("a|b\r\nc|d", "a,b;c,d")]
    [Arguments("\r\n\r\na\r\n", "a")]
    [Arguments("a\rb|c", "a\rb,c")]
    [Arguments("a\n\r\nb\n\n", "a;b")]
    public async Task GetPipeRows_SplitsOnLineBreaks(string text, string expected)
    {
        var rows = BbCodeRenderHelpers.GetPipeRows(text);
        var shown = new string[rows.Count];
        for (var i = 0; i < shown.Length; i++)
        {
            var cells = new string[rows[i].Count];
            for (var cell = 0; cell < cells.Length; cell++)
            {
                cells[cell] = rows[i][cell].GetText();
            }

            shown[i] = string.Join(",", cells);
        }

        await Assert.That(string.Join(";", shown)).IsEqualTo(expected);
    }
}
#endif
