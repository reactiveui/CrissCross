// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls.Primitives;
using System.Windows.Input;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using CsCheck;
using Window = System.Windows.Window;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using CsCheck;
using Window = System.Windows.Window;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks how a shown <c>BreadcrumbBar</c> marks the end of its trail.</summary>
public sealed partial class BreadcrumbBarPropertyTests
{
    /// <summary>Verifies only the last crumb is marked as crumbs come and go, and clicking one reports its place.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShownBar_MarksOnlyTheLastCrumb()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var bar = new BreadcrumbBar();
            var window = new Window { Content = bar, ShowInTaskbar = false };
            window.Show();
            window.UpdateLayout();
            var clicked = -1;
            bar.ItemClicked += (_, args) => clicked = args.Index;
            Gen.Int[1, 4].Array[1, 4].Sample(
                steps =>
                {
                    foreach (var size in steps)
                    {
                        while (bar.Items.Count < size)
                        {
                            _ = bar.Items.Add($"crumb {bar.Items.Count}");
                            window.UpdateLayout();
                        }

                        while (bar.Items.Count > size)
                        {
                            bar.Items.RemoveAt(bar.Items.Count - 1);
                            window.UpdateLayout();
                        }

                        if (!OnlyTheLastIsMarked(bar))
                        {
                            return false;
                        }
                    }

                    ((ICommand)bar.TemplateButtonCommand).Execute(bar.Items[^1]);
                    var placed = clicked == bar.Items.Count - 1;
                    bar.Items.Clear();
                    window.UpdateLayout();
                    return placed;
                },
                iter: 10,
                threads: 1);
            window.Content = null;
            window.UpdateLayout();
            _ = bar.Items.Add("after");
            window.Close();
            return true;
        }
    }

    /// <summary>Checks the generated crumbs of a bar.</summary>
    /// <param name="bar">The bar.</param>
    /// <returns>True when the last crumb, and no other, is marked.</returns>
    private static bool OnlyTheLastIsMarked(BreadcrumbBar bar)
    {
        if (bar.ItemContainerGenerator.Status != GeneratorStatus.ContainersGenerated)
        {
            return false;
        }

        for (var i = 0; i < bar.Items.Count; i++)
        {
            if (bar.ItemContainerGenerator.ContainerFromIndex(i) is not BreadcrumbBarItem crumb || crumb.IsLast != (i == bar.Items.Count - 1))
            {
                return false;
            }
        }

        return true;
    }
}
