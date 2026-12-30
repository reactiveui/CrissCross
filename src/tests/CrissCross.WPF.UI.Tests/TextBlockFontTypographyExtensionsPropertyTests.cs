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

/// <summary>Checks <c>TextBlockFontTypographyExtensions</c>.</summary>
public sealed class TextBlockFontTypographyExtensionsPropertyTests
{
    /// <summary>Verifies each typography names its style, and a number that is no typography is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToResourceValue_NamesTheStyle()
    {
        Gen.Enum<FontTypography>().Sample(static typography => typography.ToResourceValue() == $"{typography}TextBlockStyle");
        Gen.Int.Where(static value => !Enum.IsDefined((FontTypography)value)).Sample(static value =>
        {
            try
            {
                _ = ((FontTypography)value).ToResourceValue();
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
