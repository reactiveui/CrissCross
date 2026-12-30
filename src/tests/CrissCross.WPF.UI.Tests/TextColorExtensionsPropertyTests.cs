// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Extensions;
#else
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Extensions;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>TextColorExtensions</c>.</summary>
public sealed class TextColorExtensionsPropertyTests
{
    /// <summary>Verifies each color names its brush, and a number that is no color is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToResourceValue_NamesTheBrush()
    {
        Gen.Enum<TextColor>().Sample(static color => color.ToResourceValue() == $"TextFillColor{color}Brush");
        Gen.Int.Where(static value => !Enum.IsDefined((TextColor)value)).Sample(static value =>
        {
            try
            {
                _ = ((TextColor)value).ToResourceValue();
                return false;
            }
            catch (ArgumentOutOfRangeException)
            {
                return true;
            }
        });
        await Task.CompletedTask;
    }
}
