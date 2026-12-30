// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.UI.Xaml;
using NativePasswordBox = Microsoft.UI.Xaml.Controls.PasswordBox;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using PasswordBox = CrissCross.Reactive.WinUI.UI.Controls.PasswordBox;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using PasswordBox = CrissCross.WinUI.UI.Controls.PasswordBox;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks a <see cref="PasswordBox"/> in a window.</summary>
public sealed partial class PasswordBoxTests
{
    /// <summary>The first password.</summary>
    private const string First = "secret";

    /// <summary>The password typed into the input.</summary>
    private const string Typed = "typed";

    /// <summary>The parameter of the reveal button.</summary>
    private const string Reveal = "reveal";

    /// <summary>The box shows its pointer state while the pointer is over it, and its normal state after.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task SetPointerOver_ShowsAndHidesThePointerState()
    {
        const string Normal = "Normal";
        const string PointerOver = "PointerOver";
        var box = new PasswordBox();
        string? over = null;
        string? left = null;
        await TestWindow.Show(box, () =>
        {
            box.SetPointerOver(true);
            over = ShownSamples.State(box, Normal, PointerOver);
            box.SetPointerOver(false);
            left = ShownSamples.State(box, Normal, PointerOver);
        });

        await Assert.That(over).IsEqualTo(PointerOver);
        await Assert.That(left).IsEqualTo(Normal);
    }

    /// <summary>The password, the mask and the reveal button stay in step with the input.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Input_FollowsThePasswordAndTheButtons()
    {
        var seen = string.Empty;
        var box = new PasswordBox { Password = First };
        var changes = 0;
        box.PasswordChanged += (_, _) => changes++;
        await TestWindow.Show(box, async () =>
        {
            var input = TestWindow.Find<NativePasswordBox>(box, "PART_Input")!;
            List<string> steps = [$"{input.Password} {box.Text}"];
            box.PasswordChar = '#';
            steps.Add($"{input.PasswordChar} {box.Text}");
            Run(box, Reveal);
            steps.Add($"{box.IsPasswordRevealed} {box.Text} {input.PasswordRevealMode}");
            Run(box, Reveal);
            steps.Add($"{box.IsPasswordRevealed} {input.PasswordRevealMode}");
            input.Password = Typed;
            _ = await TestWindow.WaitUntil(() => box.Password == Typed);
            steps.Add($"{box.Password} {box.CurrentPlaceholderEnabled}");
            _ = box.Focus(FocusState.Programmatic);
            box.SelectAll();
            _ = await TestWindow.WaitUntil(() => box.ShowClearButton);
            steps.Add($"{box.ShowClearButton}");
            Run(box, null);
            steps.Add($"{box.Password.Length} {input.Password.Length} {box.CurrentPlaceholderEnabled}");
            box.PlaceholderEnabled = false;
            box.RevealButtonEnabled = false;
            box.ClearButtonEnabled = false;
            box.IsEnabled = false;
            steps.Add($"{box.CurrentPlaceholderEnabled}");
            box.IsEnabled = true;
            _ = box.ApplyTemplate();
            seen = string.Join('|', steps);
        });

        await Assert.That(seen).IsEqualTo("secret ******|# ######|True secret Visible|False Hidden|typed False|True|0 0 True|False");
    }

    /// <summary>Settings made before the template exists are kept.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Settings_WithoutATemplate_AreKept()
    {
        var box = new PasswordBox { PasswordChar = '#', Password = First };
        box.SelectAll();
        Run(box, Reveal);
        var seen = ($"{box.IsPasswordRevealed} {box.Text}");

        await Assert.That(seen).IsEqualTo($"True {First}");
    }

    /// <summary>Runs the command of the template buttons.</summary>
    /// <param name="box">The box.</param>
    /// <param name="parameter">The parameter.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Run(PasswordBox box, string? parameter) => ((ICommand)box.TemplateButtonCommand).Execute(parameter);
}
