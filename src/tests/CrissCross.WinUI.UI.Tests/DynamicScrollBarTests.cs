// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls.Primitives;
#if REACTIVE_SHIM
using DynamicScrollBar = CrissCross.Reactive.WinUI.UI.Controls.DynamicScrollBar;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using DynamicScrollBar = CrissCross.WinUI.UI.Controls.DynamicScrollBar;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks a shown <see cref="DynamicScrollBar"/> and the scroll bar inside it.</summary>
public sealed partial class DynamicScrollBarTests
{
    /// <summary>The lowest value.</summary>
    private const double Low = 10D;

    /// <summary>The highest value.</summary>
    private const double High = 200D;

    /// <summary>A value between them.</summary>
    private const double Middle = 50D;

    /// <summary>A later value.</summary>
    private const double Later = 75D;

    /// <summary>The range is copied to the inner bar, its value comes back, and a new template takes over.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Parts_ShareTheRange()
    {
        var bar = new DynamicScrollBar();
        var copied = new RangeValues(0D, 0D, 0D);
        var returned = 0D;
        var replaced = false;
        await TestWindow.Show(bar, () =>
        {
            var part = TestWindow.Find<ScrollBar>(bar, "PART_ScrollBar")!;
            bar.Maximum = High;
            bar.Minimum = Low;
            bar.Value = Middle;
            copied = new (part.Minimum, part.Maximum, part.Value);
            part.Value = Later;
            returned = bar.Value;

            var template = bar.Template;
            bar.Template = new();
            _ = bar.ApplyTemplate();
            bar.Template = template;
            _ = bar.ApplyTemplate();
            bar.UpdateLayout();
            replaced = TestWindow.Find<ScrollBar>(bar, "PART_ScrollBar") is { } next && !ReferenceEquals(next, part) && DoubleComparison.AreClose(next.Value, Later);
        });

        await Assert.That(copied).IsEqualTo(new (Low, High, Middle));
        await Assert.That(returned).IsEqualTo(Later);
        await Assert.That(replaced).IsTrue();
    }
}
