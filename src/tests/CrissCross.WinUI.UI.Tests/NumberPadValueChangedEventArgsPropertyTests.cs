// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>NumberPadValueChangedEventArgs</c>.</summary>
public sealed class NumberPadValueChangedEventArgsPropertyTests
{
    /// <summary>The arguments keep what they were made from.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UserChangedAndValue_KeepTheArguments() =>
        await Assert.That(PropertyCheck.Holds(
            Gen.Select(Gen.Bool, Gen.Double.Special, Drawn.Of),
            static input =>
            {
                var (userChanged, value) = input;
                var args = new NumberPadValueChangedEventArgs(userChanged, value);
                return args.UserChanged == userChanged && BitConverter.DoubleToInt64Bits(args.Value) == BitConverter.DoubleToInt64Bits(value);
            })).IsGreaterThan(0);
}
