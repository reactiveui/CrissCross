// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Animations;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Converters;
using CrissCross.Reactive.WPF.UI.Designer;
using CrissCross.Reactive.WPF.UI.Hardware;
using CsCheck;
using Button = System.Windows.Controls.Button;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Animations;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Converters;
using CrissCross.WPF.UI.Designer;
using CrissCross.WPF.UI.Hardware;
using CsCheck;
using Button = System.Windows.Controls.Button;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>MarginSetter</c>.</summary>
public sealed partial class MarginSetterPropertyTests
{
    /// <summary>The most values used in one sample.</summary>
    internal const int Most = 6;

    /// <summary>Verifies a panel gives its margin to every child once loaded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MarginSetter_GivesChildrenTheMargin()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[0, Most], Gen.Int[0, Most], Drawn.Of).Sample(
                static (margin, children) =>
                {
                    var panel = new System.Windows.Controls.StackPanel();
                    for (var i = 0; i < children; i++)
                    {
                        _ = panel.Children.Add(new System.Windows.Controls.Border());
                    }

                    var thickness = new Thickness(margin);
                    MarginSetter.SetMargin(panel, thickness);
                    MarginSetter.MarginChangedCallback(thickness, default);
                    panel.RaiseEvent(new(FrameworkElement.LoadedEvent));
                    var given = MarginSetter.GetMargin(panel) == thickness;
                    foreach (FrameworkElement child in panel.Children)
                    {
                        given &= child.Margin == thickness;
                    }

                    return given;
                },
                iter: 20,
                threads: 1);
            return true;
        }
    }
}
