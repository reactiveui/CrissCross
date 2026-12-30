// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="TreeGridGroups"/>.</summary>
public sealed class TreeGridGroupsTests
{
    /// <summary>Checks a set group wins and the title is used otherwise.</summary>
    /// <param name="group">The set group.</param>
    /// <param name="title">The title.</param>
    /// <param name="expected">The group.</param>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    [Arguments("Set", "Title", "Set")]
    [Arguments("", "  The Title ", "the title")]
    [Arguments(null, null, "")]
    public async Task Resolve_UsesTheTitleWithoutAGroup(string? group, string? title, string expected) =>
        await Assert.That(TreeGridGroups.Resolve(group, title)).IsEqualTo(expected);
}
