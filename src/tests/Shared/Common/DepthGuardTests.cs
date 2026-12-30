// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="DepthGuard"/>.</summary>
public sealed class DepthGuardTests
{
    /// <summary>A depth no stack can hold.</summary>
    private const int ImpossibleDepth = 10_000_000;

    /// <summary>A depth every stack holds.</summary>
    private const int ShallowDepth = 100;

    /// <summary>Checks a shallow depth is allowed and an impossible one is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Ensure_RefusesWhatTheStackCannotHold()
    {
        await Assert.That(DepthGuard.CanReach(ShallowDepth)).IsTrue();
        await Assert.That(DepthGuard.CanReach(ImpossibleDepth)).IsFalse();
        await Assert.That(static () => DepthGuard.Ensure(ShallowDepth)).ThrowsNothing();
        await Assert.That(static () => DepthGuard.Ensure(ImpossibleDepth)).Throws<InvalidDataException>();
    }
}
