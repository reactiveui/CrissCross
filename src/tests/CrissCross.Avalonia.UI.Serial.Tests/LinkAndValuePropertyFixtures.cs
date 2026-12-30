// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Windows.Input;
using Avalonia;
using Avalonia.Input;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the link and value tests share.</summary>
internal static class LinkAndValuePropertyFixtures
{
    /// <summary>The number of samples of the properties which show a window.</summary>
    internal const int Samples = 30;

    /// <summary>The most items in a trail.</summary>
    internal const int Most = 4;

    /// <summary>The kind of command which takes nothing at all.</summary>
    internal const int Refusing = 2;

    /// <summary>Opens the address of a link button.</summary>
    /// <param name="address">The address.</param>
    /// <param name="fails">Whether opening it fails.</param>
    /// <returns><see langword="true"/> when only an absolute address was opened.</returns>
    internal static bool Opens(string address, bool fails)
    {
        List<ProcessStartInfo> started = [];
        HyperlinkButton.Open(address, info =>
        {
            started.Add(info);
            return fails ? throw new InvalidOperationException("Nothing opens it.") : null;
        });
        var isAbsolute = Uri.TryCreate(address, UriKind.Absolute, out var uri);
        return Every.One(
            started.Count == (isAbsolute ? 1 : 0),
            !isAbsolute || (started[0].FileName == uri!.AbsoluteUri && started[0].UseShellExecute),
            isAbsolute || Clicks(address));
    }

    /// <summary>Clicks a link button whose address is not one that would start a program.</summary>
    /// <param name="address">The address.</param>
    /// <returns><see langword="true"/> when the click was raised once.</returns>
    internal static bool Clicks(string address)
    {
        var button = new ExposedLink { NavigateUri = address };
        List<object?> clicked = [];
        button.Click += (_, e) => clicked.Add(e);
        button.Press();
        return clicked.Count == 1 && button.Clicks == 1;
    }

    /// <summary>Follows a BBCode link.</summary>
    /// <param name="address">The address.</param>
    /// <param name="opensExternal">Whether web addresses are offered.</param>
    /// <param name="allows">Whether the command may run.</param>
    /// <returns><see langword="true"/> when it goes where it should.</returns>
    internal static bool Follows(string address, bool opensExternal, bool allows)
    {
        List<object?> runs = [];
        List<Uri> asked = [];
        var uri = new Uri(address);
        var block = new ExposedBlock { Command = new Gate(allows, runs), OpenExternalLinks = opensExternal, BBCode = "[b]text[/b]" };
        block.ExternalLinkRequested += (_, e) => asked.Add(e.Uri);
        block.Navigate(uri);
        var isCommand = uri.Scheme == "cmd";
        var parameter = isCommand ? uri.OriginalString["cmd:".Length..] : null;
        var isOffered = IsOffered(uri, opensExternal);
        return Every.One(
            !isCommand || Equals(block.CommandParameter, parameter),
            runs.Count == (isCommand && allows ? 1 : 0),
            asked.Count == (isOffered ? 1 : 0),
            !isOffered || asked[0] == uri,
            block.Changes == 1 && block.Inlines!.Count > 0);
    }

    /// <summary>Gets whether an address is offered to the application to open.</summary>
    /// <param name="uri">The address.</param>
    /// <param name="opensExternal">Whether web addresses are offered.</param>
    /// <returns><see langword="true"/> when it is offered.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static bool IsOffered(Uri uri, bool opensExternal) => opensExternal && uri.Scheme is "http" or "https" or "mailto";

    /// <summary>Reports a trail item as pressed, by code or by the mouse.</summary>
    /// <param name="count">The number of items.</param>
    /// <param name="index">The item pressed.</param>
    /// <param name="command">How the command takes the item: itself, nothing, or neither.</param>
    /// <returns><see langword="true"/> when the item was reported.</returns>
    internal static bool Presses(int count, int index, int command)
    {
        index %= count;
        List<object?> runs = [];
        List<Drawn<object, int>> heard = [];
        var bar = new ExposedTrail();
        for (var i = 0; i < count; i++)
        {
            _ = bar.Items.Add($"item {i}");
        }

        bar.Command = new Picky(command, runs);
        bar.ItemClicked += (_, e) => heard.Add(Drawn.Of(e.Item, e.Index));
        using ControlHost host = new(bar);
        host.Window.UpdateLayout();
        var container = bar.ContainerFromIndex(index)!;
        host.Click(container, MouseButton.Right);
        if (heard.Count != 0)
        {
            return false;
        }

        host.Click(container);
        bar.Report($"item {index}", index);
        var expected = command == 0 ? $"item {index}" : null;
        return Every.One(
            heard is [var first, var second] && first.Equals(second) && first.Second == index,
            runs.Count == (command == Refusing ? 0 : heard.Count),
            command == Refusing || Equals(runs[0], expected),
            bar.Releases > 0,
            bar.Key == typeof(BreadcrumbBar));
    }

    /// <summary>A link button which can be pressed from code.</summary>
    [DebuggerDisplay("ExposedLink: {NavigateUri}")]
    internal sealed class ExposedLink : HyperlinkButton
    {
        /// <summary>Gets the clicks.</summary>
        internal int Clicks { get; private set; }

        /// <summary>Clicks it.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Press() => OnClick();

        /// <inheritdoc/>
        protected override void OnClick()
        {
            if (Every.Ran(base.OnClick))
            {
                Clicks++;
            }
        }
    }

    /// <summary>A BBCode block which counts changes of its code.</summary>
    [DebuggerDisplay("ExposedBlock: {BBCode}")]
    internal sealed class ExposedBlock : BBCodeBlock
    {
        /// <summary>Gets the changes of the code.</summary>
        internal int Changes { get; private set; }

        /// <inheritdoc/>
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property == BBCodeProperty)
            {
                Changes++;
            }

            base.OnPropertyChanged(change);
        }
    }

    /// <summary>A trail which can report an item from code.</summary>
    [DebuggerDisplay("ExposedTrail: {Releases}")]
    internal sealed class ExposedTrail : BreadcrumbBar
    {
        /// <summary>Gets the pointer releases.</summary>
        internal int Releases { get; private set; }

        /// <summary>Gets the key its theme is found by.</summary>
        internal Type Key => StyleKeyOverride;

        /// <summary>Reports an item as pressed.</summary>
        /// <param name="item">The item.</param>
        /// <param name="index">Its place.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Report(object item, int index) => OnItemClicked(item, index);

        /// <inheritdoc/>
        protected override void OnPointerReleased(PointerReleasedEventArgs e)
        {
            if (e is not null)
            {
                Releases++;
            }

            base.OnPointerReleased(e!);
        }
    }

    /// <summary>A command which may refuse.</summary>
    /// <param name="allows">Whether it may run.</param>
    /// <param name="runs">The parameters it ran with.</param>
    [DebuggerDisplay("Gate")]
    internal sealed class Gate(bool allows, List<object?> runs) : ICommand
    {
        /// <inheritdoc/>
        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => allows;

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void Execute(object? parameter) => runs.Add(parameter);
    }

    /// <summary>A command which takes an item, only nothing, or neither.</summary>
    /// <param name="kind">Which of those.</param>
    /// <param name="runs">The parameters it ran with.</param>
    [DebuggerDisplay("Picky")]
    internal sealed class Picky(int kind, List<object?> runs) : ICommand
    {
        /// <inheritdoc/>
        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        /// <inheritdoc/>
        public bool CanExecute(object? parameter) => kind == 0 || (kind == 1 && parameter is null);

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void Execute(object? parameter) => runs.Add(parameter);
    }
}
