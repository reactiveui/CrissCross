// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>HorizontalAlignmentExtensions</c>.</summary>
public sealed class HorizontalAlignmentExtensionsPropertyTests
{
    /// <summary>Checks each alignment becomes the text alignment of the same name, and an unknown one is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToSKTextAlign_KeepsTheName()
    {
        var checks = PropertyCheck.Holds(Gen.Int[-Two, Six], static input =>
        {
            var alignment = (HorizontalAlignment)input;
            return Enum.IsDefined(alignment)
                ? string.Equals(alignment.ToSKTextAlign().ToString(), alignment.ToString(), StringComparison.Ordinal)
                : Refuses<NotSupportedException>(() => _ = alignment.ToSKTextAlign());
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
