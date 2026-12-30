// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of <c>LayeredButtonOutline</c>.</summary>
public sealed class LayeredButtonOutlinePropertyTests
{
    /// <summary>The pointer leaving never produces the hover outline.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AfterPointerLeft_NeverKeepsTheHoverOutline() =>
        await Assert.That(static () => Gen.Bool.Sample(static isFocused =>
            LayeredButtonOutline.AfterPointerLeft(isFocused) != ButtonOutlineKind.Hover)).ThrowsNothing();
}
