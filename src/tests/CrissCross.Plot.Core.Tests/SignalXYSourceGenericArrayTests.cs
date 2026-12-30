// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks a signal source over two arrays can be given other arrays.</summary>
public sealed class SignalXYSourceGenericArrayTests
{
    /// <summary>Checks new arrays are plotted, and arrays that do not pair up are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetData_PlotsTheNewArrays()
    {
        double[] xs = [1, 2];
        double[] ys = [1, 1];
        DataSources.SignalXYSourceGenericArray<double, double> source = new([0], [0]);

        source.SetData(xs, ys);

        await Assert.That(source.Xs).IsSameReferenceAs(xs);
        await Assert.That(source.Ys).IsSameReferenceAs(ys);
        await Assert.That(() => source.SetData(xs, [1])).Throws<ArgumentException>();
        await Assert.That(() => source.SetData(null!, ys)).Throws<ArgumentNullException>();
        await Assert.That(() => source.SetData(xs, null!)).Throws<ArgumentNullException>();
    }
}
