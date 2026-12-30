// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of the <c>SymbolIcon</c> members WPF declares.</summary>
public sealed partial class SymbolIconPropertyTests
{
    /// <summary>The <c>FontFamily</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FontFamily_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new SymbolIcon(),
            SymbolIcon.FontFamilyProperty,
            UiValues.Family,
            static (owner, value) => owner.FontFamily = value,
            static owner => owner.FontFamily)).IsTrue();
}
