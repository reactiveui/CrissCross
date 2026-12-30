// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks an element that supplies its own child.</summary>
public sealed partial class IconSourceElementPropertyTests
{
    /// <summary>An element with a child of its own has that one visual child and takes the size it is arranged in.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Layout_UsesTheChildASubclassMakes()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Int[1, 100].Sample(
                static size =>
                {
                    Drawing element = new();
                    element.Measure(new(size, size));
                    element.Arrange(new(0, 0, size, size));
                    return VisualTreeHelper.GetChildrenCount(element) == 1
                        && VisualTreeHelper.GetChild(element, 0) is System.Windows.Controls.Grid
                        && element.RenderSize == new System.Windows.Size(size, size);
                },
                threads: 1,
                iter: 10);
            return true;
        }
    }

    /// <summary>An element that draws an empty child.</summary>
    private sealed class Drawing : IconSourceElement
    {
        /// <inheritdoc/>
        protected override UIElement InitializeChildren() => new System.Windows.Controls.Border();
    }
}
