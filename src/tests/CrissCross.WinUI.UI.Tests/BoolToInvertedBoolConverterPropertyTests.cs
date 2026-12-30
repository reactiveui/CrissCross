// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <see cref="BoolToInvertedBoolConverter"/>.</summary>
public sealed partial class BoolToInvertedBoolConverterPropertyTests
{
    /// <summary>A truth value is turned around.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_Negates() =>
        await Assert.That((PropertyCheck.Holds(
                Gen.Bool,
                static value => (bool)new BoolToInvertedBoolConverter().Convert(value, typeof(bool), null!, string.Empty) != value) > 0)).IsTrue();
}
