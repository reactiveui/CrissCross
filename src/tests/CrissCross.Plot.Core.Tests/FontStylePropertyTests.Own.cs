// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>FontStyle</c>.</summary>
public sealed partial class FontStylePropertyTests
{
    /// <summary>Checks the typeface is of the named family and bold when the style is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Typeface_FollowsTheNameAndWeight()
    {
        var checks = PropertyCheck.Holds(Gen.Bool, static input =>
        {
            var style = new FontStyle { Name = CrissCross.Plot.Fonts.Sans, Bold = input };
            return style.Typeface.FamilyName == style.Name && style.Typeface.IsBold == input;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
