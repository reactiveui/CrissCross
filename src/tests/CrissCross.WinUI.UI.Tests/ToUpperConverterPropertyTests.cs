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

/// <summary>Checks the rules of <see cref="ToUpperConverter"/>.</summary>
public sealed partial class ToUpperConverterPropertyTests
{
    /// <summary>Every letter becomes upper case and nothing else changes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_MakesUpperCase() =>
        await Assert.That(PropertyCheck.Holds(
            Gen.Char[' ', '~'].Array[0, 40],
            static characters =>
            {
                const int Letters = 26;
                const int CaseShift = -32;
                var expected = Array.ConvertAll(characters, static c => (uint)(c - 'a') < Letters ? (char)(c + CaseShift) : c);
                var result = (string?)new ToUpperConverter().Convert(new string(characters), typeof(string), null, string.Empty);
                return result == new string(expected);
            }) > 0).IsTrue();
}
