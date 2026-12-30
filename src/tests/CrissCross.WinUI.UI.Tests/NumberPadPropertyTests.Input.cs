// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how <c>NumberPad</c> treats input without event data.</summary>
public sealed partial class NumberPadPropertyTests
{
    /// <summary>A letter for each handler in the order of the test name: R refuses input that has no event data and T takes it.</summary>
    private const string Answered = "RR";

    /// <summary>Each handler refuses input without event data, whether or not the control is enabled.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnPointerPressedAndOnPreviewKeyDown_WithoutEventData_AreRefused()
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        _ = await UiProperty.Sample(
            static () => new InputProbe(),
            Gen.Bool,
            (probe, isEnabled) =>
            {
                probe.IsEnabled = isEnabled;
                _ = seen.Add(probe.Answers());
                return true;
            });

        await Assert.That(string.Join(' ', seen)).IsEqualTo(Answered);
    }

    /// <summary>Sends input that has no event data.</summary>
    private sealed class InputProbe : NumberPad
    {
        /// <summary>Initializes a new instance of the <see cref="InputProbe"/> class.</summary>
        internal InputProbe()
            : base(new NumericPushButton())
        {
        }

        /// <summary>Sends each handler input without event data.</summary>
        /// <returns>A letter for each handler.</returns>
        internal string Answers()
        {
            var answers = new System.Text.StringBuilder();
            foreach (var send in (Action[])
            [
            () => OnPointerPressed(null!),
            () => OnPreviewKeyDown(null!),
        ])
            {
                try
                {
                    send();
                    _ = answers.Append('T');
                }
                catch (Exception error) when (error is not OutOfMemoryException)
                {
                    _ = answers.Append('R');
                }
            }

            return answers.ToString();
        }
    }
}
