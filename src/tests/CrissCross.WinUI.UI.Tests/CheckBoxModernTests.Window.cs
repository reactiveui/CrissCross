// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.UI.Xaml;
using Windows.System;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Dock = CrissCross.Reactive.WinUI.UI.Controls.Dock;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Dock = CrissCross.WinUI.UI.Controls.Dock;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <see cref="CheckBoxModern"/> while it is shown.</summary>
public sealed partial class CheckBoxModernTests
{
    /// <summary>The size of the box.</summary>
    private const double BoxSize = 30D;

    /// <summary>A disabled box takes the value of its disabled state and reports it as not clicked.</summary>
    /// <param name="state">The disabled state.</param>
    /// <param name="startsChecked">The value before the box is disabled.</param>
    /// <param name="expected">The value and the reports afterwards.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(DisabledState.Checked, false, "True 1")]
    [Arguments(DisabledState.UnChecked, true, "False 1")]
    [Arguments(DisabledState.Ignore, true, "True 0")]
    public async Task Disabled_TakesTheDisabledValue(DisabledState state, bool startsChecked, string expected)
    {
        var seen = string.Empty;
        using var box = new CheckBoxModern { DisabledState = state, Checked = startsChecked };

        // An ignoring box never changes. A second box, disabled after it, shows that the delay has passed.
        using var witness = new CheckBoxModern { DisabledState = DisabledState.Checked };
        var panel = new Microsoft.UI.Xaml.Controls.StackPanel();
        panel.Children.Add(box);
        panel.Children.Add(witness);
        await TestWindow.Show(panel, async () =>
        {
            var reports = 0;
            var observed = 0;
            box.ValueChanged += (_, args) => reports += args.UserClicked ? 0 : 1;
            using var subscription = box.IsChecked.Subscribe(_ => observed++);
            box.IsEnabled = false;
            witness.IsEnabled = false;

            // Two delays of one length can end in either order, so a box that changes is waited for itself.
            _ = await TestWindow.WaitUntil(() => witness.Checked && (state == DisabledState.Ignore || reports == 1));
            seen = $"{box.Checked} {reports}";
            box.IsEnabled = true;
        });

        await Assert.That(seen).IsEqualTo(expected);
    }

    /// <summary>The primary button and the space bar toggle the box, and the pointer changes its state.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Input_TogglesTheBoxAndShowsThePointer()
    {
        var seen = string.Empty;
        using var box = new CheckBoxModern();
        await TestWindow.Show(box, () =>
        {
            var otherButton = CheckBoxModern.HandlePress(box, false);
            var untouched = box.Checked;
            var pressed = CheckBoxModern.HandlePress(box, true);
            var afterPress = box.Checked;
            var used = CheckBoxModern.HandleKey(box, VirtualKey.Space, true);
            var wrong = CheckBoxModern.HandleKey(box, VirtualKey.A, false);
            var space = CheckBoxModern.HandleKey(box, VirtualKey.Space, false);
            var afterSpace = box.Checked;
            box.IsEnabled = false;
            var whileDisabled = CheckBoxModern.HandlePress(box, true);
            box.IsEnabled = true;
            CheckBoxModern.SetPointerOver(box, true);
            var over = CurrentState(box);
            CheckBoxModern.SetPointerOver(box, false);
            seen = $"{otherButton} {untouched} {pressed} {afterPress}|{used} {wrong} {space} {afterSpace}|{whileDisabled} {over} {CurrentState(box)}";
        });

        await Assert.That(seen).IsEqualTo("False False True True|False False True False|True PointerOver Normal");
    }

    /// <summary>A command that cannot run disables the box, and only the current command is followed.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Command_ThatCannotRun_DisablesTheBox()
    {
        var seen = string.Empty;
        var first = new Gate { Open = true };
        var second = new Gate();
        using var box = new CheckBoxModern { DisabledState = DisabledState.Checked, Command = first, CommandParameter = "parameter" };
        var parent = new Microsoft.UI.Xaml.Controls.Grid();
        parent.Children.Add(box);
        await TestWindow.Show(parent, async () =>
        {
            var reports = 0;
            box.ValueChanged += (_, _) => reports++;
            first.Open = false;
            first.Tell();
            _ = await TestWindow.WaitUntil(() => reports == 1);
            var disabled = box.Checked;
            box.Command = second;
            var followed = $"{first.Followers} {second.Followers}";
            second.Open = true;
            second.Tell();
            _ = parent.Children.Remove(box);
            _ = await TestWindow.WaitUntil(() => second.Followers == 0);
            box.Command = first;
            seen = $"{disabled} {followed} {first.Followers}";
        });

        await Assert.That(seen).IsEqualTo("True 0 1 0");
    }

