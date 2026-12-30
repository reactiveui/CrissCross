// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using MessageBoxButton = System.Windows.MessageBoxButton;
using MessageBoxResult = System.Windows.MessageBoxResult;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Routes message box and busy requests from views and view models to their registered handlers.</summary>
public static class MessageBoxShowMixins
{
    /// <summary>The standard message box handlers with the window name each answers for, oldest first.</summary>
    private static readonly List<NamedHandler<Func<StandardMessageBoxRequest, Task<MessageBoxResult>>>> messageBoxFunc = [];

    /// <summary>The custom message box handlers with the window name each answers for, oldest first.</summary>
    private static readonly List<NamedHandler<Func<CustomMessageBoxRequest, Task<CustomMessageBoxResult>>>> messageBoxCustomFunc = [];

    /// <summary>The handlers for changes to busy state, oldest first.</summary>
    private static readonly List<NamedHandler<Action<string, bool, string>>> busyFunc = [];

    /// <summary>Lets a requester display messages and report changes to busy state.</summary>
    /// <param name="requester">The view or view model making the request.</param>
    extension(ICanShowMessages requester)
    {
        /// <summary>Displays a message box with an OK button and no title.</summary>
        /// <param name="bbcode">The message text. Use BBCode to format it.</param>
        /// <returns>A task whose result is the user's choice or dismissal.</returns>
        /// <exception cref="ArgumentException">The requester's owner name is empty or contains only whitespace.</exception>
        /// <exception cref="ArgumentNullException">The requester's owner name is <see langword="null"/>.</exception>
        /// <exception cref="InvalidOperationException">No standard message box handler is registered for the owner.</exception>
        /// <remarks>Click outside the message area to dismiss the box.</remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Task<MessageBoxResult> MessageBoxShow(string bbcode) =>
            requester.MessageBoxShow(bbcode, string.Empty, MessageBoxButton.OK);

        /// <summary>Displays a message box with a title and an OK button.</summary>
        /// <param name="bbcode">The message text. Use BBCode to format it.</param>
        /// <param name="title">The title to display above the message.</param>
        /// <returns>A task whose result is the user's choice or dismissal.</returns>
        /// <exception cref="ArgumentException">The requester's owner name is empty or contains only whitespace.</exception>
        /// <exception cref="ArgumentNullException">The requester's owner name is <see langword="null"/>.</exception>
        /// <exception cref="InvalidOperationException">No standard message box handler is registered for the owner.</exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Task<MessageBoxResult> MessageBoxShow(string bbcode, string title) =>
            requester.MessageBoxShow(bbcode, title, MessageBoxButton.OK);

        /// <summary>Displays a dismissible message box using the requested title and standard buttons.</summary>
        /// <param name="bbcode">The message text. Use BBCode to format it.</param>
        /// <param name="title">The title to display above the message.</param>
        /// <param name="messageBoxButton">The set of standard buttons to show.</param>
        /// <returns>A task whose result is the user's choice or dismissal.</returns>
        /// <exception cref="ArgumentException">The requester's owner name is empty or contains only whitespace.</exception>
        /// <exception cref="ArgumentNullException">The requester's owner name is <see langword="null"/>.</exception>
        /// <exception cref="InvalidOperationException">No standard message box handler is registered for the owner.</exception>
        public Task<MessageBoxResult> MessageBoxShow(string bbcode, string title, MessageBoxButton messageBoxButton)
        {
            var handler = GetNewest(messageBoxFunc, GetValidatedOwner(requester));

            return handler(new(bbcode, title, messageBoxButton))
                ?? Task.FromResult(MessageBoxResult.None);
        }

