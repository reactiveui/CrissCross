// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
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

/// <summary>Checks the members of <c>DataGrid</c>.</summary>
public sealed partial class DataGridPropertyTests
{
    /// <summary>Verifies CheckBoxColumnElementStyle keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CheckBoxColumnElementStyle_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new DataGrid(),
            DataGrid.CheckBoxColumnElementStyleProperty,
            ObjectValues.Styles,
            static (owner, value) => owner.CheckBoxColumnElementStyle = value,
            static owner => owner.CheckBoxColumnElementStyle)).IsTrue();

    /// <summary>Verifies CheckBoxColumnEditingElementStyle keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CheckBoxColumnEditingElementStyle_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new DataGrid(),
            DataGrid.CheckBoxColumnEditingElementStyleProperty,
            ObjectValues.Styles,
            static (owner, value) => owner.CheckBoxColumnEditingElementStyle = value,
            static owner => owner.CheckBoxColumnEditingElementStyle)).IsTrue();
}
