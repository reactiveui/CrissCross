// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Concurrent;
using CsCheck;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Properties of the one queued redraw of a control.</summary>
public sealed class PendingRedrawPropertyTests
{
    /// <summary>The largest number of requests tried in a row.</summary>
    private const int MostRequests = 50;

    /// <summary>The count after a second request was taken up.</summary>
    private const int Twice = 2;

    /// <summary>Verifies any number of requests queue one redraw, and a request after it has run queues another.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Request_KeepsOneRedrawQueued()
    {
        Gen.Select(Gen.Int[1, MostRequests], Gen.Int[1, MostRequests], Drawn.Of).Sample(static (first, second) =>
        {
            Screen screen = new();
            screen.Change(first);
            var queuedOnce = screen.Queued == 1;
            screen.RunNext();
            var drawnOnce = screen.Draws == 1 && screen.Queued == 0;
            screen.Change(second);
            return queuedOnce && drawnOnce && screen.Queued == 1 && screen.Settles();
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies a change made while the control redraws queues a redraw of its own.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Request_DuringTheRedraw_QueuesAnother()
    {
        Screen screen = new();
        screen.WhileDrawing = () =>
        {
            screen.WhileDrawing = null;
            screen.Change(1);
        };
        screen.Change(1);
        screen.RunNext();

        await Assert.That(screen.Queued).IsEqualTo(1);
    }

    /// <summary>Verifies a redraw the UI thread refuses, or fails to take, does not stop later ones.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Request_TheUiThreadDoesNotTake_IsNotStuck()
    {
        var posts = 0;
        PendingRedraw refused = new(static () => { }, _ =>
        {
            posts++;
            return false;
        });
        refused.Request();
        refused.Request();
        PendingRedraw failing = new(static () => { }, static _ => throw new InvalidOperationException());

        await Assert.That(failing.Request).Throws<InvalidOperationException>();
        using (Assert.Multiple())
        {
            await Assert.That(posts).IsEqualTo(Twice);
            await Assert.That(refused.IsQueued).IsFalse();
            await Assert.That(failing.IsQueued).IsFalse();
        }
    }

    /// <summary>Verifies a redraw that the dispatcher drops is asked for again, and that the handler for it is made once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Aborted_LetsTheNextRequestQueue()
    {
        Screen screen = new();
        screen.Change(1);
        var handler = screen.Redraw.Aborted;
        handler(null, EventArgs.Empty);
        screen.Change(1);

        using (Assert.Multiple())
        {
            await Assert.That(screen.Queued).IsEqualTo(Twice);
            await Assert.That(ReferenceEquals(handler, screen.Redraw.Aborted)).IsTrue();
        }
    }

    /// <summary>Verifies a queued redraw that is abandoned is asked for again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Abandon_LetsTheNextRequestQueue()
    {
        Screen screen = new();
        screen.Change(1);
        screen.Redraw.Abandon();
        screen.Change(1);

        await Assert.That(screen.Queued).IsEqualTo(Twice);
    }

    /// <summary>Verifies requests from several threads, while the UI thread redraws, never lose the final change.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Request_FromSeveralThreads_DrawsTheLastChange()
    {
        Gen.Const(static () => new Screen()).SampleParallel(
            Gen.Operation<Screen>(static screen => screen.Change(1)),
            Gen.Operation<Screen>(static screen => screen.RunNext()),
            equal: static (actual, expected) => actual.Settles() && expected.Settles());

        await Task.CompletedTask;
    }

    /// <summary>A control whose UI thread is a queue that the test runs.</summary>
    private sealed class Screen
    {
        /// <summary>The queued work.</summary>
        private readonly ConcurrentQueue<Action> _queue = new();

        /// <summary>Stands for the one UI thread.</summary>
        private readonly Lock _uiThread = new();

        /// <summary>The number of changes made to what is shown.</summary>
        private int _changes;

        /// <summary>The number of changes the last redraw showed.</summary>
        private int _shown;

        /// <summary>Initializes a new instance of the <see cref="Screen"/> class.</summary>
        public Screen() => Redraw = new(Draw, Post);

        /// <summary>Gets the queued redraw of the control.</summary>
        public PendingRedraw Redraw { get; }

        /// <summary>Gets the number of queued pieces of work.</summary>
        public int Queued => _queue.Count;

        /// <summary>Gets the number of redraws.</summary>
        public int Draws { get; private set; }

        /// <summary>Gets or sets what happens while the control redraws.</summary>
        public Action? WhileDrawing { get; set; }

        /// <summary>Changes what is shown and asks for a redraw.</summary>
        /// <param name="times">How many times to do it.</param>
        public void Change(int times)
        {
            for (var i = 0; i < times; i++)
            {
                _ = Interlocked.Increment(ref _changes);
                Redraw.Request();
            }
        }

        /// <summary>Runs the oldest queued work, if there is any.</summary>
        public void RunNext()
        {
            lock (_uiThread)
            {
                if (_queue.TryDequeue(out var work))
                {
                    work();
                }
            }
        }

        /// <summary>Runs all queued work and says whether the screen then shows every change.</summary>
        /// <returns>True if nothing was lost.</returns>
        public bool Settles()
        {
            while (!_queue.IsEmpty)
            {
                RunNext();
            }

            return _shown == Volatile.Read(ref _changes);
        }

        /// <summary>Shows the changes made so far.</summary>
        private void Draw()
        {
            _shown = Volatile.Read(ref _changes);
            Draws++;
            WhileDrawing?.Invoke();
        }

        /// <summary>Queues work.</summary>
        /// <param name="work">The work.</param>
        /// <returns>Always true.</returns>
        private bool Post(Action work)
        {
            _queue.Enqueue(work);
            return true;
        }
    }
}