        /// <summary>Displays a dismissible message box with custom button text.</summary>
        /// <param name="request">The message, button text and other display options.</param>
        /// <returns>A task whose result is the user's choice or dismissal.</returns>
        /// <exception cref="ArgumentException">The requester's owner name is empty or contains only whitespace.</exception>
        /// <exception cref="ArgumentNullException">The requester's owner name is <see langword="null"/>.</exception>
        /// <exception cref="InvalidOperationException">No custom message box handler is registered for the owner.</exception>
        /// <remarks>Click outside the message area to dismiss the box.</remarks>
        public Task<CustomMessageBoxResult> MessageBoxShow(CustomMessageBoxRequest request)
        {
            var handler = GetNewest(messageBoxCustomFunc, GetValidatedOwner(requester));

            return handler(request) ?? Task.FromResult(CustomMessageBoxResult.None);
        }

        /// <summary>Reports a change to an operation's busy state without a status message.</summary>
        /// <param name="call">The name that identifies the operation.</param>
        /// <param name="busy"><see langword="true"/> when the operation is busy; otherwise, <see langword="false"/>.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void IsBusy(string call, bool busy) => requester.IsBusy(call, busy, string.Empty);

        /// <summary>Reports an operation's busy state and status message to the registered handler, if any.</summary>
        /// <param name="call">The name that identifies the operation.</param>
        /// <param name="busy"><see langword="true"/> when the operation is busy; otherwise, <see langword="false"/>.</param>
        /// <param name="message">The status message to send to the handler.</param>
        public void IsBusy(string call, bool busy, string message)
        {
            ArgumentExceptionHelper.ThrowIfNull(requester);

            ReportBusy(busyFunc, call, busy, message);
        }
    }

    /// <summary>Registers handlers for display and busy requests.</summary>
    /// <param name="dummy">The listener that hosts or forwards the requests.</param>
    extension(IListenForMessages dummy)
    {
        /// <summary>Registers a handler for busy state changes. The newest handler receives them.</summary>
        /// <param name="e">Receives the operation name, busy flag and status message.</param>
        /// <remarks>The handler is dropped when the listener's window closes.</remarks>
        public void ListenForBusy(Action<string, bool, string> e)
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);
            ArgumentExceptionHelper.ThrowIfNull(e);

