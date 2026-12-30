// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Interactivity;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
#endif
using Button = Avalonia.Controls.Button;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the snackbar lifecycle tests share.</summary>
internal static class SnackbarLifecyclePropertyFixtures
{
    /// <summary>The number of samples; each hide takes a moment.</summary>
    internal const int Samples = 6;

    /// <summary>The most steps in one run.</summary>
    internal const int Steps = 5;

    /// <summary>The number of kinds of step.</summary>
    internal const int Kinds = 4;

    /// <summary>The most snackbars kept waiting.</summary>
    internal const int Waiting = 2;

    /// <summary>The steps of the model.</summary>
    internal enum Operation
    {
        /// <summary>Queues a new snackbar.</summary>
        Queue = 0,

        /// <summary>Shows a new snackbar at once.</summary>
        Immediately = 1,

        /// <summary>Hides the shown one by itself.</summary>
        Hide = 2,

        /// <summary>Hides the shown one by the presenter.</summary>
        HideCurrent = 3,
    }

    /// <summary>Drives a presenter against a model of the shown and waiting snackbars.</summary>
    /// <param name="steps">The steps.</param>
    /// <returns><see langword="true"/> when they always agree.</returns>
    internal static bool Follows(int[] steps)
    {
        var presenter = new ExposedPresenter { ResourceLimits = new() { MaximumQueuedMessages = Waiting } };
        using ControlHost host = new(presenter);
        var waiting = new Queue<Snackbar>();
        Snackbar? shown = null;
        foreach (var step in steps)
        {
            var next = Apply((Operation)step, presenter, shown, waiting);
            if (!next.First || !Settles(presenter, next.Second) || presenter.Queued != waiting.Count)
            {
                return false;
            }

            shown = next.Second;
        }

        var isRenewed = presenter.Renews();
        presenter.Dispose();
        return isRenewed && presenter.Disposals == 1;
    }

    /// <summary>Runs one step on the presenter and the model.</summary>
    /// <param name="operation">The step.</param>
    /// <param name="presenter">The presenter.</param>
    /// <param name="shown">The snackbar shown before.</param>
    /// <param name="waiting">The model's queue.</param>
    /// <returns>Whether the step did what it should, and the snackbar which should now show.</returns>
    internal static Drawn<bool, Snackbar?> Apply(Operation operation, ExposedPresenter presenter, Snackbar? shown, Queue<Snackbar> waiting)
    {
        var snackbar = new Snackbar(presenter) { Timeout = TimeSpan.FromHours(1) };
        switch (operation)
        {
            case Operation.Queue:
                {
                    snackbar.Show();
                    if (shown is null)
                    {
                        return new(true, snackbar);
                    }

                    Keep(waiting, snackbar);
                    return new(true, shown);
                }

            case Operation.Immediately:
                {
                    snackbar.Show(true);
                    return new(true, snackbar);
                }

            default:
                {
                    var isHidden = Hides(operation, presenter, shown);
                    return new(isHidden, waiting.Count > 0 ? waiting.Dequeue() : null);
                }
        }
    }

    /// <summary>Hides what is shown.</summary>
    /// <param name="operation">Which way.</param>
    /// <param name="presenter">The presenter.</param>
    /// <param name="shown">The snackbar shown.</param>
    /// <returns><see langword="true"/> when it was hidden.</returns>
    internal static bool Hides(Operation operation, ExposedPresenter presenter, Snackbar? shown)
    {
        var token = presenter.Token;
        var hidden = operation == Operation.Hide && shown is not null ? shown.HideAsync() : presenter.HideCurrentAsync();
        return Pump.Until(hidden) && (shown is null || (!shown.IsShown && token.IsCancellationRequested));
    }

    /// <summary>Adds to the model's queue, dropping the oldest past the limit.</summary>
    /// <param name="waiting">The queue.</param>
    /// <param name="snackbar">The snackbar.</param>
    internal static void Keep(Queue<Snackbar> waiting, Snackbar snackbar)
    {
        if (waiting.Count == Waiting)
        {
            _ = waiting.Dequeue();
        }

        waiting.Enqueue(snackbar);
    }

