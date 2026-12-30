// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Markup;
#if REACTIVE_SHIM
using AccessText = CrissCross.Reactive.WinUI.UI.Controls.AccessText;
using Label = CrissCross.Reactive.WinUI.UI.Controls.Label;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using AccessText = CrissCross.WinUI.UI.Controls.AccessText;
using Label = CrissCross.WinUI.UI.Controls.Label;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>Label</c>.</summary>
public sealed partial class LabelPropertyTests
{
    /// <summary>The label writes out text content only while no template shows the content.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnContentChangedAndOnContentTemplateChanged_WriteOnlyPlainText() =>
        await Assert.That(await ShownSamples.Sample(
            Gen.Select(Gen.String[Gen.Char.AlphaNumeric, 1, 8], Gen.Bool, Gen.Bool, Drawn.Of),
            static (panel, input) =>
            {
                var (text, isNumber, templated) = input;
                var label = new Label();
                _ = ShownSamples.Place(panel, label);
                label.Content = isNumber ? text.Length : text;
                label.ContentTemplate = templated
                    ? (DataTemplate)XamlReader.Load("<DataTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\"/>")
                    : null;
                var shown = ShownSamples.Descendant<AccessText>(label);
                return shown?.Text == (isNumber || templated ? string.Empty : text);
            })).IsTrue();
}
