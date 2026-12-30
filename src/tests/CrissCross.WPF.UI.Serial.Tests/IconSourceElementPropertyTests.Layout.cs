// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Media;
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

/// <summary>Checks the layout of the element.</summary>
public sealed partial class IconSourceElementPropertyTests
{
    /// <summary>The element makes icons for others and refuses to be laid out itself.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Layout_AsksForCreateIconElement()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            const int size = 16;
            IconSourceElement element = new() { Foreground = Brushes.Red };
            try
            {
                element.Measure(new(size, size));
                return false;
            }
            catch (InvalidOperationException)
            {
                return ReferenceEquals(element.Foreground, Brushes.Red);
            }
        }
    }
}
