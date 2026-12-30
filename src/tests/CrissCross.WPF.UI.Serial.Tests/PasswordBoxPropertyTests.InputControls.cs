// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif
using PasswordBox = CrissCross.
#if REACTIVELIST_REACTIVE
    Reactive.
#endif
    WPF.UI.Controls.PasswordBox;
using StackPanel = System.Windows.Controls.StackPanel;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>PasswordBox</c>.</summary>
public sealed partial class PasswordBoxPropertyTests
{
    /// <summary>Verifies typing and deleting keep the password while the box shows only the mask.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PasswordBox_KeepsWhatIsTyped()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Bool, Gen.Int[0, 100], Gen.Char['a', 'z'], Drawn.Of).Array[1, 8].Sample(
                static edits =>
                {
                    var box = new ProbePasswordBox();
                    box.BeginInit();
                    box.EndInit();
                    var model = string.Empty;
                    var raised = 0;
                    box.PasswordChanged += (_, _) => raised++;
                    foreach (var (delete, place, letter) in edits)
                    {
                        if (delete && model.Length > 0)
                        {
                            var at = place % model.Length;
                            box.Select(at, 1);
                            box.SelectedText = string.Empty;
                            model = model.Remove(at, 1);
                        }
                        else
                        {
                            var at = place % (model.Length + 1);
                            box.Select(at, 0);
                            box.SelectedText = letter.ToString();
                            model = model.Insert(at, letter.ToString());
                        }

                        if (box.Password != model || box.Text != new string(box.PasswordChar, model.Length))
                        {
                            return false;
                        }
                    }

                    return raised > 0;
                },
                iter: 25,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies revealing shows the password and hiding masks it again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PasswordBox_RevealsOnRequest() =>
        await Assert.That(await UiProperty.Sample(
            static () =>
            {
                var box = new ProbePasswordBox();
                box.BeginInit();
                box.EndInit();
                return box;
            },
            Gen.Select(Gen.String[Gen.Char.AlphaNumeric, 0, 6], Gen.String[Gen.Char.AlphaNumeric, 1, 6], Drawn.Of),
            static (box, values) =>
            {
                var (first, second) = values;
                box.Password = first;
                box.Changed();
                var masked = box.Text == new string(box.PasswordChar, first.Length);
                box.Press("reveal");
                var revealed = box.IsPasswordRevealed && box.Text == first;
                box.CharChanged();
                box.Text = second;
                var typed = box.Password == second;
                box.Password = first;
                var copied = box.Text == first;
                box.Press("reveal");
                box.PasswordChar = '#';
                var remasked = !box.IsPasswordRevealed && box.Text == new string('#', first.Length);
                box.RevealModeChanged();
                box.Press("clear");
                box.PasswordChar = '*';
                return masked && revealed && typed && copied && remasked;
            })).IsTrue();

    /// <summary>A password box that lets the tests reach its protected members.</summary>
    [DebuggerDisplay("ProbePasswordBox: {Password}")]
    private sealed class ProbePasswordBox : PasswordBox
    {
        /// <summary>Reports the password changed.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Changed() => OnPasswordChanged();

        /// <summary>Reports the mask character changed.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void CharChanged() => OnPasswordCharChanged();

        /// <summary>Reports the reveal mode changed.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void RevealModeChanged() => OnPasswordRevealModeChanged();

        /// <summary>Presses a template button.</summary>
        /// <param name="parameter">The button.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Press(string parameter) => OnTemplateButtonClick(parameter);
    }
}
