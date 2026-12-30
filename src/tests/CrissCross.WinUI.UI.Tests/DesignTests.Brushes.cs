// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Markup;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Markup;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the design-time brushes of <see cref="Design"/>.</summary>
public sealed partial class DesignTests
{
    /// <summary>In a designer each kind of element takes the brush and gives it up again; at run time nothing changes.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Show_AppliesOnlyInTheDesigner()
    {
        var brush = new SolidColorBrush(Microsoft.UI.Colors.Red);
        var backgrounds = 0;
        var foregrounds = 0;
        DependencyObject[] elements =
        [
            new ContentControl(),
            new Grid(),
            new Border(),
            new ContentPresenter(),
            new TextBlock(),
            new RichTextBlock(),
            new FontIcon(),
            new Run(),
        ];
        foreach (var element in elements)
        {
            Design.ShowBackground(element, brush, false);
            Design.ShowForeground(element, brush, false);
            Design.ShowBackground(element, brush, true);
            Design.ShowForeground(element, brush, true);
            backgrounds += Background(element) == brush ? 1 : 0;
            foregrounds += Foreground(element) == brush ? 1 : 0;
            Design.ShowBackground(element, null, true);
            Design.ShowForeground(element, null, true);
            backgrounds += Background(element) == brush ? 1 : 0;
            foregrounds += Foreground(element) == brush ? 1 : 0;
        }

        var target = new ContentControl();
        Design.SetBackground(target, brush);
        Design.SetForeground(target, brush);
        var kept = Design.GetBackground(target) == brush && Design.GetForeground(target) == brush && target.Background != brush;

        // Setting a brush on no element is ignored.
        Design.SetBackground(null!, null);
        Design.SetForeground(null!, null);
        var seen = ($"{backgrounds} {foregrounds} {kept} {Design.GetBackground(null!) is null} {Design.GetForeground(null!) is null}");

        await Assert.That(seen).IsEqualTo("4 6 True True True");
    }

    /// <summary>Gets the background of an element.</summary>
    /// <param name="element">The element.</param>
    /// <returns>The brush, or null when the element has none.</returns>
    private static Brush? Background(DependencyObject element) => element switch
    {
        Control control => control.Background,
        Panel panel => panel.Background,
        Border border => border.Background,
        ContentPresenter presenter => presenter.Background,
        _ => null,
    };

    /// <summary>Gets the foreground of an element.</summary>
    /// <param name="element">The element.</param>
    /// <returns>The brush, or null when the element has none.</returns>
    private static Brush? Foreground(DependencyObject element) => element switch
    {
        Control control => control.Foreground,
        TextBlock text => text.Foreground,
        RichTextBlock rich => rich.Foreground,
        ContentPresenter presenter => presenter.Foreground,
        IconElement icon => icon.Foreground,
        TextElement element2 => element2.Foreground,
        _ => null,
    };
}
