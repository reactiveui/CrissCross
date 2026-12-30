// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>BBCodeExternalLinkRequestedEventArgs</c>.</summary>
public sealed partial class BBCodeExternalLinkRequestedEventArgsPropertyTests
{
    /// <summary>Verifies each property reads the argument the constructor was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_KeepsItsArguments() =>
        await Assert.That(await UiProperty.Sample(
            static () => 0,
            ObjectValues.Addresses,
            static (_, value) =>
            {
                var made = new BBCodeExternalLinkRequestedEventArgs(value);
                return Equals(made.Uri, value);
            })).IsTrue();
}
