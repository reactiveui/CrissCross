// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls.Decompression;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls.Decompression;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>LzwRules</c>.</summary>
public sealed class LzwRulesTests
{
    /// <summary>Damaged data is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ContinueAfterUndefinedCode_Throws() =>
        await Assert.That(static () => LzwRules.ContinueAfterUndefinedCode(0)).Throws<InvalidDataException>();
}
