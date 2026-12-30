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

/// <summary>Examples of the behavior the icons share.</summary>
public sealed class IconElementsTests
{
    /// <summary>Only the first child can be asked for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RequireFirstChild_AcceptsOnlyZero()
    {
        await Assert.That(static () => IconElements.RequireFirstChild(0)).ThrowsNothing();
        await Assert.That(static () => IconElements.RequireFirstChild(1)).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>An icon source element becomes its icon, and other objects are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Coerce_AcceptsIconsOnly()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            SymbolIcon icon = new();
            var kept = ReferenceEquals(IconElements.Coerce(icon, icon), icon) && IconElements.Coerce(icon, null) is null;
            var made = IconElements.Coerce(icon, new IconSourceElement { IconSource = new SymbolIconSource() }) is SymbolIcon;
            try
            {
                _ = IconElements.Coerce(icon, "text");
                return false;
            }
            catch (ArgumentException)
            {
                return kept && made;
            }
        }
    }

    /// <summary>The layout root holds the child and nothing else.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateLayoutRoot_HoldsTheChild()
    {
        FrameworkElement child = new();
        var root = IconElements.CreateLayoutRoot(child);
        await Assert.That(root.Children.Count == 1 && ReferenceEquals(root.Children[0], child) && ReferenceEquals(root.Background, Brushes.Transparent)).IsTrue();
    }
}
