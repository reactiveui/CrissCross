// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.Maui.Hosting;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of RegisterExtensions.</summary>
public sealed class RegisterExtensionsPropertyTests
{
    /// <summary>The largest number of registrations.</summary>
    private const int Registrations = 4;

    /// <summary>Checks registering any number of times returns the same builder, and a builder is required.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UseCrissCrossPlot_ReturnsTheBuilder()
    {
        var times = Gen.Int[1, Registrations];

        times.Sample(
            static count =>
            {
                var builder = MauiApp.CreateBuilder();
                var isSame = true;
                for (var i = 0; i < count; i++)
                {
                    isSame &= ReferenceEquals(builder.UseCrissCrossPlot(), builder);
                }

                return isSame;
            },
            iter: Registrations,
            threads: 1);

        await Assert.That(static () => ((MauiAppBuilder)null!).UseCrissCrossPlot()).Throws<ArgumentNullException>();
    }
}
