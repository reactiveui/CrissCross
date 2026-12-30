// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks that text which is no address is ignored.</summary>
public sealed class HyperlinkNavigationPropertyTests
{
    /// <summary>A word without a scheme opens nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Open_PlainWord_DoesNothing() =>
        await Assert.That(static () => Gen.String[Gen.Char['a', 'z'], 0, 20].Sample(HyperlinkNavigation.Open)).ThrowsNothing();
}
