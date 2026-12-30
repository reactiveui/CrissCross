// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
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

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>PasswordBox</c>.</summary>
public sealed partial class PasswordBoxPropertyTests
{
    /// <summary>The command that shows the password.</summary>
    private const string RevealCommand = "reveal";

    /// <summary>The password used by the password box.</summary>
    private const string Secret = "secret";

    /// <summary>The text used where its content does not matter.</summary>
    private const string Text = "text";

    /// <summary>Verifies Password keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Password_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new PasswordBox(),
            PasswordBox.PasswordProperty,
            UiValues.Text,
            static (owner, value) => owner.Password = value,
            static owner => owner.Password)).IsTrue();

    /// <summary>Verifies PasswordChar reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PasswordChar_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new PasswordBox(),
            PasswordBox.PasswordCharProperty,
            static owner => owner.PasswordChar)).IsTrue();

    /// <summary>Verifies IsPasswordRevealed reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsPasswordRevealed_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new PasswordBox(),
            PasswordBox.IsPasswordRevealedProperty,
            static owner => owner.IsPasswordRevealed)).IsTrue();

    /// <summary>Verifies RevealButtonEnabled keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RevealButtonEnabled_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new PasswordBox(),
            PasswordBox.RevealButtonEnabledProperty,
            UiValues.Flag,
            static (owner, value) => owner.RevealButtonEnabled = value,
            static owner => owner.RevealButtonEnabled)).IsTrue();

    /// <summary>Verifies putting text over a selection of the masked text changes those characters and no others.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedText_ReplacesTheSameCharactersOfThePassword()
    {
        var words = Gen.String[Gen.Char['a', 'f'], 0, 8];
        await Assert.That(await UiProperty.Sample(
            static () => new PasswordBox(),
            Gen.Select(words, Gen.Int[0, 8], Gen.Int[0, 8], words, Drawn.Of),
            static (box, edit) =>
            {
                var (password, from, count, input) = edit;
                var start = Math.Min(from, password.Length);
                var length = Math.Min(count, password.Length - start);
                box.Password = password;
                box.Select(start, length);
                box.SelectedText = input;
                return box.Password == password[..start] + input + password[(start + length)..]
                    && box.Text == new string(box.PasswordChar, box.Password.Length);
            })).IsTrue();
    }

    /// <summary>Verifies raising the routed event calls the PasswordChanged handlers until they are removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PasswordChanged_ReachesItsHandlers() =>
        await Assert.That(await UiProperty.Sample(
            static () => new PasswordBox(),
            UiValues.Count,
            static (owner, times) =>
            {
                var calls = 0;
                EventHandler<RoutedEventArgs> handler = (_, _) => calls++;
                owner.PasswordChanged += handler;
                for (var i = 0; i < times; i++)
                {
                    owner.RaiseEvent(new(PasswordBox.PasswordChangedEvent));
                }

                owner.PasswordChanged -= handler;
                owner.RaiseEvent(new(PasswordBox.PasswordChangedEvent));
                return calls == times;
            })).IsTrue();

    /// <summary>A revealed password that already matches its text is left, and a cleared password empties the box.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Password_MatchingOrCleared_IsAccepted()
    {
        var revealed = new PasswordBox();
        ((ICommand)revealed.TemplateButtonCommand).Execute(RevealCommand);
        revealed.Text = Secret;
        revealed.Password = Secret;
        var hidden = new PasswordBox { Password = Secret };
        hidden.Password = null!;
        await Assert.That(revealed.IsPasswordRevealed && revealed.Text == Secret && hidden.Text.Length == 0).IsTrue();
    }

    /// <summary>A password box told its password changed when the text already matches leaves it alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnPasswordChanged_LeavesMatchingText()
    {
        var box = new RepeatingPasswordBox { Password = Text };
        ((ICommand)box.TemplateButtonCommand).Execute(RevealCommand);
        box.RepeatChange();
        await Assert.That(box.Text == Text).IsTrue();
    }

    /// <summary>Verifies typing keeps a one-way binding on the password, masked or revealed.</summary>
    /// <param name="revealed">Whether the password is shown as typed.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task OneWayPasswordBinding_SurvivesTyping(bool revealed)
    {
        const string Typed = "typed";
        var box = new PasswordBox();
        var source = new FrameworkElement { Tag = string.Empty };
        _ = box.SetBinding(PasswordBox.PasswordProperty, new Binding(nameof(FrameworkElement.Tag)) { Source = source, Mode = BindingMode.OneWay });
        if (revealed)
        {
            ((ICommand)box.TemplateButtonCommand).Execute(RevealCommand);
        }

        // Typing leaves the new characters before the caret, as replacing the selection does.
        box.SelectedText = Typed;
        await Assert.That(box.IsPasswordRevealed == revealed && BindingOperations.IsDataBound(box, PasswordBox.PasswordProperty) && box.Password.Length > 0).IsTrue();
    }

    /// <summary>Invokes the protected change of a password box.</summary>
    private sealed class RepeatingPasswordBox : PasswordBox
    {
        /// <summary>Reports that the password changed.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void RepeatChange() => OnPasswordChanged();
    }
}
