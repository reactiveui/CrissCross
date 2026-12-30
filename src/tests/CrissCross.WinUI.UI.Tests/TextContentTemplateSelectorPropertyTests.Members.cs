// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml;
#if REACTIVE_SHIM
using TextContentTemplateSelector = CrissCross.Reactive.WinUI.UI.Controls.TextContentTemplateSelector;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using TextContentTemplateSelector = CrissCross.WinUI.UI.Controls.TextContentTemplateSelector;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>TextContentTemplateSelector</c>.</summary>
public sealed partial class TextContentTemplateSelectorPropertyTests
{
    /// <summary>Only text takes the text template.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectTemplateCore_GivesTheTemplateToTextOnly() =>
        await Assert.That(await UiProperty.Sample(
            static () => new TextContentTemplateSelector { TextTemplate = new() },
            Gen.Select(Gen.String.Null(), Gen.Bool, Drawn.Of),
            static (selector, input) =>
            {
                var (text, isNumber) = input;
                object item = isNumber || text is null ? input : text;
                var expected = item is string ? selector.TextTemplate : null;
                return ReferenceEquals(selector.SelectTemplate(item), expected) && ReferenceEquals(selector.SelectTemplate(item, new Microsoft.UI.Xaml.Controls.Grid()), expected);
            })).IsTrue();
}
