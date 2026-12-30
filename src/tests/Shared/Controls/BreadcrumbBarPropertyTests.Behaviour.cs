// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml.Controls;
using Border = Microsoft.UI.Xaml.Controls.Border;
using BreadcrumbBar = CrissCross.Reactive.WinUI.UI.Controls.BreadcrumbBar;
using BreadcrumbBarItem = CrissCross.Reactive.WinUI.UI.Controls.BreadcrumbBarItem;
using BreadcrumbBarItemClickedEventArgs = CrissCross.Reactive.WinUI.UI.Controls.BreadcrumbBarItemClickedEventArgs;
using Canvas = Microsoft.UI.Xaml.Controls.Canvas;
using Grid = Microsoft.UI.Xaml.Controls.Grid;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml.Controls;
using Border = Microsoft.UI.Xaml.Controls.Border;
using BreadcrumbBar = CrissCross.WinUI.UI.Controls.BreadcrumbBar;
using BreadcrumbBarItem = CrissCross.WinUI.UI.Controls.BreadcrumbBarItem;
using BreadcrumbBarItemClickedEventArgs = CrissCross.WinUI.UI.Controls.BreadcrumbBarItemClickedEventArgs;
using Canvas = Microsoft.UI.Xaml.Controls.Canvas;
using Grid = Microsoft.UI.Xaml.Controls.Grid;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows.Controls;
using CrissCross.Reactive.WPF.UI.Controls;
using Border = System.Windows.Controls.Border;
using Canvas = System.Windows.Controls.Canvas;
using Grid = System.Windows.Controls.Grid;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows.Controls;
using CrissCross.WPF.UI.Controls;
using Border = System.Windows.Controls.Border;
using Canvas = System.Windows.Controls.Canvas;
using Grid = System.Windows.Controls.Grid;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the navigation and click behaviour of <c>BreadcrumbBar</c>.</summary>
public sealed partial class BreadcrumbBarPropertyTests
{
    /// <summary>The number of generated cases that each build a bar.</summary>
    internal const int Cases = 25;

    /// <summary>A navigation host name that nothing registers.</summary>
    internal const string Host = "BreadcrumbBarPropertyTests";

    /// <summary>The label of a named crumb.</summary>
    internal const string CrumbLabel = "Label";

    /// <summary>The number of page types.</summary>
    private const int Pages = 3;

    /// <summary>Verifies navigating adds a crumb, or cuts the trail back to an existing one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigateTo_KeepsOneTrailOfTypes()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[0, Pages - 1], Gen.Bool, Drawn.Of).Array[1, Cases].Sample(
                static visits =>
                {
                    Type[] types = [typeof(Border), typeof(Grid), typeof(Canvas)];
                    var bar = new ExposedBreadcrumbBar();
                    bar.SetupNavigation(Host);
                    List<Type> trail = [];
                    foreach (var (page, named) in visits)
                    {
                        var type = types[page];
                        var label = named ? CrumbLabel : null;

                        // No navigation host is registered, so the navigation itself fails after the trail is updated.
                        var failed = named
                            ? Fails(() => bar.NavigateTo(type, null, null, label))
                            : Fails(() => bar.NavigateTo(type));
                        var at = trail.IndexOf(type);
                        if (at < 0)
                        {
                            trail.Add(type);
                        }
                        else
                        {
                            trail.RemoveRange(at + 1, trail.Count - at - 1);
                        }

                        if (!failed || !Matches(bar, trail))
                        {
                            return false;
                        }
                    }

                    // Clicking a crumb navigates back to its type.
                    var clicked = Fails(() => bar.ExposedOnItemClicked(bar.Items[0]!, 0));
                    bar.ExposedOnItemClicked(new(), 0);
                    return clicked && Matches(bar, [trail[0]]);
                },
                iter: Cases,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies navigating adds a crumb after items that are not crumbs, and keeps them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigateTo_AfterAnItemThatIsNotACrumb_KeepsItAndAddsACrumb()
    {
        var bar = new ExposedBreadcrumbBar();
        bar.SetupNavigation(Host);
        bar.Items.Insert(0, "plain");
        var failed = Fails(() => bar.NavigateTo(typeof(Border)));
        await Assert.That(failed && bar.Items.Count == 1 + 1 && bar.Items[1] is BreadcrumbBarItem { NavigationType: { } type } && type == typeof(Border)).IsTrue();
    }

    /// <summary>Verifies only breadcrumb items are their own containers.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Containers_AreBreadcrumbItems() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ExposedBreadcrumbBar(),
            Gen.String,
            static (bar, text) =>
                bar.ExposedContainer() is BreadcrumbBarItem container
                && bar.ExposedIsOwnContainer(container)
                && !bar.ExposedIsOwnContainer(text))).IsTrue();

    /// <summary>Checks an action is refused because no host is named or registered.</summary>
    /// <param name="action">The action.</param>
    /// <returns>True when the action is refused.</returns>
    internal static bool Fails(Action action)
    {
        try
        {
            action();
            return false;
        }
        catch (Exception exception) when (exception is InvalidOperationException or KeyNotFoundException
            or System.Reflection.TargetInvocationException { InnerException: InvalidOperationException or KeyNotFoundException })
        {
            return true;
        }
    }

    /// <summary>Checks the crumbs match a trail of types.</summary>
    /// <param name="bar">The bar.</param>
    /// <param name="trail">The expected types.</param>
    /// <returns>True when they match.</returns>
    internal static bool Matches(ItemsControl bar, List<Type> trail)
    {
        if (bar.Items.Count != trail.Count)
        {
            return false;
        }

        for (var i = 0; i < trail.Count; i++)
        {
            if (bar.Items[i] is not BreadcrumbBarItem item || item.NavigationType != trail[i])
            {
                return false;
            }
        }

        return true;
    }
}
