// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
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

/// <summary>Properties of the behavior the icons share.</summary>
public sealed class IconElementsPropertyTests
{
    /// <summary>The largest size drawn.</summary>
    private const int Largest = 500;

    /// <summary>Arranging takes the whole size given, and measuring reports the size of the root.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MeasureAndArrange_FollowTheRoot()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[0, Largest], Gen.Int[0, Largest], Drawn.Of).Sample(
                static (width, height) =>
                {
                    var root = IconElements.CreateLayoutRoot(new FrameworkElement { Width = width, Height = height });
                    System.Windows.Size available = new(Largest, Largest);
                    var measured = IconElements.Measure(root, available);
                    return measured == new System.Windows.Size(width, height) && IconElements.Arrange(root, available) == available;
                },
                threads: 1);
            return true;
        }
    }

    /// <summary>Every index but zero is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RequireFirstChild_RefusesEveryOtherIndex() =>
        await Assert.That(static () => Gen.Int.Where(static index => index != 0).Sample(static index =>
        {
            try
            {
                IconElements.RequireFirstChild(index);
                return false;
            }
            catch (ArgumentOutOfRangeException)
            {
                return true;
            }
        })).ThrowsNothing();
}
