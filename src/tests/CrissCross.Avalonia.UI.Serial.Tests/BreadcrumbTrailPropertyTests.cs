// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CsCheck;
using ReactiveUI.Primitives;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using Button = Avalonia.Controls.Button;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the items of a breadcrumb bar: loading them, clicking them and what each click tells.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class BreadcrumbTrailPropertyTests
{
    /// <summary>The most items on a bar.</summary>
    private const int Most = 5;

    /// <summary>The number of samples, each of which shows a window.</summary>
    private const int Samples = 30;

    /// <summary>The mouse buttons pressed on an item.</summary>
    private const int Buttons = 2;

    /// <summary>Checks a shown bar is loaded, then unloaded when its window closes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShownBar_IsLoadedAndUnloaded()
    {
        Gen.Int[1, Most].Sample(
            static showings =>
            {
                var bar = new BreadcrumbBar();
                var loaded = 0;
                var unloaded = 0;
                bar.Loaded += (_, _) => loaded++;
                bar.Unloaded += (_, _) => unloaded++;
                for (var i = 0; i < showings; i++)
                {
                    Show(bar);
                }

                return loaded == showings && unloaded == showings;
            },
            iter: Samples,
            threads: 1);

        await Assert.That(new BreadcrumbBar().IsLoaded).IsFalse();
    }

    /// <summary>Checks clicking an item tells its item and position, and runs the command with whatever it accepts.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClickedItem_IsReported()
    {
        Gen.Select(Gen.Int[1, Most], Gen.Int[0, Most - 1], Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (count, chosen, hasCommand, takesItem, takesNothing) => Clicks(count, chosen % count, hasCommand, takesItem, takesNothing),
            iter: Samples,
            threads: 1);

        await Assert.That(Clicks(1, 0, true, false, true)).IsTrue();
    }

    /// <summary>Puts a bar in a window and takes it out again.</summary>
    /// <param name="bar">The bar.</param>
    private static void Show(BreadcrumbBar bar)
    {
        using ControlHost host = new(bar);
        host.Window.Content = null;
        Dispatcher.UIThread.RunJobs();
    }

    /// <summary>Clicks one item of a shown bar.</summary>
    /// <param name="count">The number of items.</param>
    /// <param name="chosen">The item to click.</param>
    /// <param name="hasCommand">Whether the bar has a command.</param>
    /// <param name="takesItem">Whether the command accepts the item.</param>
    /// <param name="takesNothing">Whether the command accepts no parameter.</param>
    /// <returns><see langword="true"/> when the event and the command heard it.</returns>
    private static bool Clicks(int count, int chosen, bool hasCommand, bool takesItem, bool takesNothing)
    {
        var bar = new ExposedBar();
        for (var i = 0; i < count; i++)
        {
            _ = bar.Items.Add($"item{i}");
        }

        var runs = new List<object?>();
        if (hasCommand)
        {
            bar.Command = new Accepting(runs, parameter => parameter is null ? takesNothing : takesItem);
        }

        var heard = new List<Drawn<object, int>>();
        bar.ItemClicked += (_, e) => heard.Add(Drawn.Of(e.Item, e.Index));
        var routed = new List<RoutedEventArgs>();
        bar.AddHandler(BreadcrumbBar.ItemClickedEvent, new EventHandler<RoutedEventArgs>((_, e) => routed.Add(e)));
        using ControlHost host = new(bar);
        var item = (BreadcrumbBarItem)bar.ContainerFromIndex(chosen)!;
        host.Click(item);
        host.Click(item, MouseButton.Right);
        var expected = !hasCommand || (!takesItem && !takesNothing) ? 0 : 1;
        return Every.One(
            IsItem(heard, chosen),
            routed.Count == 1,
            runs.Count == expected,
            expected == 0 || (takesItem ? runs[0] is string : runs[0] is null),
            bar.Containers == count,
            bar.Releases == Buttons,
            bar.Clicks == 1,
            bar.Key == typeof(BreadcrumbBar),
            ((System.Windows.Input.ICommand)bar.TemplateButtonCommand).CanExecute(null));
    }

    /// <summary>Determines whether one click was heard, for the item at a position.</summary>
    /// <param name="heard">The clicks heard.</param>
    /// <param name="chosen">The position.</param>
    /// <returns><see langword="true"/> when it was.</returns>
    private static bool IsItem(List<Drawn<object, int>> heard, int chosen) =>
        heard.Count == 1 && heard[0].First is string clicked && clicked == $"item{chosen}" && heard[0].Second == chosen;

    /// <summary>A bar which shows its protected members.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedBar")]
    private sealed class ExposedBar : BreadcrumbBar
    {
        /// <summary>Gets the containers made.</summary>
        internal int Containers { get; private set; }

        /// <summary>Gets the pointer releases.</summary>
        internal int Releases { get; private set; }

        /// <summary>Gets the items clicked.</summary>
        internal int Clicks { get; private set; }

        /// <summary>Gets the key its theme is found by.</summary>
        internal Type Key => StyleKeyOverride;

        /// <inheritdoc/>
        protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
        {
            Containers++;
            return base.CreateContainerForItemOverride(item, index, recycleKey);
        }

        /// <inheritdoc/>
        protected override void OnPointerReleased(PointerReleasedEventArgs e)
        {
            Releases++;
            base.OnPointerReleased(e);
        }

        /// <inheritdoc/>
        protected override void OnItemClicked(object item, int index)
        {
            Clicks++;
            base.OnItemClicked(item, index);
        }
    }

    /// <summary>A command which accepts what it is told to and records what it runs with.</summary>
    /// <param name="runs">The parameters it ran with.</param>
    /// <param name="accepts">Whether it accepts a parameter.</param>
    [System.Diagnostics.DebuggerDisplay("Accepting: {runs.Count}")]
    private sealed class Accepting(List<object?> runs, Func<object?, bool> accepts) : System.Windows.Input.ICommand
    {
        /// <inheritdoc/>
        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => accepts(parameter);

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void Execute(object? parameter) => runs.Add(parameter);
    }
}
