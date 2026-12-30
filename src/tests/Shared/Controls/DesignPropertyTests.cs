// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Markup;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Media;
using Border = Microsoft.UI.Xaml.Controls.Border;
using Control = Microsoft.UI.Xaml.Controls.Control;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using TextBlock = Microsoft.UI.Xaml.Controls.TextBlock;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Markup;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Media;
using Border = Microsoft.UI.Xaml.Controls.Border;
using Control = Microsoft.UI.Xaml.Controls.Control;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using TextBlock = Microsoft.UI.Xaml.Controls.TextBlock;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using CrissCross.Reactive.WPF.UI.Markup;
using Border = System.Windows.Controls.Border;
using Control = System.Windows.Controls.Control;
using Grid = System.Windows.Controls.Grid;
using TextBlock = System.Windows.Controls.TextBlock;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using CrissCross.WPF.UI.Markup;
using Border = System.Windows.Controls.Border;
using Control = System.Windows.Controls.Control;
using Grid = System.Windows.Controls.Grid;
using TextBlock = System.Windows.Controls.TextBlock;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>Design</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class DesignPropertyTests
#else
public sealed partial class DesignPropertyTests
#endif
{
    /// <summary>Verifies the design brushes are kept but not applied outside a designer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Brushes_ApplyOnlyInTheDesigner() =>
        await Assert.That(await UiProperty.Sample(
            static () => new Border(),
            UiValues.AnyColor,
            static (owner, color) =>
            {
                var brush = new SolidColorBrush(color);
                var background = owner.Background;
                Design.SetBackground(owner, brush);
                Design.SetForeground(owner, brush);
                Design.SetBackground(null!, brush);
                Design.SetForeground(null!, brush);
                return ReferenceEquals(Design.GetBackground(owner), brush)
                    && ReferenceEquals(Design.GetForeground(owner), brush)
                    && ReferenceEquals(owner.GetValue(Design.BackgroundProperty), brush)
                    && ReferenceEquals(owner.GetValue(Design.ForegroundProperty), brush)
                    && Design.GetBackground(null!) is null
                    && Design.GetForeground(null!) is null
                    && ReferenceEquals(owner.Background, background);
            })).IsTrue();
}
