// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows.Input;
using Avalonia.Data;
using Avalonia.Data.Converters;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Converters;
#else
using CrissCross.Avalonia.UI.Converters;
#endif
using static CrissCross.Avalonia.UI.Tests.ConverterContractPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>FirstCommandConverter</c>.</summary>
public sealed class FirstCommandConverterPropertyTests
{
    /// <summary>Checks the first command among the values is chosen.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FirstCommand_IsChosen()
    {
        Gen.Bool.Array[0, 6].Sample(static kinds =>
        {
            var values = new object?[kinds.Length];
            object? first = null;
            for (var i = 0; i < kinds.Length; i++)
            {
                values[i] = kinds[i] ? new Command() : "text";
                first ??= kinds[i] ? values[i] : null;
            }

            var converter = new FirstCommandConverter();
            return ReferenceEquals(converter.Convert(values, typeof(ICommand), null, CultureInfo.InvariantCulture), first)
                && ReferenceEquals(FirstCommandConverter.Instance.Convert(values, typeof(ICommand), null, CultureInfo.InvariantCulture), first);
        });

        await Assert.That(static () => FirstCommandConverter.Instance.Convert(null!, typeof(ICommand), null, CultureInfo.InvariantCulture)).Throws<ArgumentNullException>();
    }
}
