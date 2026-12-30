// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using PasswordBox = CrissCross.Reactive.Avalonia.UI.Controls.PasswordBox;
using TextBox = CrissCross.Reactive.Avalonia.UI.Controls.TextBox;
#else
using CrissCross.Avalonia.UI.Controls;
using PasswordBox = CrissCross.Avalonia.UI.Controls.PasswordBox;
using TextBox = CrissCross.Avalonia.UI.Controls.TextBox;
#endif
using Button = Avalonia.Controls.Button;
using StackPanel = Avalonia.Controls.StackPanel;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the text entry tests share.</summary>
internal static class TextEntryPropertyFixtures
{
    /// <summary>The number of samples of the properties which show a window.</summary>
    internal const int Samples = 40;

    /// <summary>The most steps in one run.</summary>
    internal const int Steps = 12;

    /// <summary>The number pad key for the point button; lower keys are digits.</summary>
    internal const int Point = 10;

    /// <summary>The number pad key for the backspace button.</summary>
    internal const int Backspace = 11;

    /// <summary>The number pad key for clearing by code.</summary>
    internal const int Clear = 12;

    /// <summary>The number pad key for appending the point by code.</summary>
    internal const int PointByCode = 13;

    /// <summary>The steps a password box can take.</summary>
    internal enum Entry
    {
        /// <summary>Sets the password.</summary>
        Password = 0,

        /// <summary>Sets the text.</summary>
        Text = 1,

        /// <summary>Presses the eye.</summary>
        Reveal = 2,

        /// <summary>Presses the clear button.</summary>
        Clear = 3,
    }

    /// <summary>The steps a text box can take.</summary>
    internal enum Operation
    {
        /// <summary>Sets the text.</summary>
        Type = 0,

        /// <summary>Allows the placeholder or not.</summary>
        Placeholder = 1,

        /// <summary>Allows the clear button or not.</summary>
        Clearable = 2,

        /// <summary>Gives it focus.</summary>
        Focus = 3,

        /// <summary>Takes focus away.</summary>
        Blur = 4,

        /// <summary>Presses a button of its template.</summary>
        Clear = 5,

        /// <summary>Asks again for the flags.</summary>
        Refresh = 6,
    }

    /// <summary>Drives a text box and a model of it.</summary>
    /// <param name="steps">The steps.</param>
    /// <returns><see langword="true"/> when they always agree.</returns>
    internal static bool Follows(Drawn<Operation, string, bool>[] steps)
    {
        var box = new ExposedBox();
        var other = new Button();
        using ControlHost host = new(new StackPanel { Children = { box, other } });
        _ = other.Focus();
        var model = new BoxModel();
        foreach (var (kind, text, flag) in steps)
        {
            model.Apply(box, other, kind, text, flag);
            Dispatcher.UIThread.RunJobs();
            if (!model.Agrees(box))
            {
                return false;
            }
        }

        return Every.One(
            model.Agrees(box),
            box.Changes == model.Changes && box.TextNotices == model.Changes,
            box.PlaceholderChanges == model.Toggles,
            box.Gains == model.Gains && box.Losses == model.Losses,
            box.Clears == model.Clears);
    }

    /// <summary>Drives a password box and a model of it.</summary>
    /// <param name="steps">The steps.</param>
    /// <returns><see langword="true"/> when they always agree.</returns>
    internal static bool Keeps(Drawn<Entry, string>[] steps)
    {
        var box = new ExposedPassword();
        using ControlHost host = new(box);
        List<object?> announced = [];
        List<object?> routed = [];
        box.PasswordChanged += (_, e) => announced.Add(e);
        box.AddHandler(PasswordBox.PasswordChangedEvent, (_, e) => routed.Add(e));
        var model = Drawn.Of(string.Empty, false);
        var changes = 0;
        var presses = 0;
        foreach (var (kind, text) in steps)
        {
            var before = model.First;
            model = Enter(box, kind, text, model);
            changes += before == model.First ? 0 : 1;
            presses += kind >= Entry.Reveal ? 1 : 0;
            if (!Matches(box, model.First, model.Second))
            {
                return false;
            }
        }

        return Every.One(
            box.PasswordChar == '\u25CF', // black circle
            announced.Count == changes && routed.Count == changes,
            box.PasswordsChanged == changes && box.PasswordNotices == changes,
            box.TextsChanged >= changes,
            box.Presses == presses);
    }

