// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>BBCodeNavigationFailedEventArgs</c>.</summary>
public sealed class BBCodeNavigationFailedEventArgsPropertyTests
{
    /// <summary>Verifies each property reads the argument the constructor was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_KeepsItsArguments() =>
        await Assert.That(await UiProperty.Sample(
                    static () => 0,
                    Gen.Select(
                        ObjectValues.Addresses,
                        Gen.Const(static () => (Exception)new InvalidOperationException()),
                        static (firstValue, secondValue) => new AddressAndError(firstValue, secondValue)),
                    static (_, value) =>
            {
                var made = new BBCodeNavigationFailedEventArgs(value.Address, value.Error);
                return Equals(made.Uri, value.Address)
                        && Equals(made.Exception, value.Error);
            })).IsTrue();
}
