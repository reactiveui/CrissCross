// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCrossSeparator = CrissCross.Reactive.WinUI.UI.Controls.Separator;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCrossSeparator = CrissCross.WinUI.UI.Controls.Separator;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>Separator</c>.</summary>
public sealed class SeparatorPropertyTests
{
    /// <summary>Each new element asks for the style of its own type, and takes settings like any other.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Separator_AsksForTheStyleOfItsType() =>
        await Assert.That(await UiProperty.Sample(
            static () => new StyleProbe(),
            UiValues.Text,
            static (element, tag) =>
            {
                element.Tag = tag;
                return element.StyleKey == typeof(CrissCrossSeparator) && Equals(element.Tag, tag);
            })).IsTrue();

    /// <summary>Reads the style key.</summary>
    private sealed class StyleProbe : CrissCrossSeparator
    {
        /// <summary>Gets the style key.</summary>
        internal Type? StyleKey => DefaultStyleKey as Type;
    }
}
