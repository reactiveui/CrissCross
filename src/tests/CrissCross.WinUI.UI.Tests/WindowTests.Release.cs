// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;
using FocusState = Microsoft.UI.Xaml.FocusState;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks that a closed window and the controls in it can be collected.</summary>
public sealed class WindowTests
{
    /// <summary>The rounds that always run, however long one of them takes.</summary>
    private const int MinimumRounds = 3;

    /// <summary>The markers that the finalizer thread has to reach in each round.</summary>
    private const int Markers = 2;

    /// <summary>The full collections made before looking again.</summary>
    private const int FullCollections = 2;

    /// <summary>The size of each allocation that pushes the collector.</summary>
    private const int AllocationSize = 1_000_000;

    /// <summary>
    /// How long a closed window may take to be released. The check ends as soon as it is released; WinUI takes the
    /// closed window apart on its own thread, which a machine that runs several test processes at once leaves waiting.
    /// </summary>
    private static readonly TimeSpan ReleaseTimeout = TimeSpan.FromMinutes(1);

    /// <summary>The longest that the finalizer thread may take to reach a marker.</summary>
    private static readonly TimeSpan FinalizerTimeout = TimeSpan.FromSeconds(30);

    /// <summary>The time between two collections.</summary>
    private static readonly TimeSpan ReleaseInterval = TimeSpan.FromMilliseconds(50);

    /// <summary>A window of WinUI itself is released, which the other checks are compared with.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task PlainWindow_IsReleasedWhenClosed() =>
        await Assert.That(await LeftAlive(static () => new Microsoft.UI.Xaml.Window { Content = Controls() })).IsEqualTo(string.Empty);

    /// <summary>The window of this library is released.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Window_IsReleasedWhenClosed() =>
        await Assert.That(await LeftAlive(static () => new UI.Controls.Window { Content = Controls() })).IsEqualTo(string.Empty);

    /// <summary>The fluent window is released.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task FluentWindow_IsReleasedWhenClosed() =>
        await Assert.That(await LeftAlive(static () => new UI.Controls.FluentWindow { Content = Controls() })).IsEqualTo(string.Empty);

    /// <summary>The message box is released.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task MessageBox_IsReleasedWhenClosed() =>
        await Assert.That(await LeftAlive(static () => new UI.Controls.MessageBox { Content = Controls() })).IsEqualTo(string.Empty);

    /// <summary>Collects twice, each time until the finalizers of what was collected have run, and once more.</summary>
    /// <returns>The completion of the collections.</returns>
    /// <remarks>
    /// A native WinUI reference is let go by a finalizer. The other tests of the process leave many of them waiting, so
    /// without the wait a slow machine can spend the whole time before the ones of this window have run. The first
    /// marker is queued with what is already waiting, and the second is queued after that, so the second has run only
    /// once all of it is done.
    /// </remarks>
    private static async Task CollectAndFinalize()
    {
        for (var marker = 0; marker < Markers; marker++)
        {
            var finalized = AbandonMarker();
            Collect();
            await finalized.WaitAsync(FinalizerTimeout);
        }

        Collect();
    }

    /// <summary>Makes an object that nothing keeps, and that reports when the finalizer thread reaches it.</summary>
    /// <returns>A task that completes when its finalizer has run.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static Task AbandonMarker()
    {
        TaskCompletionSource finalized = new(TaskCreationOptions.RunContinuationsAsynchronously);
        GC.KeepAlive(new FinalizerMarker(finalized));
        return finalized.Task;
    }

    /// <summary>Allocates until the runtime has made two full collections, so that unreachable objects are gone.</summary>
    private static void Collect()
    {
        var wanted = GC.CollectionCount(GC.MaxGeneration) + FullCollections;
        while (GC.CollectionCount(GC.MaxGeneration) < wanted)
        {
            GC.KeepAlive(new byte[AllocationSize]);
        }
    }

    /// <summary>Builds controls of this library for the content of a window, after a WinUI button that takes the focus.</summary>
    /// <returns>The content.</returns>
    /// <remarks>
    /// WinUI sometimes keeps the focused control of a closed window that draws into its title bar, when the class of the
    /// control derives from a WinUI control. A derived button without any code is kept in the same way, and no managed
    /// reference holds it, so the focus stays on a control of WinUI itself. Every control of the library is checked.
    /// </remarks>
    private static StackPanel Controls()
    {
        var panel = new StackPanel();
        panel.Children.Add(new Button());
        panel.Children.Add(new UI.Controls.Button());
        panel.Children.Add(new UI.Controls.TextBox());
        panel.Children.Add(new UI.Controls.AutoSuggestBox());
        panel.Children.Add(new UI.Controls.CheckBoxModern());
        panel.Children.Add(new UI.Controls.TimePicker());
        panel.Children.Add(new UI.Controls.SplitButton());
        return panel;
    }

    /// <summary>Shows and closes a window, then collects until it is gone or the time is up.</summary>
    /// <param name="create">Builds the window.</param>
    /// <returns>What is still alive, or an empty text when nothing is.</returns>
    private static async Task<string> LeftAlive(Func<Microsoft.UI.Xaml.Window> create)
    {
        var references = await ShowAndClose(create);

        using var timeout = new CancellationTokenSource(ReleaseTimeout);
        using var timer = new PeriodicTimer(ReleaseInterval);
        for (var round = 1; Array.Exists(references, static reference => reference.IsAlive); round++)
        {
            // Collecting on another thread keeps this frame off the collecting stack, and leaves the WinUI thread free to
            // drop the native references.
            await Task.Run(CollectAndFinalize, CancellationToken.None);
            if (round >= MinimumRounds && timeout.IsCancellationRequested)
            {
                break;
            }

            _ = await timer.WaitForNextTickAsync();
        }

        List<string> alive = [];
        for (var index = 0; index < references.Length; index++)
        {
            if (!references[index].IsAlive)
            {
                continue;
            }

            alive.Add(index == 0 ? "window" : $"control {index - 1}");
        }

        return string.Join(", ", alive);
    }

    /// <summary>Shows a window, focuses its first control and closes it, keeping only weak references.</summary>
    /// <param name="create">Builds the window.</param>
    /// <returns>Weak references to the window and then to every control of the library in it.</returns>
    private static async Task<WeakReference[]> ShowAndClose(Func<Microsoft.UI.Xaml.Window> create)
    {
        var window = create();
        var panel = window switch
        {
            UI.Controls.Window ours => (StackPanel)ours.Content!,
            UI.Controls.FluentWindow fluent => (StackPanel)fluent.Content!,
            UI.Controls.MessageBox box => (StackPanel)box.Content!,
            _ => (StackPanel)window.Content,
        };
        var loaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        panel.Loaded += (_, _) => _ = loaded.TrySetResult();
        window.Activate();
        await loaded.Task.WaitAsync(ReleaseTimeout);
        _ = ((Control)panel.Children[0]).Focus(FocusState.Programmatic);
        var references = new WeakReference[panel.Children.Count];
        references[0] = new(window);
        for (var index = 1; index < panel.Children.Count; index++)
        {
            references[index] = new(panel.Children[index]);
        }

        window.Close();
        return references;
    }

    /// <summary>Completes a task from the finalizer thread.</summary>
    /// <param name="finalized">The task to complete.</param>
    private sealed class FinalizerMarker(TaskCompletionSource finalized)
    {
        /// <summary>Finalizes an instance of the <see cref="FinalizerMarker"/> class.</summary>
        ~FinalizerMarker() => _ = finalized.TrySetResult();
    }
}
