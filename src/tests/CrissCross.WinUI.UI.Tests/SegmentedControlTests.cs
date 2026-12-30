// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using RadioButton = CrissCross.Reactive.WinUI.UI.Controls.RadioButton;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using RadioButton = CrissCross.WinUI.UI.Controls.RadioButton;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <see cref="SegmentedControl"/>.</summary>
public sealed partial class SegmentedControlTests
{
    /// <summary>A segment is selected when its key is the selected key, with the same case.</summary>
    /// <param name="selectedKey">The selected key.</param>
    /// <param name="expected">Whether the segment is selected.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("day", true)]
    [Arguments("Day", false)]
    [Arguments("week", false)]
    [Arguments(null, false)]
    public async Task IsSelected_ComparesTheKey(string? selectedKey, bool expected) =>
        await Assert.That(SegmentedControl.IsSelected(new SegmentItem("day", "Day"), selectedKey)).IsEqualTo(expected);

    /// <summary>An item that is not a segment is never selected.</summary>
    /// <param name="item">The item.</param>
    /// <param name="selectedKey">The selected key.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("day", "day")]
    [Arguments(null, "day")]
    [Arguments(null, null)]
    public async Task IsSelected_IgnoresOtherItems(object? item, string? selectedKey) =>
        await Assert.That(SegmentedControl.IsSelected(item, selectedKey)).IsFalse();

    /// <summary>The segments follow the selected key, and checking a segment selects its key.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Segments_FollowTheSelection()
    {
        const string first = "one";
        const string second = "two";
        var seen = string.Empty;
        var own = new RadioButton { Content = "own" };
        var control = new SegmentedControl();
        await TestWindow.Show(control, async () =>
        {
            SegmentItem[] segments = [new(first, "One"), new(second, "Two")];
            control.SelectionState = new(segments, second);
            _ = await TestWindow.WaitUntil(() => control.ContainerFromIndex(1) is RadioButton);
            var before = Marks(control);
            control.SelectedKey = first;
            var moved = Marks(control);
            control.SelectionChangedCommand = new IdleCommand();
            ((RadioButton)control.ContainerFromIndex(1)).IsChecked = true;
            var picked = control.SelectedKey;
            control.SelectionState = null;
            control.ItemsSource = null;
            control.Items.Add(own);
            control.Items.Add("plain");
            control.SelectedKey = "none";
            seen = $"{before}|{moved}|{picked}|{control.SelectionState is null}";
        });

        await Assert.That(seen).IsEqualTo("False True|True False|two|True");
    }

    /// <summary>Gets which segments are checked.</summary>
    /// <param name="control">The control.</param>
    /// <returns>The marks.</returns>
    private static string Marks(SegmentedControl control)
    {
        List<bool> marks = [];
        for (var i = 0; i < control.Items.Count; i++)
        {
            marks.Add(control.ContainerFromIndex(i) is RadioButton { IsChecked: true });
        }

        return string.Join(" ", marks);
    }

    /// <summary>A command that does nothing.</summary>
    private sealed class IdleCommand : ICommand
    {
        /// <inheritdoc />
        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => true;

        /// <inheritdoc />
        public void Execute(object? parameter)
        {
        }
    }
}
