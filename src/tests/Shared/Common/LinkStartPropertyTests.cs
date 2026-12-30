// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>CsCheck properties for <see cref="LinkStart"/>.</summary>
public sealed class LinkStartPropertyTests
{
    /// <summary>Any text starts at most once, and only as the absolute form of that address.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Open_StartsOnlyTheAbsoluteFormOfTheAddress() =>
        await Assert.That(static () => Gen.OneOf(Gen.String, Gen.String[Gen.Char.AlphaNumeric, 1, 8].Select(static host => $"https://{host}")).Sample(static address =>
        {
            var started = 0;
            var matches = true;
            LinkStart.Open(
                address,
                info =>
                {
                    started++;
                    matches = Uri.TryCreate(address, UriKind.Absolute, out var uri) && info.FileName == uri.AbsoluteUri;
                },
                "test");
            return started <= 1 && matches;
        })).ThrowsNothing();
}
