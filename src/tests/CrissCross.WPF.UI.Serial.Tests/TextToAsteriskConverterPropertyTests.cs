// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Data;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Converters;
#else
using CrissCross.WPF.UI.Converters;
#endif
using TextToAsteriskConverter = CrissCross.
#if REACTIVELIST_REACTIVE
    Reactive.
#endif
    WPF.UI.Converters.TextToAsteriskConverter;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks text is masked.</summary>
public sealed class TextToAsteriskConverterPropertyTests
{
    /// <summary>Verifies there is one asterisk for each character.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_MasksEveryCharacter()
    {
        Gen.String.Sample(static text =>
        {
            var converter = new TextToAsteriskConverter();
            var masked = (string)converter.Convert(text, typeof(string), null!, CultureInfo.InvariantCulture);
            return masked.Length == text.Length && masked.AsSpan().IndexOfAnyExcept('*') < 0
                && ((string)converter.Convert(null!, typeof(string), null!, CultureInfo.InvariantCulture)).Length == 0
                && converter.ConvertBack(masked, typeof(string), null!, CultureInfo.InvariantCulture) == Binding.DoNothing;
        });

        await Task.CompletedTask;
    }

    /// <summary>Text that is nothing converts to nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_WithoutAValue_GivesNoText()
    {
        var hidden = new TextToAsteriskConverter().Convert(null!, typeof(string), null!, null!);
        await Assert.That(hidden is string { Length: 0 }).IsTrue();
    }

    /// <summary>A value whose text is nothing hides as no text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_AValueWithoutText_GivesNoText() =>
        await Assert.That(new TextToAsteriskConverter().Convert(new Mute(null!), typeof(string), null!, CultureInfo.InvariantCulture) is string { Length: 0 }).IsTrue();

    /// <summary>A value whose text is nothing.</summary>
    /// <param name="text">The text, which a careless type may leave unset.</param>
    private sealed class Mute(string text)
    {
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override string ToString() => text;
    }
}
