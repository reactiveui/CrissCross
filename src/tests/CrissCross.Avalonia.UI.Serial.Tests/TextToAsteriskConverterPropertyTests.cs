// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using Avalonia.Data;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Converters;
#else
using CrissCross.Avalonia.UI.Converters;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <see cref="TextToAsteriskConverter"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class TextToAsteriskConverterPropertyTests
{
    /// <summary>Checks every character is hidden by the same one, and the text cannot be read back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_HidesEveryCharacter()
    {
        var culture = CultureInfo.InvariantCulture;
        Gen.String.Sample(
            text => (string)TextToAsteriskConverter.Instance.Convert(text, typeof(string), null, culture)! is { } mask
                && mask.Length == text.Length
                && (mask.Length == 0 || !mask.AsSpan().ContainsAnyExcept(mask[0])),
            threads: 1);

        await Assert.That(TextToAsteriskConverter.Instance.Convert(null, typeof(string), null, culture)).IsEqualTo(string.Empty);
        await Assert.That(TextToAsteriskConverter.Instance.ConvertBack(null, typeof(string), null, culture)).IsSameReferenceAs(BindingOperations.DoNothing);
    }
}
