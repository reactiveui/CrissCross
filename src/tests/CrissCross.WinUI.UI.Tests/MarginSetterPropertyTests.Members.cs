// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml;
#if REACTIVE_SHIM
using MarginSetter = CrissCross.Reactive.WinUI.UI.MarginSetter;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using MarginSetter = CrissCross.WinUI.UI.MarginSetter;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>MarginSetter</c>.</summary>
public sealed class MarginSetterPropertyTests
{
    /// <summary>A panel with a margin for its items gives it to each of them when it loads; other objects are left alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MarginChangedCallback_GivesTheMarginToTheItems() =>
        await Assert.That(await ShownSamples.Sample(
            Gen.Select(Gen.Int[0, 9], Gen.Int[0, 4], Drawn.Of),
            static (host, input) =>
            {
                var (margin, count) = input;
                var panel = new Microsoft.UI.Xaml.Controls.StackPanel();
                for (var index = 0; index < count; index++)
                {
                    panel.Children.Add(new Microsoft.UI.Xaml.Controls.Border());
                }

                MarginSetter.MarginChangedCallback(new(), null!);
                MarginSetter.SetMargin(panel, new(margin));
                host.Children.Add(panel);
                host.UpdateLayout();
                return MarginSetter.GetMargin(panel) == new Thickness(margin);
            })).IsTrue();

    /// <summary>A margin attached to an element that is not a panel changes no margin when it loads.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MarginProperty_OnAnElementThatIsNotAPanel_IsIgnored()
    {
        const int Elements = 10;
        List<int> margins = [];
        Gen.Int[1, 9].Sample(margins.Add, iter: Elements, threads: 1);
        var host = new Microsoft.UI.Xaml.Controls.StackPanel();
        List<Microsoft.UI.Xaml.Controls.Border> elements = [];
        foreach (var margin in margins)
        {
            var element = new Microsoft.UI.Xaml.Controls.Border { Child = new Microsoft.UI.Xaml.Controls.Border() };
            element.SetValue(MarginSetter.MarginProperty, new Thickness(margin));
            elements.Add(element);
            host.Children.Add(element);
        }

        var changed = 0;
        await TestWindow.Show(host, () =>
        {
            foreach (var element in elements)
            {
                changed += element.Margin == default && ((FrameworkElement)element.Child).Margin == default ? 0 : 1;
            }
        });

        await Assert.That(changed).IsEqualTo(0);
    }
}
