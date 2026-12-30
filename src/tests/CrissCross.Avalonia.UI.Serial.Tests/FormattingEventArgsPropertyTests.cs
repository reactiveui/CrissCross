// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Interactivity;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using Border = Avalonia.Controls.Border;
using Button = Avalonia.Controls.Button;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>FormattingEventArgs</c>.</summary>
public sealed class FormattingEventArgsPropertyTests
{
    /// <summary>Checks the data keeps the kind of formatting and the text it changed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task FormatTypeAndAffectedText_AreKept() =>
        await Assert.That(static () => Gen.Select(Gen.Enum<TextFormatType>(), Gen.String, Drawn.Of).Sample(
            static (format, text) =>
            {
                FormattingEventArgs args = new(Button.ClickEvent, new Border(), format, text);
                return args.FormatType == format && args.AffectedText == text;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
