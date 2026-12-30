// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Threading;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using ReactiveUI.Binding.Reactive;
using Host = CrissCross.Reactive.Avalonia.ViewModelRoutedViewHost;
using HostControl = CrissCross.Reactive.Avalonia.UI.Controls.NavigationUserControl;
#else
using CrissCross.Avalonia.UI.Controls;
using ReactiveUI.Binding;
using Host = CrissCross.Avalonia.ViewModelRoutedViewHost;
using HostControl = CrissCross.Avalonia.UI.Controls.NavigationUserControl;
#endif
using Border = Avalonia.Controls.Border;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the navigation host tests share.</summary>
internal static class NavigationHostPropertyFixtures
{
    /// <summary>The number of samples of the properties which show a window.</summary>
    internal const int Samples = 25;

    /// <summary>The number of kinds of step on the host.</summary>
    internal const int HostSteps = 3;

    /// <summary>The number of kinds of step on the bar.</summary>
    internal const int BarSteps = 6;

    /// <summary>The most steps in one run.</summary>
    internal const int Steps = 8;

    /// <summary>The side of the things pressed.</summary>
    internal const int Side = 20;

    /// <summary>The steps on the bar.</summary>
    internal enum Press
    {
        /// <summary>Shows it, sticky or not.</summary>
        Show = 0,

        /// <summary>Shows it without saying.</summary>
        ShowPlain = 1,

        /// <summary>Hides it.</summary>
        Hide = 2,

        /// <summary>Allows or forbids it.</summary>
        Enable = 3,

        /// <summary>Presses beside it.</summary>
        Outside = 4,

        /// <summary>Presses on it.</summary>
        Inside = 5,
    }

    /// <summary>Drives a navigation control and a model of what its host should hold.</summary>
    /// <param name="namedFirst">Whether the host name is set before the host exists.</param>
    /// <param name="steps">The steps.</param>
    /// <param name="shows">Whether the control is shown.</param>
    /// <returns><see langword="true"/> when they always agree.</returns>
    internal static bool Hosts(bool namedFirst, Drawn<int, string, bool>[] steps, bool shows)
    {
        var first = new Border();
        var control = new ExposedControl { Content = first };
        var name = namedFirst ? "first" : null;
        control.HostName = name;
        using var host = shows ? new ControlHost(control) : null;
        if (!shows)
        {
            control.Initialize();
        }

        name ??= control.HostName;
        var frame = control.NavigationFrame!;
        object content = first;
        var isEnabled = true;
        foreach (var (kind, newName, flag) in steps)
        {
            if (kind == 0)
            {
                name = newName;
                control.HostName = newName;
            }
            else if (kind == 1)
            {
                isEnabled = flag;
                control.NavigateBackIsEnabled = flag;
            }
            else
            {
                content = new Border { Tag = newName };
                control.Content = content;
            }

            if (!Holds(control, frame, name, content, isEnabled))
            {
                return false;
            }
        }

        var back = new List<bool?>();
        using var subscription = control.CanNavigateBack!.Subscribe(new Collector(back));

        var isShared = Holds(control, frame, name, content, isEnabled) && !back.Contains(true);
        control.Dispose();
        control.Initialize();
        return Every.One(
                isShared,
                control.Changes > 0,
                control.NavigationFrame is null,
                control.Content is null,
                control.CanNavigateBack is null,
                frame.IsDisposed,
                control.Initializations > 1,
                control.Disposals == 1);
    }

