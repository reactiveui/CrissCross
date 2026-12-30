// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Extensions;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Extensions;
#endif
using Border = Avalonia.Controls.Border;
using Button = Avalonia.Controls.Button;
using CheckBox = Avalonia.Controls.CheckBox;
using Rect = Avalonia.Rect;
using StackPanel = Avalonia.Controls.StackPanel;
using TextBox = Avalonia.Controls.TextBox;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the service forwarding tests share.</summary>
internal static class ServiceForwardingPropertyFixtures
{
    /// <summary>The number of samples of the slower properties.</summary>
    internal const int Samples = 30;

    /// <summary>The deepest nesting of panels.</summary>
    internal const int Deepest = 5;

    /// <summary>The longest timeout in seconds.</summary>
    internal const int Longest = 20;

    /// <summary>The overloads of showing a snackbar.</summary>
    internal const int Overloads = 6;

    /// <summary>The overloads of showing a snackbar.</summary>
    internal enum Overload
    {
        /// <summary>A title and message.</summary>
        Plain = 0,

        /// <summary>With an appearance.</summary>
        Appearance = 1,

        /// <summary>With an icon.</summary>
        Icon = 2,

        /// <summary>With a timeout.</summary>
        Timeout = 3,

        /// <summary>With an appearance and a timeout.</summary>
        AppearanceAndTimeout = 4,

        /// <summary>With an icon and a timeout.</summary>
        IconAndTimeout = 5,
    }

    /// <summary>Shows a snackbar through one overload.</summary>
    /// <param name="service">The service.</param>
    /// <param name="overload">Which overload.</param>
    /// <param name="title">The title.</param>
    /// <param name="message">The message.</param>
    /// <param name="appearance">The appearance.</param>
    /// <param name="icon">The icon.</param>
    /// <param name="timeout">The timeout.</param>
    /// <returns>What the service ought to have been asked for.</returns>
    internal static ShownSnackbar Show(
        Recorder service,
        int overload,
        string title,
        string message,
        ControlAppearance appearance,
        IIconElement icon,
        TimeSpan timeout)
    {
        var usual = service.DefaultTimeOut;
        ISnackbarService snackbar = service;
        switch ((Overload)overload)
        {
            case Overload.Plain:
                {
                    snackbar.Show(title, message);
                    return new(title, message, ControlAppearance.Secondary, null, usual);
                }

            case Overload.Appearance:
                {
                    snackbar.Show(title, message, appearance);
                    return new(title, message, appearance, null, usual);
                }

            case Overload.Icon:
                {
                    snackbar.Show(title, message, icon);
                    return new(title, message, ControlAppearance.Secondary, icon, usual);
                }

            case Overload.Timeout:
                {
                    snackbar.Show(title, message, timeout);
                    return new(title, message, ControlAppearance.Secondary, null, timeout);
                }

            case Overload.AppearanceAndTimeout:
                {
                    snackbar.Show(title, message, appearance, timeout);
                    return new(title, message, appearance, null, timeout);
                }

            default:
                {
                    snackbar.Show(title, message, icon, timeout);
                    return new(title, message, ControlAppearance.Secondary, icon, timeout);
                }
        }
    }

    /// <summary>Determines whether an action throws.</summary>
    /// <typeparam name="TException">The exception expected.</typeparam>
    /// <param name="action">The action.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    internal static bool Refuses<TException>(Action action)
        where TException : Exception
    {
        try
        {
            action();
            return false;
        }
        catch (TException)
        {
            return true;
        }
    }

    /// <summary>A snackbar service which records what it is asked to show.</summary>
    [System.Diagnostics.DebuggerDisplay("Recorder: {Shown}")]
    internal sealed class Recorder : ISnackbarService
    {
        /// <inheritdoc/>
        public TimeSpan DefaultTimeOut { get; set; } = TimeSpan.FromSeconds(Deepest);

        /// <summary>Gets what was last shown.</summary>
        internal ShownSnackbar Shown { get; private set; }

        /// <inheritdoc/>
        public void SetSnackbarPresenter(SnackbarPresenter contentPresenter) => throw new NotSupportedException();

        /// <inheritdoc/>
        public SnackbarPresenter GetSnackbarPresenter() => throw new NotSupportedException();

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void Show(string title, string message, ControlAppearance appearance, IIconElement? icon, TimeSpan timeout) =>
            Shown = new(title, message, appearance, icon, timeout);
    }
}