    /// <summary>The label follows the box size, the dock side and the shape while the box is shown.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Settings_WhileShown_UpdateTheBox()
    {
        var seen = string.Empty;
        var box = new CheckBoxModern { Text = "Label" };
        await TestWindow.Show(box, async () =>
        {
            var size = box.FontSize;
            box.AutoTextFontSize = true;
            box.BoxSize = BoxSize;
            box.CheckBoxTickFontSize = BoxSize;
            var scaled = box.FontSize;
            box.AutoTextFontSize = false;
            var restored = Math.Abs(box.FontSize - size) < 1D;
            box.BoxSize = 0D;
            box.AutoTextFontSize = true;
            foreach (var side in Enum.GetValues<Dock>())
            {
                box.DockSide = side;
            }

            box.RadioButtonStyle = true;
            box.Checked = true;
            var tick = box.TickText;
            box.CheckedSymbol = Icons.Cross;
            var cross = box.TickText;
            box.Checked = false;
            box.UncheckedSymbol = Icons.Bin;
            _ = box.ApplyTemplate();
            var warning = box.ShowWarning();
            var shown = box.WarningVisible;
            await warning;
            seen = $"{scaled} {restored} {tick} {cross} {box.TickText} {shown} {box.WarningVisible} {box.Checked}";
            box.Dispose();
            box.Dispose();
        });

        await Assert.That(seen).IsEqualTo("18 True P O 3 Visible Collapsed False");
    }

    /// <summary>The converter turns a dock side into a text alignment and back.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task DockToTextAlignment_ConvertsBothWays()
    {
        var converter = new DockToTextAlignmentConverter();
        List<object> results = [];
        foreach (var value in (object[])[Dock.Left, Dock.Right, Dock.Top, Dock.Bottom, (Dock)(-1), "other"])
        {
            results.Add(converter.Convert(value, typeof(TextAlignment), null!, string.Empty));
        }

        foreach (var value in (object[])[TextAlignment.Left, TextAlignment.Right, TextAlignment.Center, "other"])
        {
            results.Add(converter.ConvertBack(value, typeof(Dock), null!, string.Empty));
        }

        var seen = string.Join(" ", results);

        await Assert.That(seen).IsEqualTo("Left Right Center Center Left Left Left Right Left Left");
    }

    /// <summary>Reads the pointer state that the template is in.</summary>
    /// <param name="box">The check box.</param>
    /// <returns>The name of the state, or empty.</returns>
    private static string CurrentState(CheckBoxModern box)
    {
        var root = (FrameworkElement)Microsoft.UI.Xaml.Media.VisualTreeHelper.GetChild(box, 0);
        foreach (var group in VisualStateManager.GetVisualStateGroups(root))
        {
            foreach (var state in group.States)
            {
                if (string.Equals(state.Name, "PointerOver", StringComparison.Ordinal))
                {
                    return group.CurrentState?.Name ?? string.Empty;
                }
            }
        }

        return string.Empty;
    }

    /// <summary>A command whose ability to run the test sets.</summary>
    private sealed class Gate : ICommand
    {
        /// <summary>The handlers that listen.</summary>
        private EventHandler? _changed;

        /// <inheritdoc />
        public event EventHandler? CanExecuteChanged
        {
            add => _changed += value;
            remove => _changed -= value;
        }

        /// <summary>Gets or sets a value indicating whether the command can run.</summary>
        internal bool Open { get; set; }

        /// <summary>Gets the number of handlers.</summary>
        internal int Followers => _changed?.GetInvocationList().Length ?? 0;

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => Open;

        /// <inheritdoc />
        public void Execute(object? parameter)
        {
        }

        /// <summary>Tells the handlers that the ability to run changed.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Tell() => _changed?.Invoke(this, EventArgs.Empty);
    }
}
