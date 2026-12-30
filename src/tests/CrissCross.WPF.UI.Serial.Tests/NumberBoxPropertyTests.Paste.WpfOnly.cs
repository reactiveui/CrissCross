// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks pasting into <c>NumberBox</c>.</summary>
public sealed partial class NumberBoxPropertyTests
{
    /// <summary>The longest wait for the clipboard.</summary>
    private const int ClipboardSeconds = 30;

    /// <summary>The largest value of the pasting box.</summary>
    private const int PasteLimit = 100;

    /// <summary>What "1." followed by a pasted "5" reads as.</summary>
    private const double OneAndAHalf = 1.5;

    /// <summary>What a minus sign followed by a pasted "5" reads as.</summary>
    private const double MinusFive = -5;

    /// <summary>Verifies pasted text ends the same way as typed text: it is checked when focus leaves.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures("en-US", "ja-JP", "")]
    public async Task Paste_IsCheckedWhenFocusLeaves_LikeTypedText()
    {
        await Assert.That(Passes()).IsTrue();

        static bool Passes()
        {
            var numbers = Gen.Int[-PasteLimit, PasteLimit * PasteLimit];
            Gen.OneOf(
                numbers.Select(static value => value.ToString(CultureInfo.CurrentCulture)),
                numbers.Select(static value => value.ToString("N2", CultureInfo.GetCultureInfo("de-DE"))),
                numbers.Select(static value => value.ToString("N2", CultureInfo.CurrentCulture)),
                Gen.String[Gen.Char['a', 'z'], 1, 8]).Sample(
                static text =>
                {
                    var pasted = PasteBox();
                    pasted.SelectAll();
                    PasteText(pasted, text);
                    var typed = PasteBox();
                    typed.SelectAll();
                    typed.SelectedText = text;

                    // Nothing is checked until focus leaves.
                    var before = pasted.Text == text && typed.Text == text
                        && Holds(pasted, 1) && Holds(typed, 1);
                    pasted.Leave();
                    typed.Leave();
                    var same = before && pasted.Text == typed.Text && Nullable.Equals(pasted.Value, typed.Value)
                        && pasted.Value is >= -PasteLimit and <= PasteLimit;
                    return same
                        ? true
                        : throw new InvalidOperationException(
                            $"Before {before}; pasted '{pasted.Text}' = {pasted.Value}; typed '{typed.Text}' = {typed.Value}.");
                },
                iter: 60,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies what each kind of pasted text reads as before and after focus leaves, in English.</summary>
    /// <param name="pasted">The pasted text.</param>
    /// <param name="shown">The text after focus leaves.</param>
    /// <param name="value">The value after focus leaves.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures("en-US", "ja-JP", "")]
    [Arguments("42", "42", 42)]
    [Arguments("500", "100", 100)]
    [Arguments("-500", "-100", -100)]
    [Arguments("abc", "1", 1)]
    [Arguments("nan", "1", 1)]
    [Arguments("1.234,50", "1", 1)]
    [Arguments("1,5", "15", 15)]
    public async Task Paste_ReadsAsTypedText(string pasted, string shown, int value)
    {
        await Assert.That(Passes()).IsTrue();

        bool Passes()
        {
            var box = PasteBox();
            box.SelectAll();
            PasteText(box, pasted);
            var before = box.Text == pasted && Holds(box, 1);
            box.Leave();
            return before && box.Text == shown && Holds(box, value);
        }
    }

    /// <summary>Verifies a paste completes a half-typed number, and an override is told about it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures("de-DE", "fr-FR", "tr-TR")]
    public async Task Paste_CompletesHalfTypedText_AndTellsAnOverride()
    {
        await Assert.That(Passes()).IsTrue();

        static bool Passes()
        {
            var separator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
            var negative = CultureInfo.CurrentCulture.NumberFormat.NegativeSign;
            foreach (var (start, expected) in new[] { Drawn.Of($"1{separator}", OneAndAHalf), Drawn.Of(negative, MinusFive) })
            {
                var box = PasteBox();
                box.Text = start;
                box.CaretIndex = start.Length;
                PasteText(box, "5");
                box.Leave();
                if (box.Pastes != 1 || !Holds(box, expected))
                {
                    return false;
                }
            }

            return true;
        }
    }

    /// <summary>Verifies pasting a number past the maximum ends as typing it does.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Paste_PastTheMaximum_EndsAsTyping()
    {
        Drawn<string, string, double?, string, double?> seen = default;
        var pasted = PasteBox();
        pasted.SelectAll();
        PasteText(pasted, "7803");
        var before = pasted.Text;
        var typed = PasteBox();
        typed.SelectAll();
        typed.SelectedText = "7803";
        pasted.Leave();
        typed.Leave();
        seen = Drawn.Of(before, pasted.Text, pasted.Value, typed.Text, typed.Value);

        using (Assert.Multiple())
        {
            await Assert.That(seen.First).IsEqualTo("7803");
            await Assert.That(seen.Fifth).IsEqualTo(PasteLimit);
            await Assert.That(seen.Third).IsEqualTo(PasteLimit);
            await Assert.That(seen.Second).IsEqualTo(seen.Fourth);
        }
    }

    /// <summary>Puts text on the clipboard and pastes it into a box.</summary>
    /// <param name="box">The box.</param>
    /// <param name="text">The text.</param>
    /// <exception cref="TimeoutException">The box never received the paste.</exception>
    /// <remarks>
    /// The pasted data is given to the paste itself, because the clipboard can hold something else by then: a clipboard
    /// manager, such as the one of the hidden display the Wine runs use, can put back what was there before.
    /// </remarks>
    private static void PasteText(PastingNumberBox box, string text)
    {
        // The test processes of every target run together and share one clipboard.
        using var clipboard = new Mutex(false, "CrissCross.Tests.Clipboard");
        _ = clipboard.WaitOne(TimeSpan.FromSeconds(ClipboardSeconds));
        DataObjectPastingEventHandler give = (_, args) => args.DataObject = new DataObject(DataFormats.UnicodeText, text);
        DataObject.AddPastingHandler(box, give);
        try
        {
            // A paste does nothing, without an error, while another owner holds the clipboard.
            var previous = box.Text;
            var started = Stopwatch.GetTimestamp();
            do
            {
                if (Stopwatch.GetElapsedTime(started) > TimeSpan.FromSeconds(ClipboardSeconds))
                {
                    throw new TimeoutException("The box never received the paste.");
                }

                Clipboard.SetText(text);
                box.Paste();
                box.Dispatcher.Invoke(static () => { }, System.Windows.Threading.DispatcherPriority.Background);
            }
            while (box.Text == previous && previous != text);
        }
        finally
        {
            DataObject.RemovePastingHandler(box, give);
            clipboard.ReleaseMutex();
        }
    }

    /// <summary>Checks a box holds a value.</summary>
    /// <param name="box">The box.</param>
    /// <param name="expected">The value.</param>
    /// <returns>True when it does.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool Holds(NumberBox box, double expected) =>
        box.Value is { } value && DoubleComparison.AreClose(value, expected);

    /// <summary>Creates a box holding one, with a small range.</summary>
    /// <returns>The box.</returns>
    private static PastingNumberBox PasteBox() => new() { Minimum = -PasteLimit, Maximum = PasteLimit, Value = 1 };

    /// <summary>A number box that counts the pastes its override sees.</summary>
    [DebuggerDisplay("PastingNumberBox: {Value}")]
    private sealed class PastingNumberBox : NumberBox
    {
        /// <summary>Gets the number of pastes.</summary>
        internal int Pastes { get; private set; }

        /// <summary>Leaves the box.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Leave() => OnLostFocus(new(LostFocusEvent));

        /// <inheritdoc/>
        protected override void OnClipboardPaste(object sender, DataObjectPastingEventArgs e)
        {
            Pastes++;
            base.OnClipboardPaste(sender, e);
        }
    }
}
