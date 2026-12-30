// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>ClientAreaBorder</c>.</summary>
public sealed partial class ClientAreaBorderPropertyTests
{
    /// <summary>Verifies ApplicationTheme keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplicationTheme_KeepsTheValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new ClientAreaBorder(),
            Gen.Enum<ApplicationTheme>(),
            static (owner, value) => owner.ApplicationTheme = value,
            static owner => owner.ApplicationTheme)).IsTrue();
}
