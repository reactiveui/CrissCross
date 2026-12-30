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

/// <summary>Checks the rules of <see cref="ObjectToStringConverter"/>.</summary>
public sealed partial class ObjectToStringConverterPropertyTests
{
    /// <summary>Text stays as it is, and nothing gives empty text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_GivesTheText() =>
        await Assert.That(PropertyCheck.Holds(
            Gen.String.Null(),
            static value => (string)new ObjectToStringConverter().Convert(value, typeof(string), null!, string.Empty) == (value ?? string.Empty)) > 0).IsTrue();
}
