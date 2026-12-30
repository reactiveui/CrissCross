// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Converters;
#else
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Converters;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks a dialog button matches only itself.</summary>
public sealed class ContentDialogButtonEnumToBoolConverterPropertyTests
{
    /// <summary>Verifies the result says whether the two buttons are the same.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_IsTrueOnlyForTheSameButton()
    {
        Gen.Select(Gen.Enum<ContentDialogButton>(), Gen.Enum<ContentDialogButton>(), Drawn.Of).Sample(static (value, parameter) =>
            (bool)new ContentDialogButtonEnumToBoolConverter().Convert(value, typeof(bool), parameter, CultureInfo.InvariantCulture) == (value == parameter));

        await Task.CompletedTask;
    }

    /// <summary>A button that is switched off changes nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ConvertBack_OfFalse_DoesNothing() =>
        await Assert.That(new ContentDialogButtonEnumToBoolConverter().ConvertBack(false, typeof(object), null!, System.Globalization.CultureInfo.InvariantCulture))
            .IsEqualTo(System.Windows.Data.Binding.DoNothing);
}
