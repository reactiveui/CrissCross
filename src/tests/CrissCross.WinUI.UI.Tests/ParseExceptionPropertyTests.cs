// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls.BBCode;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls.BBCode;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>ParseException</c>.</summary>
public sealed class ParseExceptionPropertyTests
{
    /// <summary>Verifies each property reads the argument the constructor was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_KeepsItsArguments() =>
        await Assert.That(await UiProperty.Sample(
                    static () => 0,
                    Gen.Select(
                        UiValues.Text,
                        Gen.Const(static () => (Exception)new InvalidOperationException()),
                        static (firstValue, secondValue) => new MessageAndInner(firstValue, secondValue)),
                    static (_, value) =>
            {
                var made = new ParseException(value.Message, value.Inner);
                return Equals(made.Message, value.Message)
                        && Equals(made.InnerException, value.Inner);
            })).IsTrue();
}
