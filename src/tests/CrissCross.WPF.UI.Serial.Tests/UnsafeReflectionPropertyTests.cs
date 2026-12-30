// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Interop;
#else
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Interop;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of the mapping from the library's choices to the values Windows takes.</summary>
public sealed class UnsafeReflectionPropertyTests
{
    /// <summary>Any number that names no corner preference asks Windows for its default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Cast_TreatsAnUnknownCornerAsTheDefault() =>
        await Assert.That(static () => Gen.Int[100, 1000].Sample(static number =>
            UnsafeReflection.Cast((WindowCornerPreference)number) == UnsafeReflection.Cast(WindowCornerPreference.Default))).ThrowsNothing();
}