            Add(busyFunc, string.Empty, dummy, dummy is DependencyObject owner ? GetListenerWindow(owner) : null, e);
        }

        /// <summary>Registers a standard message box handler for the listener's window name. The newest one answers.</summary>
        /// <param name="e">Receives the message, title and buttons and returns a task with the user's choice.</param>
        /// <remarks>
        /// The listener must be a WPF object attached to a window. Other listener types are ignored.
        /// The handler is dropped when that window closes.
        /// </remarks>
        public void ListenForMessages(Func<StandardMessageBoxRequest, Task<MessageBoxResult>> e)
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);
            ArgumentExceptionHelper.ThrowIfNull(e);

            AddForWindow(messageBoxFunc, dummy, e);
        }

        /// <summary>Registers a custom message box handler for the listener's window name. The newest one answers.</summary>
        /// <param name="e">Receives the custom request and returns a task with the user's choice.</param>
        /// <remarks>
        /// The listener must be a WPF object attached to a window. Other listener types are ignored.
        /// The handler is dropped when that window closes.
        /// </remarks>
        public void ListenForCustomMessages(Func<CustomMessageBoxRequest, Task<CustomMessageBoxResult>> e)
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);
            ArgumentExceptionHelper.ThrowIfNull(e);

            AddForWindow(messageBoxCustomFunc, dummy, e);
        }

        /// <summary>Removes the busy and message box handlers that the listener registered.</summary>
        /// <remarks>Call it for a listener that no window shows. Handlers of a window are also removed when it closes.</remarks>
        public void StopListening()
        {
            ArgumentExceptionHelper.ThrowIfNull(dummy);

            _ = busyFunc.RemoveAll(entry => ReferenceEquals(entry.Host, dummy));
            _ = messageBoxFunc.RemoveAll(entry => ReferenceEquals(entry.Host, dummy));
            _ = messageBoxCustomFunc.RemoveAll(entry => ReferenceEquals(entry.Host, dummy));
        }
    }

    /// <summary>Gives a busy report to the newest handler, when there is one.</summary>
    /// <param name="handlers">The handlers, oldest first.</param>
    /// <param name="call">The name that identifies the operation.</param>
    /// <param name="busy">Whether the operation is busy.</param>
    /// <param name="message">The status message.</param>
    internal static void ReportBusy(List<NamedHandler<Action<string, bool, string>>> handlers, string call, bool busy, string message)
    {
        if (handlers.Count == 0)
        {
            return;
        }

        handlers[^1].Handler(call, busy, message);
    }

    /// <summary>Finds the window a listener belongs to.</summary>
    /// <param name="listener">The listener, which may be the window itself.</param>
    /// <returns>The window, or null if the listener is in no window.</returns>
    /// <remarks>WPF reports no window for a window that has not been shown, so the listener is checked first.</remarks>
    private static System.Windows.Window? GetListenerWindow(DependencyObject listener) =>
        listener as System.Windows.Window ?? System.Windows.Window.GetWindow(listener);

    /// <summary>Makes a handler the newest one for the name of the listener's window.</summary>
    /// <typeparam name="T">The type of handler.</typeparam>
    /// <param name="handlers">The handlers, oldest first.</param>
    /// <param name="listener">The listener. One that is in no window is ignored.</param>
    /// <param name="handler">The handler.</param>
    private static void AddForWindow<T>(List<NamedHandler<T>> handlers, IListenForMessages listener, T handler)
    {
        if (listener is not DependencyObject owner || GetListenerWindow(owner) is not { } window)
        {
            return;
        }

        Add(handlers, window.Name, listener, window, handler);
    }

    /// <summary>Makes a handler the newest one, in place of an earlier one from the same host.</summary>
    /// <typeparam name="T">The type of handler.</typeparam>
    /// <param name="handlers">The handlers, oldest first.</param>
    /// <param name="name">The window name the handler answers for.</param>
    /// <param name="host">What registers the handler.</param>
    /// <param name="window">The window whose closing drops the handler, if the host is in one.</param>
    /// <param name="handler">The handler.</param>
    private static void Add<T>(List<NamedHandler<T>> handlers, string name, object host, System.Windows.Window? window, T handler)
    {
        _ = handlers.RemoveAll(entry => ReferenceEquals(entry.Host, host));
        handlers.Add(new(name, host, handler));
        if (window is null)
        {
            return;
        }

        EventHandler? closed = null;
        closed = (_, _) =>
        {
            window.Closed -= closed;
            _ = handlers.RemoveAll(entry => ReferenceEquals(entry.Host, host));
        };
        window.Closed += closed;
    }

    /// <summary>Gets the newest handler registered for a window name.</summary>
    /// <typeparam name="T">The type of handler.</typeparam>
    /// <param name="handlers">The handlers, oldest first.</param>
    /// <param name="owner">The window name.</param>
    /// <returns>The handler.</returns>
    /// <exception cref="InvalidOperationException">No handler is registered for the name.</exception>
    private static T GetNewest<T>(List<NamedHandler<T>> handlers, string owner)
    {
        for (var index = handlers.Count - 1; index >= 0; index--)
        {
            if (string.Equals(handlers[index].Name, owner, StringComparison.Ordinal))
            {
                return handlers[index].Handler;
            }
        }

        throw new InvalidOperationException("No listener found for message box.");
    }

    /// <summary>Reads the owner name and rejects a missing or blank name.</summary>
    /// <param name="requester">The view or view model that supplies the owner name.</param>
    /// <returns>The owner name used to find the message box handler.</returns>
    /// <exception cref="ArgumentException">The owner name is null, empty or whitespace.</exception>
    private static string GetValidatedOwner(ICanShowMessages requester)
    {
        ArgumentExceptionHelper.ThrowIfNullOrWhiteSpace(requester.Owner);
        return requester.Owner;
    }
}
