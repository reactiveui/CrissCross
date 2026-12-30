// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Windows.Foundation;
using Border = Microsoft.UI.Xaml.Controls.Border;

#if REACTIVE_SHIM
using WrapPanel = CrissCross.Reactive.WinUI.UI.Controls.WrapPanel;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using WrapPanel = CrissCross.WinUI.UI.Controls.WrapPanel;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the sizes that <c>WrapPanel</c> gives its children.</summary>
public sealed partial class WrapPanelPropertyTests
{
    /// <summary>The size of the space for the panel.</summary>
    private const double Space = 100D;

    /// <summary>The size of a child.</summary>
    private const double ChildLength = 40D;

    /// <summary>The fixed size of every child.</summary>
    private const double Fixed = 60D;

    /// <summary>The number of children.</summary>
    private const int ChildCount = 3;

    /// <summary>The number of lines when each child has one to itself.</summary>
    private const double OneToALine = 3D;

    /// <summary>The number of lines, and of children on a line, when two children fit side by side.</summary>
    private const double Pair = 2D;

    /// <summary>Two children on a line and one more below or beside it take two lines of fixed or own size.</summary>
    /// <param name="vertical">Whether the children run downwards.</param>
    /// <param name="fixedSize">Whether every child has the same size.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false, false)]
    [Arguments(false, true)]
    [Arguments(true, false)]
    [Arguments(true, true)]
    public async Task MeasureOverride_WrapsChildrenOfOwnOrFixedSize(bool vertical, bool fixedSize)
    {
        var panel = new WrapPanel { Orientation = vertical ? Orientation.Vertical : Orientation.Horizontal };
        if (fixedSize)
        {
            panel.ItemWidth = Fixed;
            panel.ItemHeight = Fixed;
        }

        for (var index = 0; index < ChildCount; index++)
        {
            panel.Children.Add(new Border { Width = ChildLength, Height = ChildLength });
        }

        panel.Measure(new(Space, Space));
        panel.Arrange(new(0D, 0D, Space, Space));

        // Own sizes put two children on a line, and fixed ones only one.
        var lines = fixedSize ? OneToALine : Pair;
        var item = fixedSize ? Fixed : ChildLength;
        var along = fixedSize ? Fixed : ChildLength * Pair;
        var expected = vertical ? new Size(lines * item, along) : new Size(along, lines * item);

        await Assert.That(panel.DesiredSize.Width).IsEqualTo(Math.Min(expected.Width, Space));
        await Assert.That(panel.DesiredSize.Height).IsEqualTo(Math.Min(expected.Height, Space));
    }
}
