// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Property tests for <see cref="TreeGridGroups"/>.</summary>
public sealed class TreeGridGroupsPropertyTests
{
    /// <summary>Resolving a resolved group changes nothing.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task ResolveIsStable() =>
        await Assert.That(static () => Gen.String.Sample(static title =>
        {
            var group = TreeGridGroups.Resolve(null, title);
            return TreeGridGroups.Resolve(group, title) == group;
        })).ThrowsNothing();
}
