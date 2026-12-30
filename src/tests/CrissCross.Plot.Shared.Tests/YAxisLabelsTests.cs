// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Tests of <see cref="YAxisLabels"/>.</summary>
public sealed class YAxisLabelsTests
{
    /// <summary>Verifies labels with a name and a color are complete.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsComplete_WithANameAndAColor_IsTrue()
    {
        YAxisLabels labels = new(["Phase"], ["#377eb8"]);

        await Assert.That(labels.IsComplete).IsTrue();
    }

    /// <summary>Verifies the default value, which has no lists, is not complete.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsComplete_OfTheDefaultValue_IsFalse()
    {
        YAxisLabels labels = default;

        await Assert.That(labels.IsComplete).IsFalse();
    }
}