    /// <summary>Runs one step on a password box.</summary>
    /// <param name="box">The box.</param>
    /// <param name="kind">The step.</param>
    /// <param name="text">The text for it.</param>
    /// <param name="model">The state before.</param>
    /// <returns>The state after.</returns>
    internal static Drawn<string, bool> Enter(PasswordBox box, Entry kind, string text, Drawn<string, bool> model)
    {
        switch (kind)
        {
            case Entry.Password:
                {
                    box.Password = text;
                    return new(text, model.Second);
                }

            case Entry.Text:
                {
                    box.Text = text;
                    return new(text, model.Second);
                }

            case Entry.Reveal:
                {
                    box.TemplateButtonCommand!.Execute("reveal");
                    return new(model.First, !model.Second);
                }

            default:
                {
                    box.TemplateButtonCommand!.Execute("clear");
                    return new(string.Empty, model.Second);
                }
        }
    }

    /// <summary>Compares a password box with the model.</summary>
    /// <param name="box">The box.</param>
    /// <param name="password">The password.</param>
    /// <param name="isRevealed">Whether it shows.</param>
    /// <returns><see langword="true"/> when they agree.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static bool Matches(PasswordBox box, string password, bool isRevealed) => Every.One(
        box.Password == password,
        (box.Text ?? string.Empty) == password,
        box.RevealPassword == isRevealed,
        box.IsPasswordRevealed == isRevealed);

    /// <summary>Presses keys on a number pad and keeps the string it should hold.</summary>
    /// <param name="keys">The keys: ten digits, the point, backspace, clear, and the point again.</param>
    /// <param name="allows">Whether the command may run.</param>
    /// <returns><see langword="true"/> when they agree.</returns>
    internal static bool Builds(int[] keys, bool allows)
    {
        var pressed = new List<object?>();
        var events = 0;
        var pad = new ExposedPad { NumberPressedCommand = new Gate(allows, pressed) };
        pad.NumberPressed += (_, _) => events++;
        using ControlHost host = new(pad);
        var value = new System.Text.StringBuilder();
        var appended = 0;
        foreach (var key in keys)
        {
            appended += Key(pad, host, key, value);
            if (pad.Value != value.ToString())
            {
                return false;
            }
        }

        pad.Backspace();
        value.Length = Math.Max(0, value.Length - 1);
        var isErased = pad.Value == value.ToString();
        pad.AppendDigit("7");
        if (value.ToString() == "0")
        {
            _ = value.Clear();
        }

        _ = value.Append('7');
        return Every.One(
            isErased && pad.Value == value.ToString(),
            events == appended + 1,
            pressed.Count == (allows ? appended + 1 : 0),
            pad.Templates == 1);
    }

    /// <summary>Presses one key and applies it to the model.</summary>
    /// <param name="pad">The pad.</param>
    /// <param name="host">Its window.</param>
    /// <param name="key">The key.</param>
    /// <param name="value">The model's string.</param>
    /// <returns>The digits appended.</returns>
    internal static int Key(NumberPad pad, ControlHost host, int key, System.Text.StringBuilder value)
    {
        if (key == Backspace)
        {
            host.Find<Button>("PART_ButtonBackspace").RaiseEvent(new(Button.ClickEvent));
            value.Length = Math.Max(0, value.Length - 1);
            return 0;
        }

        if (key == Clear)
        {
            pad.Clear();
            _ = value.Clear();
            return 0;
        }

        var digit = key < Point ? key.ToString(System.Globalization.CultureInfo.InvariantCulture) : ".";
        Press(pad, host, key, digit);
        if (digit == "." && value.ToString().Contains('.'))
        {
            return 0;
        }

        if (digit == "." && value.Length == 0)
        {
            _ = value.Append('0');
        }
        else if (digit != "." && value.ToString() == "0")
        {
            _ = value.Clear();
        }

        _ = value.Append(digit);
        return 1;
    }

    /// <summary>Presses a digit by its button or by code.</summary>
    /// <param name="pad">The pad.</param>
    /// <param name="host">Its window.</param>
    /// <param name="key">The key.</param>
    /// <param name="digit">What it appends.</param>
    internal static void Press(NumberPad pad, ControlHost host, int key, string digit)
    {
        if (key == PointByCode)
        {
            pad.AppendDigit(digit);
            return;
        }

        host.Find<Button>(digit == "." ? "PART_ButtonDecimal" : $"PART_Button{digit}").RaiseEvent(new(Button.ClickEvent));
    }

    /// <summary>What a text box should show.</summary>
    [System.Diagnostics.DebuggerDisplay("BoxModel: {_text}")]
    internal sealed class BoxModel
    {
        /// <summary>The text.</summary>
        private string? _text;

        /// <summary>Whether the placeholder is allowed.</summary>
        private bool _allowsPlaceholder = true;

        /// <summary>Whether the clear button is allowed.</summary>
        private bool _allowsClear = true;

        /// <summary>Whether it has focus.</summary>
        private bool _isFocused;

        /// <summary>Whether the clear button shows.</summary>
        private bool _isClearShown;

        /// <summary>Gets the changes of text.</summary>
        internal int Changes { get; private set; }

        /// <summary>Gets the changes of the placeholder setting.</summary>
        internal int Toggles { get; private set; }

        /// <summary>Gets the times focus was gained.</summary>
        internal int Gains { get; private set; }

        /// <summary>Gets the times focus was lost.</summary>
        internal int Losses { get; private set; }

        /// <summary>Gets the presses of the clear button.</summary>
        internal int Clears { get; private set; }

        /// <summary>Gets the times the flags were asked for again.</summary>
        internal int Refreshes { get; private set; }

        /// <summary>Runs a step on the box and the model.</summary>
        /// <param name="box">The box.</param>
        /// <param name="other">Something else to focus.</param>
        /// <param name="kind">The step.</param>
        /// <param name="text">The text to type.</param>
        /// <param name="flag">The setting to make.</param>
        internal void Apply(ExposedBox box, Button other, Operation kind, string text, bool flag)
        {
            switch (kind)
            {
                case Operation.Type:
                    {
                        box.Text = text;
                        SetText(text);
                        break;
                    }

                case Operation.Placeholder:
                    {
                        box.PlaceholderEnabled = flag;
                        Toggles += _allowsPlaceholder == flag ? 0 : 1;
                        _allowsPlaceholder = flag;
                        break;
                    }

                case Operation.Clearable:
                    {
                        box.ClearButtonEnabled = flag;
                        _allowsClear = flag;
                        break;
                    }

                case Operation.Focus:
                    {
                        _ = box.Focus();
                        Focus();
                        break;
                    }

                case Operation.Blur:
                    {
                        _ = other.Focus();
                        Blur();
                        break;
                    }

                case Operation.Clear:
                    {
                        box.TemplateButtonCommand!.Execute("clear");
                        Clears++;

                        // Clearing leaves an empty box as it is.
                        SetText(string.IsNullOrEmpty(_text) ? _text : string.Empty);
                        break;
                    }

                default:
                    {
                        Refreshes += box.Refresh() ? 1 : 0;
                        Reveal();
                        Hide();
                        break;
                    }
            }
        }

        /// <summary>Compares the box with the model.</summary>
        /// <param name="box">The box.</param>
        /// <returns><see langword="true"/> when they agree.</returns>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal bool Agrees(ExposedBox box) => Every.One(
            box.Text == _text,
            box.IsFocused == _isFocused,
            box.CurrentPlaceholderEnabled == (_allowsPlaceholder && string.IsNullOrEmpty(_text)),
            box.ShowClearButton == _isClearShown);

        /// <summary>Changes the text.</summary>
        /// <param name="text">The text.</param>
        private void SetText(string? text)
        {
            if (_text == text)
            {
                return;
            }

            _text = text;
            Changes++;
            Reveal();
        }

        /// <summary>Gains focus.</summary>
        private void Focus()
        {
            // A box which already has focus is not told again, so its flags stay as they are.
            var was = _isFocused;
            _isFocused = true;
            if (was)
            {
                return;
            }

            Gains++;
            Reveal();
        }

        /// <summary>Loses focus.</summary>
        private void Blur()
        {
            var was = _isFocused;
            _isFocused = false;
            if (!was)
            {
                return;
            }

            Losses++;
            Hide();
        }

        /// <summary>Shows the clear button for text while focused.</summary>
        private void Reveal() => _isClearShown = _allowsClear && _isFocused ? !string.IsNullOrEmpty(_text) : _isClearShown;

        /// <summary>Hides the clear button without focus.</summary>
        private void Hide() => _isClearShown &= !_allowsClear || _isFocused;
    }

    /// <summary>A command which may refuse.</summary>
    /// <param name="allows">Whether it may run.</param>
    /// <param name="runs">The parameters it ran with.</param>
    [System.Diagnostics.DebuggerDisplay("Gate")]
    internal sealed class Gate(bool allows, List<object?> runs) : System.Windows.Input.ICommand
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

    /// <summary>A text box which counts its notifications.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedBox: {Changes}")]
    internal sealed class ExposedBox : TextBox
    {
        /// <summary>Gets the changes of text.</summary>
        internal int Changes { get; private set; }

        /// <summary>Gets the changes of the placeholder setting.</summary>
        internal int PlaceholderChanges { get; private set; }

        /// <summary>Gets the changes of the text property heard.</summary>
        internal int TextNotices { get; private set; }

        /// <summary>Gets the times focus was gained.</summary>
        internal int Gains { get; private set; }

        /// <summary>Gets the times focus was lost.</summary>
        internal int Losses { get; private set; }

        /// <summary>Gets the presses of the clear button.</summary>
        internal int Clears { get; private set; }

        /// <inheritdoc/>
        protected override Type StyleKeyOverride => typeof(TextBox);

        /// <summary>Asks again for each flag.</summary>
        /// <returns><see langword="true"/> once each was asked for.</returns>
        internal bool Refresh() => Every.Ran(SetPlaceholderTextVisibility) && Every.Ran(RevealClearButton) && Every.Ran(HideClearButton);

        /// <inheritdoc/>
        protected override void OnTextChanged()
        {
            if (Every.Ran(base.OnTextChanged))
            {
                Changes++;
            }
        }

        /// <inheritdoc/>
        protected override void OnPlaceholderEnabledChanged()
        {
            if (Every.Ran(base.OnPlaceholderEnabledChanged))
            {
                PlaceholderChanges++;
            }
        }

        /// <inheritdoc/>
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property == TextProperty)
            {
                TextNotices++;
            }

            base.OnPropertyChanged(change);
        }

        /// <inheritdoc/>
        protected override void OnGotFocus(FocusChangedEventArgs e)
        {
            if (e is not null)
            {
                Gains++;
            }

            base.OnGotFocus(e!);
        }

        /// <inheritdoc/>
        protected override void OnLostFocus(FocusChangedEventArgs e)
        {
            if (e is not null)
            {
                Losses++;
            }

            base.OnLostFocus(e!);
        }

        /// <inheritdoc/>
        protected override void OnClearButtonClick()
        {
            if (Every.Ran(base.OnClearButtonClick))
            {
                Clears++;
            }
        }
    }

    /// <summary>A password box which counts its notifications.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedPassword: {PasswordsChanged}")]
    internal sealed class ExposedPassword : PasswordBox
    {
        /// <summary>Gets the changes of password.</summary>
        internal int PasswordsChanged { get; private set; }

        /// <summary>Gets the changes of text.</summary>
        internal int TextsChanged { get; private set; }

        /// <summary>Gets the template buttons pressed.</summary>
        internal int Presses { get; private set; }

        /// <summary>Gets the changes of the password property heard.</summary>
        internal int PasswordNotices { get; private set; }

        /// <inheritdoc/>
        protected override Type StyleKeyOverride => typeof(PasswordBox);

        /// <inheritdoc/>
        protected override void OnPasswordChanged()
        {
            if (Every.Ran(base.OnPasswordChanged))
            {
                PasswordsChanged++;
            }
        }

        /// <inheritdoc/>
        protected override void OnTextChanged()
        {
            if (Every.Ran(base.OnTextChanged))
            {
                TextsChanged++;
            }
        }

        /// <inheritdoc/>
        protected override void OnTemplateButtonClick(string? parameter)
        {
            if (parameter is not null)
            {
                Presses++;
            }

            base.OnTemplateButtonClick(parameter);
        }

        /// <inheritdoc/>
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property == PasswordProperty)
            {
                PasswordNotices++;
            }

            base.OnPropertyChanged(change);
        }
    }

    /// <summary>A number pad which counts its templates.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedPad: {Value}")]
    internal sealed class ExposedPad : NumberPad
    {
        /// <summary>Gets the templates applied.</summary>
        internal int Templates { get; private set; }

        /// <inheritdoc/>
        protected override Type StyleKeyOverride => typeof(NumberPad);

        /// <inheritdoc/>
        protected override void OnApplyTemplate(global::Avalonia.Controls.Primitives.TemplateAppliedEventArgs e)
        {
            if (e is not null)
            {
                Templates++;
            }

            base.OnApplyTemplate(e!);
        }
    }
}
