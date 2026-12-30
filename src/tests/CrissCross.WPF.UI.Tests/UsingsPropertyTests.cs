// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
#else
using CrissCross.WPF.UI;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>Usings</c>.</summary>
public sealed class UsingsPropertyTests
{
    /// <summary>The anchor of the global usings can be run.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Anchor_Runs() => await Assert.That(static () => Usings.Anchor()).ThrowsNothing();
}
