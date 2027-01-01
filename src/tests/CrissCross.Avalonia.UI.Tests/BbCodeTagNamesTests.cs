// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="BbCodeTagNames"/>.</summary>
public sealed class BbCodeTagNamesTests
{
    /// <summary>A known name is lowered to one shared string.</summary>
    /// <param name="written">The name as written.</param>
    /// <param name="expected">The lower-case name.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("B", "b")]
    [Arguments("*", "*")]
    [Arguments("H2", "h2")]
    [Arguments("URL", "url")]
    [Arguments("NoParse", "noparse")]
    public async Task Lower_SharesKnownNames(string written, string expected)
    {
        var first = BbCodeTagNames.Lower(written);

        await Assert.That(first).IsEqualTo(expected);
        await Assert.That(ReferenceEquals(first, BbCodeTagNames.Lower(written))).IsTrue();
    }

    /// <summary>Any other name, however long, is lowered too.</summary>
    /// <param name="written">The name as written.</param>
    /// <param name="expected">The lower-case name.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("Q", "q")]
    [Arguments("ZZ", "zz")]
    [Arguments("Widget", "widget")]
    [Arguments("ALongNameThatIsNotKnownToAnyone", "alongnamethatisnotknowntoanyone")]
    public async Task Lower_LowersOtherNames(string written, string expected) =>
        await Assert.That(BbCodeTagNames.Lower(written)).IsEqualTo(expected);
}
