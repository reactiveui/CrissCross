// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.BBCode;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.BBCode;
#endif
using AvaloniaButton = Avalonia.Controls.Button;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the avalonia BBCode block tests share.</summary>
internal static class AvaloniaBBCodeBlockFixtures
{
    /// <summary>The expected number of parsed document children.</summary>
    internal const int ExpectedDocumentChildCount = 3;

    /// <summary>The expected number of safe rendered links.</summary>
    internal const int ExpectedSafeLinkCount = 2;

    /// <summary>The expected number of blocked rendered links.</summary>
    internal const int ExpectedBlockedLinkCount = 0;

    /// <summary>The expected font size from the size parameter.</summary>
    internal const double ExpectedFontSize = 18D;

    /// <summary>The accepted precision for a rendered font size.</summary>
    internal const double FontSizeTolerance = 0.001D;

    /// <summary>The minimum number of breaks contributed by layout markup.</summary>
    internal const int MinimumLayoutLineBreakCount = 3;

    /// <summary>Enumerates an inline tree in document order.</summary>
    /// <param name="inlines">The root inline collection.</param>
    /// <returns>The inline sequence.</returns>
    internal static IEnumerable<Inline> EnumerateInlines(InlineCollection? inlines)
    {
        if (inlines is null)
        {
            yield break;
        }

        foreach (var inline in inlines)
        {
            yield return inline;
            if (inline is Span span)
            {
                foreach (var child in EnumerateInlines(span.Inlines))
                {
                    yield return child;
                }
            }
        }
    }

    /// <summary>Gets the text represented by run inlines.</summary>
    /// <param name="inlines">The root inline collection.</param>
    /// <returns>The rendered text.</returns>
    internal static string GetRenderedText(InlineCollection? inlines)
    {
        var text = new StringBuilder();
        foreach (var inline in EnumerateInlines(inlines))
        {
            if (inline is Run run)
            {
                _ = text.Append(run.Text);
            }
        }

        return text.ToString();
    }

    /// <summary>Records command execution for command-link verification.</summary>
    internal sealed class RecordingCommand : ICommand
    {
        /// <inheritdoc/>
        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        /// <summary>Gets the most recent parameter.</summary>
        public string? Parameter { get; private set; }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => true;

        /// <inheritdoc/>
        public void Execute(object? parameter) => Parameter = parameter as string;
    }

    /// <summary>Records external BBCode link requests.</summary>
    internal sealed class ExternalLinkRecorder
    {
        /// <summary>Gets the most recently requested URI.</summary>
        public Uri? RequestedUri { get; private set; }

        /// <summary>Records an external link request.</summary>
        /// <param name="sender">The source BBCode block.</param>
        /// <param name="eventArgs">The requested link details.</param>
        internal void Record(object? sender, BBCodeLinkRequestedEventArgs eventArgs) => RequestedUri = eventArgs.Uri;

        /// <summary>Clears the recorded URI.</summary>
        internal void Reset() => RequestedUri = null;
    }
}
