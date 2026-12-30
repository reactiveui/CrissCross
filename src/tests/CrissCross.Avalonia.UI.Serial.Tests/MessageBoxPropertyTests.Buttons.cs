// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Library = CrissCross.Reactive.Avalonia.UI.Controls.MessageBox;
#else
using CrissCross.Avalonia.UI.Controls;
using Library = CrissCross.Avalonia.UI.Controls.MessageBox;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>MessageBox</c>.</summary>
public sealed partial class MessageBoxPropertyTests
{
    /// <summary>The longest wait for a box to close, in seconds.</summary>
    private const int CloseSeconds = 20;

    /// <summary>Checks each button closes the box with its result, and a refused close keeps no result.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ShowDialogAsync_EndsWithTheButtonPressed()
    {
        foreach (var button in Enum.GetValues<MessageBoxButton>())
        {
            ProbeBox box = new();
            var result = box.ShowDialogAsync();
            box.Press(button);
            var expected = button switch
            {
                MessageBoxButton.Primary => MessageBoxResult.Primary,
                MessageBoxButton.Secondary => MessageBoxResult.Secondary,
                _ => MessageBoxResult.None,
            };

            await Assert.That(await result.WaitAsync(TimeSpan.FromSeconds(CloseSeconds))).IsEqualTo(expected);
            await Assert.That(box.Closings).IsEqualTo(1);
            await Assert.That(box.Ends).IsEqualTo(1);
        }
    }

    /// <summary>Checks a cancelled request is refused before the box opens.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnButtonClickAndOnClosingAndOnClosed_AreNotReachedWhenCancelled() =>
        await Assert.That(static () => Gen.Bool.Sample(
            static owned =>
            {
                ProbeBox box = new();
                var owner = owned ? new global::Avalonia.Controls.Window() : null;
                var task = box.ShowDialogAsync(owner, new(true));
                return task.IsCanceled && box.Ends == 0 && box.Closings == 0;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>A box which shows its protected members.</summary>
    [System.Diagnostics.DebuggerDisplay("ProbeBox: {Title}")]
    private sealed class ProbeBox : Library
    {
        /// <summary>Gets how often closing was asked.</summary>
        internal int Closings { get; private set; }

        /// <summary>Gets how often the box closed.</summary>
        internal int Ends { get; private set; }

        /// <inheritdoc/>
        protected override Type StyleKeyOverride => typeof(Library);

        /// <summary>Presses a button.</summary>
        /// <param name="button">The button.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Press(MessageBoxButton button) => OnButtonClick(button);

        /// <inheritdoc/>
        protected override void OnClosing(global::Avalonia.Controls.WindowClosingEventArgs e)
        {
            Closings++;
            base.OnClosing(e);
        }

        /// <inheritdoc/>
        protected override void OnClosed(EventArgs e)
        {
            Ends++;
            base.OnClosed(e);
        }
    }
}