    /// <summary>Compares the host with the model.</summary>
    /// <param name="control">The control.</param>
    /// <param name="frame">Its host.</param>
    /// <param name="name">The expected host name.</param>
    /// <param name="content">The expected content.</param>
    /// <param name="isEnabled">Whether going back should be enabled.</param>
    /// <returns><see langword="true"/> when they agree.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static bool Holds(ExposedControl control, Host frame, string? name, object content, bool isEnabled) => Every.One(
        control.HostName == name,
        frame.HostName == name,
        ReferenceEquals(control.NavigationFrame, frame),
        ReferenceEquals(control.Content, frame),
        ReferenceEquals(frame.Content, content),
        frame.NavigateBackIsEnabled == isEnabled,
        control.NavigateBackIsEnabled == isEnabled);

    /// <summary>Drives an app bar and a model of whether it is open.</summary>
    /// <param name="steps">The steps.</param>
    /// <returns><see langword="true"/> when they always agree.</returns>
    internal static bool Opens(Drawn<int, bool>[] steps)
    {
        var inside = new Border { Width = Side, Height = Side, Background = global::Avalonia.Media.Brushes.Red };
        var bar = new ExposedBar { Height = Side + Side, Template = new global::Avalonia.Controls.Templates.FuncControlTemplate<AppBar>((_, _) => inside) };
        var outside = new Border { Height = Side, Background = global::Avalonia.Media.Brushes.Blue };
        var panel = new global::Avalonia.Controls.StackPanel { Children = { bar, outside } };
        using ControlHost host = new(panel);
        var model = Drawn.Of(false, false, true);
        foreach (var (kind, flag) in steps)
        {
            model = Step(host, bar, inside, outside, (Press)kind, flag, model);
            if (bar.IsOpen != model.First || bar.AppBarIsSticky != model.Second)
            {
                return false;
            }
        }

        _ = panel.Children.Remove(bar);
        Dispatcher.UIThread.RunJobs();
        bar.ShowAppBar();
        host.Click(outside);
        return bar.IsOpen == model.Third && bar.Attachments == 1 && bar.Detachments == 1;
    }

    /// <summary>Runs one step on the bar and answers what it should then be.</summary>
    /// <param name="host">The window.</param>
    /// <param name="bar">The bar.</param>
    /// <param name="inside">A part of the bar.</param>
    /// <param name="outside">Something beside the bar.</param>
    /// <param name="press">The step.</param>
    /// <param name="flag">Varies the step.</param>
    /// <param name="model">The state before.</param>
    /// <returns>The state after.</returns>
    internal static Drawn<bool, bool, bool> Step(
        ControlHost host,
        ExposedBar bar,
        Control inside,
        Control outside,
        Press press,
        bool flag,
        Drawn<bool, bool, bool> model)
    {
        switch (press)
        {
            case Press.Show:
                {
                    bar.ShowAppBar(flag);
                    return new(model.Third, model.Third ? flag : model.Second, model.Third);
                }

            case Press.ShowPlain:
                {
                    bar.ShowAppBar();
                    return new(model.Third, !model.Third && model.Second, model.Third);
                }

            case Press.Hide:
                {
                    bar.HideAppBar();
                    return new(false, model.Second, model.Third);
                }

            case Press.Enable:
                {
                    bar.AppBarEnabled = flag;
                    return new(model.First, model.Second, flag);
                }

            case Press.Outside:
                {
                    host.Click(outside, flag ? MouseButton.Right : MouseButton.Left);

                    // A right press opens a hidden bar unpinned; a left press closes a shown bar that is not pinned.
                    if (!flag)
                    {
                        return new(model.First && model.Second, model.Second, model.Third);
                    }

                    var opens = !model.First && model.Third;
                    return new(model.First || opens, !opens && model.Second, model.Third);
                }

            default:
                {
                    host.Click(inside);
                    return model;
                }
        }
    }

    /// <summary>A navigation control which shows its protected members.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedControl: {HostName}")]
    internal sealed class ExposedControl : HostControl
    {
        /// <summary>Gets the initializations.</summary>
        internal int Initializations { get; private set; }

        /// <summary>Gets the disposals.</summary>
        internal int Disposals { get; private set; }

        /// <summary>Gets the changes of content.</summary>
        internal int Changes { get; private set; }

        /// <summary>Initializes the control without showing it.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Initialize() => OnInitialized();

        /// <inheritdoc/>
        protected override void OnInitialized()
        {
            Initializations++;
            base.OnInitialized();
        }

        /// <inheritdoc/>
        protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
        {
            if (e is not null)
            {
                Initializations++;
            }

            base.OnAttachedToVisualTree(e!);
        }

        /// <inheritdoc/>
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property == ContentProperty)
            {
                Changes++;
            }

            base.OnPropertyChanged(change);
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

    /// <summary>A typed navigation control which counts its attachments.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedTyped: {Attachments}")]
    internal sealed class ExposedTyped : Controls.NavigationUserControl<Model>
    {
        /// <summary>Gets the attachments.</summary>
        internal int Attachments { get; private set; }

        /// <inheritdoc/>
        protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
        {
            if (e is not null)
            {
                Attachments++;
            }

            base.OnAttachedToVisualTree(e!);
        }
    }

    /// <summary>An app bar which counts its attachments.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedBar: {IsOpen}")]
    internal sealed class ExposedBar : AppBar
    {
        /// <summary>Gets the attachments.</summary>
        internal int Attachments { get; private set; }

        /// <summary>Gets the detachments.</summary>
        internal int Detachments { get; private set; }

        /// <inheritdoc/>
        protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
        {
            if (e is not null)
            {
                Attachments++;
            }

            base.OnAttachedToVisualTree(e!);
        }

        /// <inheritdoc/>
        protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
        {
            if (e is not null)
            {
                Detachments++;
            }

            base.OnDetachedFromVisualTree(e!);
        }
    }

    /// <summary>Records what an observable sends.</summary>
    /// <param name="seen">The values sent.</param>
    [System.Diagnostics.DebuggerDisplay("Collector: {seen.Count}")]
    internal sealed class Collector(List<bool?> seen) : IObserver<bool?>
    {
        /// <inheritdoc/>
        public void OnCompleted()
        {
        }

        /// <inheritdoc/>
        public void OnError(Exception error) => throw new InvalidOperationException("The observable failed.", error);

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void OnNext(bool? value) => seen.Add(value);
    }

    /// <summary>A view model a typed control can make.</summary>
    [System.Diagnostics.DebuggerDisplay("Model")]
    internal sealed class Model : RxObject;
}
