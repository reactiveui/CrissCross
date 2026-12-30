// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <see cref="ContentMarginConverter"/>.</summary>
public sealed partial class ContentMarginConverterPropertyTests
{
    /// <summary>Generates the size of one side.</summary>
    private static readonly Gen<double> Sides = ValidValues.Length;

    /// <summary>The margin applies only where there is content.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_GivesTheMarginOnlyForContent() =>
        await Assert.That((PropertyCheck.Holds(
                Gen.Select(Gen.String.Null(), Gen.Select(Sides, Sides, Sides, Sides, Drawn.Of), Drawn.Of),
                static input =>
                {
                    var (content, (left, top, right, bottom)) = input;
                    var margin = new Thickness(left, top, right, bottom);
                    var result = (Thickness)new ContentMarginConverter().Convert(content, typeof(Thickness), margin, string.Empty);
                    return result.Equals(string.IsNullOrEmpty(content) ? default : margin);
                }) > 0)).IsTrue();
}
