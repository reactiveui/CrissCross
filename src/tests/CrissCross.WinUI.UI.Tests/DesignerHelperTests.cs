// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using DesignerHelper = CrissCross.Reactive.WinUI.UI.Designer.DesignerHelper;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using DesignerHelper = CrissCross.WinUI.UI.Designer.DesignerHelper;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how <c>DesignerHelper</c> reads the design modes of Windows.</summary>
public sealed class DesignerHelperTests
{
    /// <summary>Either of the two design modes means that a designer hosts the application.</summary>
    /// <param name="designMode">The first design mode.</param>
    /// <param name="designMode2">The second design mode.</param>
    /// <param name="expected">Whether a designer hosts the application.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false, false, false)]
    [Arguments(true, false, true)]
    [Arguments(false, true, true)]
    [Arguments(true, true, true)]
    public async Task IsDesigner_TakesEitherMode(bool designMode, bool designMode2, bool expected) =>
        await Assert.That(DesignerHelper.IsDesigner(designMode, designMode2)).IsEqualTo(expected);
}
