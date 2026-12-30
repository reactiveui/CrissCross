// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Markup;
#else
using CrissCross.WPF.UI.Markup;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Takes both sides of the choices in <c>Design</c>.</summary>
public sealed partial class DesignPropertyTests
{
    /// <summary>A type without a brush property of that name is told about it only if it asks to be.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Mirror_TellsOnlyADesignTarget()
    {
        SolidColorBrush brush = new(Colors.Red);
        SolidColorBrush other = new(Colors.Blue);
        Design.Mirror(other, "Background", brush, true);
        System.Windows.Controls.Border border = new();
        Design.Mirror(border, "Background", brush, true);
        await Assert.That(other.Color == Colors.Blue && ReferenceEquals(border.Background, brush)).IsTrue();
    }
}
