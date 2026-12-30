// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using BreadcrumbBar = CrissCross.Reactive.WinUI.UI.Controls.BreadcrumbBar;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using BreadcrumbBar = CrissCross.WinUI.UI.Controls.BreadcrumbBar;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the items and the clicks of <see cref="BreadcrumbBar"/> in a window.</summary>
public sealed partial class BreadcrumbBarTests
{
    /// <summary>The first item.</summary>
    private const string First = "Home";

    /// <summary>The last item.</summary>
    private const string Last = "Docs";

    /// <summary>Only the last container is marked as last, also after the items change.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Containers_MarkTheLastItem()
    {
        var seen = string.Empty;
        var bar = new BreadcrumbBar();
        bar.Items.Add(First);
        var own = new BreadcrumbBarItem { Content = Last };
        bar.Items.Add(own);
        await TestWindow.Show(bar, async () =>
        {
            _ = await TestWindow.WaitUntil(() => bar.ContainerFromIndex(1) is not null);
            var before = Marks(bar);
            bar.Items.Add("More");
            _ = await TestWindow.WaitUntil(() => bar.ContainerFromIndex(bar.Items.Count - 1) is not null);
            var grown = Marks(bar);
            bar.Items.RemoveAt(bar.Items.Count - 1);
            _ = await TestWindow.WaitUntil(() => Marks(bar) == before);
            var shrunk = Marks(bar);
            bar.Items.Clear();
            seen = $"{before}|{grown}|{shrunk}";
        });

        await Assert.That(seen).IsEqualTo("False True|False False True|False True");
    }

    /// <summary>A click tells the handlers and runs the command with the item, or without it.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task TemplateButtonCommand_TellsTheHandlersAndTheCommand()
    {
        var seen = string.Empty;
        var bar = new BreadcrumbBar();
        bar.Items.Add(First);
        bar.Items.Add(Last);
        await TestWindow.Show(bar, async () =>
        {
            _ = await TestWindow.WaitUntil(() => bar.ContainerFromIndex(1) is not null);
            List<string> heard = [];
            bar.ItemClicked += (_, args) => heard.Add($"{args.Item}@{args.Index}");
            Run(bar, bar.ContainerFromIndex(1));
            bar.Command = new Recorder(heard, true);
            Run(bar, First);
            bar.Command = new Recorder(heard, false);
            Run(bar, Last);
            bar.SetupNavigation("crumbs");
            Run(bar, new BreadcrumbBarItem());
            Run(bar, "absent");
            seen = string.Join(" ", heard);
        });

        await Assert.That(seen).Contains("Docs@1 Home@0 run Home Docs@1 run  ");
    }

    /// <summary>Navigation needs a host name, and going back without items goes nowhere.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Navigation_NeedsAHost()
    {
        var bar = new BreadcrumbBar();
        var refused = 0;
        foreach (var navigate in (Action[])[() => bar.NavigateTo(typeof(string)), () => bar.NavigateBack(), () => bar.NavigateTo(typeof(string), "contract", null)])
        {
            try
            {
                navigate();
            }
            catch (InvalidOperationException)
            {
                refused++;
            }
        }

        bar.SetupNavigation("crumbs");
        var seen = ($"{refused} {bar.NavigateBack() is null} {bar.Command is null}");

        await Assert.That(seen).IsEqualTo("3 True True");
    }

    /// <summary>Gets which containers are marked as last.</summary>
    /// <param name="bar">The bar.</param>
    /// <returns>The marks.</returns>
    private static string Marks(BreadcrumbBar bar)
    {
        List<bool> marks = [];
        for (var i = 0; i < bar.Items.Count; i++)
        {
            marks.Add(bar.ContainerFromIndex(i) is BreadcrumbBarItem { IsLast: true });
        }

        return string.Join(" ", marks);
    }

    /// <summary>Runs the command of the template buttons.</summary>
    /// <param name="bar">The bar.</param>
    /// <param name="parameter">The parameter.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Run(BreadcrumbBar bar, object parameter) => ((ICommand)bar.TemplateButtonCommand).Execute(parameter);

    /// <summary>A command that records its runs.</summary>
    /// <param name="heard">The record.</param>
    /// <param name="takesItems">Whether it takes a parameter.</param>
    private sealed class Recorder(List<string> heard, bool takesItems) : ICommand
    {
        /// <inheritdoc />
        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => takesItems || parameter is null;

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Execute(object? parameter) => heard.Add($"run {parameter}");
    }
}
