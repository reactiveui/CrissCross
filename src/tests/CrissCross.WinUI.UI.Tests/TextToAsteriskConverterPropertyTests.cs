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

/// <summary>Checks the rules of <see cref="TextToAsteriskConverter"/>.</summary>
public sealed partial class TextToAsteriskConverterPropertyTests
{
    /// <summary>The result is as long as the text and holds only asterisks.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_HidesEveryCharacter() =>
        await Assert.That(PropertyCheck.Holds(
            Gen.String.Null(),
            static value =>
            {
                var result = (string)new TextToAsteriskConverter().Convert(value!, typeof(string), null!, string.Empty);
                return result.Length == (value?.Length ?? 0) && !result.AsSpan().ContainsAnyExcept('*');
            }) > 0).IsTrue();
}
