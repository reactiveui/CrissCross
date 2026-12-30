// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how a picture stays square.</summary>
public sealed partial class PersonPictureTests
{
    /// <summary>The first width.</summary>
    private const double Wide = 40D;

    /// <summary>The first height.</summary>
    private const double Tall = 30D;

    /// <summary>The second width.</summary>
    private const double Wider = 60D;

    /// <summary>The second height, the smaller side.</summary>
    private const double Side = 50D;

    /// <summary>A size that did not change leaves the picture alone, and a new one squares it.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Square_OnlyForANewSize_SetsBothSides()
    {
        using var picture = new PersonPicture();

        picture.Square(new(Wide, Tall), new(Wide, Tall));
        var same = double.IsNaN(picture.Width) && double.IsNaN(picture.Height);
        picture.Square(new(Wide, Tall), new(Wider, Side));

        await Assert.That($"{same} {picture.Width} {picture.Height}").IsEqualTo($"True {Side} {Side}");
    }
}
