// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using CsCheck;
using static CrissCross.Reactive.WPF.UI.Tests.BreadcrumbBarPropertyTests;
using Border = System.Windows.Controls.Border;
using Canvas = System.Windows.Controls.Canvas;
using Grid = System.Windows.Controls.Grid;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using CsCheck;
using static CrissCross.WPF.UI.Tests.BreadcrumbBarPropertyTests;
using Border = System.Windows.Controls.Border;
using Canvas = System.Windows.Controls.Canvas;
using Grid = System.Windows.Controls.Grid;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the navigation and click behaviour of <c>BreadcrumbBar</c>.</summary>
public sealed partial class BreadcrumbBarPropertyTests
{
    /// <summary>Verifies every navigation method needs a host name first.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigation_NeedsAHostName()
    {
        var bar = new BreadcrumbBar();
        var type = typeof(Border);
        var unnamed = Fails(() => bar.NavigateTo(type))
            && Fails(() => bar.NavigateTo(type, null))
            && Fails(() => bar.NavigateTo(type, null, null))
            && Fails(() => bar.NavigateTo(new NavigationKeyRequest<RxObject>()))
            && Fails(() => bar.NavigateTo(new NavigationKeyRequest<RxObject>(), CrumbLabel))
            && Fails(() => _ = bar.NavigateBack())
            && Fails(() => _ = bar.NavigateBack(type));
        var untouched = bar.Items.IsEmpty;
        bar.SetupNavigation(Host);
        var empty = bar.NavigateBack() is null;
        var keyed = Fails(() => bar.NavigateTo(new NavigationKeyRequest<RxObject>(), CrumbLabel))
            && Fails(() => _ = bar.NavigateBack(type));
        await Assert.That(unnamed).IsTrue();
        await Assert.That(untouched).IsTrue();
        await Assert.That(empty).IsTrue();
        await Assert.That(keyed).IsTrue();
        await Assert.That(Matches(bar, [typeof(RxObject)])).IsTrue();
    }

    /// <summary>Verifies a click raises the event and runs the command with the item, or else without it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnItemClicked_RaisesTheEventAndRunsTheCommand()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Bool, Gen.Bool, Gen.Int, Gen.String, Drawn.Of).Sample(
                static (items, nothing, index, item) =>
                {
                    var bar = new ExposedBreadcrumbBar();
                    var seen = 0;
                    EventHandler<BreadcrumbBarItemClickedEventArgs> handler = (_, args) =>
                        seen += args.Index == index && ReferenceEquals(args.Item, item)
                            && args.RoutedEvent == BreadcrumbBar.ItemClickedRoutedEvent ? 1 : 0;
                    bar.ItemClicked += handler;
                    bar.ExposedOnItemClicked(item, index);
                    var command = new SelectiveCommand(items, nothing);
                    bar.Command = command;
                    bar.ExposedOnItemClicked(item, index);
                    bar.ItemClicked -= handler;
                    bar.ExposedOnItemClicked(item, index);
                    object? ran = items ? item : null;
                    const int Raised = 2;
                    return seen == Raised && command.Executions.Count == (items || nothing ? Raised : 0)
                        && command.Executions.TrueForAll(parameter => ReferenceEquals(parameter, ran));
                },
                iter: Cases,
                threads: 1);
            return true;
        }
    }
}
