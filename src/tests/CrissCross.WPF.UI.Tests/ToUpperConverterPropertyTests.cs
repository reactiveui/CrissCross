// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Converters;
#else
using CrissCross.WPF.UI.Converters;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks text changes case.</summary>
public sealed class ToUpperConverterPropertyTests
{
    /// <summary>Verifies text changes case and nothing stays nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_ChangesTheCase()
    {
        Gen.String.Sample(static text =>
        {
            var converter = new ToUpperConverter();
            return string.Equals((string?)converter.Convert(text, typeof(string), null, CultureInfo.InvariantCulture), text.ToUpperInvariant(), StringComparison.Ordinal)
                && converter.Convert(null, typeof(string), null, CultureInfo.InvariantCulture) is null
                && ReferenceEquals(converter.ConvertBack(text, typeof(string), null!, CultureInfo.InvariantCulture), text);
        });

        await Task.CompletedTask;
    }

    /// <summary>A value whose text is nothing converts to nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_AValueWithoutText_GivesNothing() =>
        await Assert.That(new ToUpperConverter().Convert(new Mute(null!), typeof(string), null, CultureInfo.InvariantCulture)).IsNull();

    /// <summary>A value whose text is nothing.</summary>
    /// <param name="text">The text, which a careless type may leave unset.</param>
    private sealed class Mute(string text)
    {
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override string ToString() => text;
    }
}
