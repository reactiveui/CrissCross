// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Shared.Tests;
using CsCheck;

#if PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot.Tests;
#else
namespace CrissCross.WPF.Plot.Tests;
#endif

/// <summary>Compares timed batching with a model, for any order of updates, window ends, errors, completion and disposal.</summary>
public sealed class TimedPlotUpdateBatchesPropertyTests
{
    /// <summary>The longest generated sequence of events.</summary>
    private const int LongestRun = 12;

    /// <summary>How often an update is chosen.</summary>
    private const int NextWeight = 6;

    /// <summary>How often a window end is chosen.</summary>
    private const int ElapseWeight = 3;

    /// <summary>What can happen to a batched stream.</summary>
    internal enum Step
    {
        /// <summary>The source sends an update.</summary>
        Next = 0,

        /// <summary>The open window ends.</summary>
        Elapse = 1,

        /// <summary>The source fails.</summary>
        Error = 2,

        /// <summary>The source completes.</summary>
        Complete = 3,

        /// <summary>The subscriber leaves.</summary>
        Dispose = 4,
    }

    /// <summary>Verifies updates arrive once and in order, those before an end arrive with it, and nothing follows an end.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Subscribe_DeliversEverythingBeforeTheEnd()
    {
        var steps = Weighted.Choose(
            Weighted.Of(NextWeight, Gen.Const(Step.Next)),
            Weighted.Of(ElapseWeight, Gen.Const(Step.Elapse)),
            Weighted.Of(1, Gen.Const(Step.Error)),
            Weighted.Of(1, Gen.Const(Step.Complete))).Array[0, LongestRun];
        Gen.Select(Gen.Int[0, LongestRun], steps, Drawn.Of).Sample(Follows);

        await Assert.That(static () => new TimedPlotUpdateBatches(new HandledSource(), TimeSpan.Zero, 1, ImmediateScheduler.Instance).Subscribe(null!))
            .Throws<ArgumentNullException>();
    }

    /// <summary>Runs the steps against the batching and a model of it.</summary>
    /// <param name="size">The batch size.</param>
    /// <param name="steps">The steps.</param>
    /// <returns>Whether they agree.</returns>
    private static bool Follows(int size, Step[] steps)
    {
        var scheduler = new ManualPumpScheduler();
        var source = new HandledSource();
        var observer = new Recorder();
        var subscription = new TimedPlotUpdateBatches(source, TimeSpan.FromSeconds(1), size, scheduler).Subscribe(observer);
        var model = new Model(size);
        for (var i = 0; i < steps.Length; i++)
        {
            switch (steps[i])
            {
                case Step.Next:
                {
                    source.Observer!.OnNext(new(new("Series", 0), PlotType.Line, ReactivePlotUpdateKind.Append, [], [], PlotXAxisKind.Numeric, i));
                    model.Next(i);
                    break;
                }

                case Step.Elapse:
                {
                    scheduler.RunAll();
                    model.Elapse();
                    break;
                }

                case Step.Error:
                {
                    source.Observer!.OnError(new InvalidOperationException());
                    model.End(nameof(Step.Error));
                    break;
                }

                case Step.Complete:
                {
                    source.Observer!.OnCompleted();
                    model.End(nameof(Step.Complete));
                    break;
                }

                default:
                {
                    subscription.Dispose();
                    model.Leave();
                    break;
                }
            }
        }

        var agrees = Sequences.Same(observer.Sequences, model.Delivered) && observer.Ending == model.Ending && !observer.SentAfterEnd;
        subscription.Dispose();
        return agrees;
    }

    /// <summary>What batching should do, stated directly.</summary>
    /// <param name="size">The batch size.</param>
    private sealed class Model(int size)
    {
        /// <summary>The updates waiting for their window.</summary>
        private readonly List<long> _waiting = [];

        /// <summary>Whether the stream has ended or been left.</summary>
        private bool _stopped;

        /// <summary>Gets the updates delivered.</summary>
        internal List<long> Delivered { get; } = [];

        /// <summary>Gets how the stream ended.</summary>
        internal string Ending { get; private set; } = string.Empty;

        /// <summary>Takes an update.</summary>
        /// <param name="sequence">Its number.</param>
        internal void Next(long sequence)
        {
            if (!_stopped)
            {
                _waiting.Add(sequence);
            }

            if (size > 1 && _waiting.Count == size)
            {
                Elapse();
            }
        }

        /// <summary>Ends the window.</summary>
        internal void Elapse()
        {
            Delivered.AddRange(_waiting);
            _waiting.Clear();
        }

        /// <summary>Ends the stream.</summary>
        /// <param name="ending">How it ended.</param>
        internal void End(string ending)
        {
            var open = !_stopped;
            _stopped = true;
            if (!open)
            {
                return;
            }

            Elapse();
            Ending = ending;
        }

        /// <summary>Leaves the stream.</summary>
        internal void Leave()
        {
            _waiting.Clear();
            _stopped = true;
        }
    }

    /// <summary>A source that gives the test its observer, so that it can send events in any order.</summary>
    private sealed class HandledSource : IObservable<ReactivePlotUpdate>
    {
        /// <summary>Gets the subscribed observer.</summary>
        internal IObserver<ReactivePlotUpdate>? Observer { get; private set; }

        /// <inheritdoc/>
        public IDisposable Subscribe(IObserver<ReactivePlotUpdate> observer)
        {
            Observer = observer;
            return new ActionDisposable(static () => { });
        }
    }

    /// <summary>Records the batches and how the stream ended.</summary>
    private sealed class Recorder : IObserver<IList<ReactivePlotUpdate>>
    {
        /// <summary>Gets the sequence numbers received.</summary>
        internal List<long> Sequences { get; } = [];

        /// <summary>Gets how the stream ended.</summary>
        internal string Ending { get; private set; } = string.Empty;

        /// <summary>Gets a value indicating whether anything arrived after the end.</summary>
        internal bool SentAfterEnd { get; private set; }

        /// <inheritdoc/>
        public void OnNext(IList<ReactivePlotUpdate> value)
        {
            SentAfterEnd |= Ending.Length > 0 || value.Count == 0;
            foreach (var update in value)
            {
                Sequences.Add(update.Sequence);
            }
        }

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void OnError(Exception error) => End(nameof(Step.Error));

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void OnCompleted() => End(nameof(Step.Complete));

        /// <summary>Records an end.</summary>
        /// <param name="ending">How it ended.</param>
        private void End(string ending)
        {
            SentAfterEnd |= Ending.Length > 0;
            Ending = ending;
        }
    }
}