    /// <summary>Waits for the presenter to show what the model says.</summary>
    /// <param name="presenter">The presenter.</param>
    /// <param name="shown">The snackbar which should show.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool Settles(ExposedPresenter presenter, Snackbar? shown) => SpinWait.SpinUntil(
        () =>
        {
            global::Avalonia.Threading.Dispatcher.UIThread.RunJobs();
            return ReferenceEquals(presenter.SnackbarContent, shown) && ReferenceEquals(presenter.Content, shown) && shown?.IsShown != false;
        },
        TimeSpan.FromSeconds(Steps));

    /// <summary>Shows one snackbar and takes it away by its button or by removing the presenter.</summary>
    /// <param name="byButton">Whether the close button is used.</param>
    /// <returns><see langword="true"/> when nothing is left shown.</returns>
    internal static bool LetsGo(bool byButton)
    {
        var presenter = new ExposedPresenter();
        using ControlHost host = new(presenter);
        var close = new Button { Name = "PART_CloseButton" };
        var snackbar = new ExposedSnackbar
        {
            Timeout = TimeSpan.FromHours(1),
            Template = new FuncControlTemplate<Snackbar>((_, scope) =>
            {
                scope.Register("PART_CloseButton", close);
                return close;
            }),
        };
        var alone = snackbar.HideAsync().IsCompletedSuccessfully;
        var unused = presenter.HideCurrentAsync().IsCompletedSuccessfully;
        var displayed = Task.CompletedTask;
        if (byButton)
        {
            presenter.AddToQueue(snackbar);
        }
        else
        {
            displayed = presenter.ImmediatelyDisplayAsync(snackbar);
        }

        host.Window.UpdateLayout();
        if (byButton)
        {
            close.RaiseEvent(new(Button.ClickEvent));
        }
        else
        {
            host.Window.Content = null;
        }

        var isGone = Settles(presenter, null) && !snackbar.IsShown && Pump.Until(displayed);
        return Every.One(alone, unused, isGone, snackbar.Templates == 1, byButton || presenter.Unloads > 0);
    }

    /// <summary>A snackbar which counts its templates.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedSnackbar: {Templates}")]
    internal sealed class ExposedSnackbar : Snackbar
    {
        /// <summary>Gets the templates applied.</summary>
        internal int Templates { get; private set; }

        /// <inheritdoc/>
        protected override Type StyleKeyOverride => typeof(Snackbar);

        /// <inheritdoc/>
        protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
        {
            if (e.NameScope is not null)
            {
                Templates++;
            }

            base.OnApplyTemplate(e);
        }
    }

    /// <summary>A presenter which shows its protected members.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedPresenter: {Queued}")]
    internal sealed class ExposedPresenter : SnackbarPresenter
    {
        /// <summary>Gets the number waiting.</summary>
        internal int Queued => Queue.Count;

        /// <summary>Gets the token which ends the current display.</summary>
        internal CancellationToken Token => CancellationTokenSource.Token;

        /// <summary>Gets the times unloaded.</summary>
        internal int Unloads { get; private set; }

        /// <summary>Gets the times disposed.</summary>
        internal int Disposals { get; private set; }

        /// <summary>Replaces the token source, then a second time by hand.</summary>
        /// <returns><see langword="true"/> when each time gives a new source which is not cancelled.</returns>
        internal bool Renews()
        {
            var first = CancellationTokenSource;
            if (!Every.Ran(ResetCancellationTokenSource) || ReferenceEquals(first, CancellationTokenSource))
            {
                return false;
            }

            var second = new CancellationTokenSource();
            CancellationTokenSource.Dispose();
            CancellationTokenSource = second;
            return ReferenceEquals(CancellationTokenSource, second) && !second.IsCancellationRequested;
        }

        /// <inheritdoc/>
        protected override void OnUnloaded()
        {
            if (Every.Ran(base.OnUnloaded))
            {
                Unloads++;
            }
        }

        /// <inheritdoc/>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                Disposals++;
            }

            base.Dispose(disposing);
        }
    }
}
