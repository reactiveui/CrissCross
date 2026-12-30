// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
using Helpers = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox.RichTextHelpers;
#else
using CrissCross.Avalonia.UI.Controls;
using Helpers = CrissCross.Avalonia.UI.Controls.RichTextBox.RichTextHelpers;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks which files, images and text the editor accepts.</summary>
public sealed class RichTextHelpersTests
{
    /// <summary>Checks clipboard text is taken out of its HTML envelope.</summary>
    /// <param name="payload">The clipboard text.</param>
    /// <param name="expected">The text to paste.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(null, "")]
    [Arguments(" ", "")]
    [Arguments("plain", "plain")]
    [Arguments("<html><body><!--StartFragment--><b>a</b><!--EndFragment--></body></html>", "<b>a</b>")]
    public async Task ClipboardText_LosesItsEnvelope(string? payload, string expected) => await Assert.That(Helpers.NormalizeClipboardText(payload, ControlResourceLimits.Default)).IsEqualTo(expected);
}
