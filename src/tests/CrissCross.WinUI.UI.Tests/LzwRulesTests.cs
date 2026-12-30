// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;
using CrissCross.Reactive.WinUI.UI.Controls.Decompression;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls.Decoding;
using CrissCross.WinUI.UI.Controls.Decompression;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>LzwRules</c>.</summary>
public sealed class LzwRulesTests
{
    /// <summary>Damaged data stops the decoding without an error.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ContinueAfterUndefinedCode_Stops() =>
        await Assert.That(LzwRules.ContinueAfterUndefinedCode(0)).IsFalse();
}
