// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Automation.Provider;
using Windows.System;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using AutoSuggestBox = CrissCross.Reactive.WinUI.UI.Controls.AutoSuggestBox;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using AutoSuggestBox = CrissCross.WinUI.UI.Controls.AutoSuggestBox;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <see cref="AutoSuggestBox"/> with its template in a window.</summary>
public sealed partial class AutoSuggestBoxTests
{
    /// <summary>The first suggestion.</summary>
    private const string First = "Alpha";

    /// <summary>The second suggestion.</summary>
    private const string Second = "Beta";

    /// <summary>The width of the box.</summary>
    private const double BoxWidth = 200D;

    /// <summary>Typed text filters the suggestions and opens the list, and a selection replaces the text.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Typing_FiltersAndSelectingReplacesTheText()
    {
        var seen = string.Empty;
        await Run(async (box, input, list, other) =>
        {
            List<string> reasons = [];
            List<object> chosen = [];
            box.TextChanged += (_, args) => reasons.Add($"{args.Reason} {args.Text}");
            box.SuggestionChosen += (_, args) => chosen.Add(args.SelectedItem!);
            _ = box.Focus();
            input.Text = "a";
            _ = await TestWindow.WaitUntil(() => box.IsSuggestionListOpen && list.Items.Count == Items().Count);
            input.Text = "Al";
            _ = await TestWindow.WaitUntil(() => list.Items.Count == 1);
            list.SelectedIndex = 0;
            _ = await TestWindow.WaitUntil(() => box.Text == First && reasons.Count == 3);
            var replaced = $"{box.Text} {input.Text} {input.SelectionStart} {box.IsSuggestionListOpen}";
            box.Text = Second;
            _ = await TestWindow.WaitUntil(() => input.Text == Second && reasons.Count == 4);
            box.Text = Second;
            box.IsSuggestionListOpen = false;
            var last = reasons.Count - 1;
            seen = $"{replaced}|{string.Join(",", chosen)}|{reasons[last - 1]}|{reasons[last]}";
        });

        await Assert.That(seen).IsEqualTo("Alpha Alpha 5 True|Alpha|SuggestionChosen Alpha|ProgrammaticChange Beta");
    }

    /// <summary>A handled selection, or a box that does not update its text, keeps the typed text.</summary>
    /// <param name="handle">Whether a handler takes the selection.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task Selecting_WithoutUpdate_KeepsTheText(bool handle)
    {
        var seen = string.Empty;
        await Run(async (box, input, list, other) =>
        {
            var chosen = 0;
            box.UpdateTextOnSelect = handle;
            box.SuggestionChosen += (_, args) =>
            {
                chosen++;
                args.Handled = handle;
            };
            box.TextChanged += static (_, args) => args.Handled = false;
            input.Text = "et";
            _ = await TestWindow.WaitUntil(() => box.IsSuggestionListOpen && list.Items.Count == 1);
            list.SelectedIndex = 0;
            _ = await TestWindow.WaitUntil(() => chosen == 1);
            list.SelectedIndex = -1;
            list.SelectedIndex = 0;
            seen = $"{box.Text} {chosen}";
        });

        await Assert.That(seen).IsEqualTo("et 1");
    }

    /// <summary>Clicking a suggestion chooses it and closes the list.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ClickingASuggestion_ChoosesItAndClosesTheList()
    {
        var seen = string.Empty;
        await Run(async (box, input, list, other) =>
        {
            input.Text = "Bet";
            _ = await TestWindow.WaitUntil(() => box.IsSuggestionListOpen && list.Items.Count == 1 && list.ContainerFromIndex(0) is not null);
            var peer = FrameworkElementAutomationPeer.CreatePeerForElement(list).GetChildren()[0];
            ((IInvokeProvider)peer.GetPattern(PatternInterface.Invoke)).Invoke();
            var closed = await TestWindow.WaitUntil(() => !box.IsSuggestionListOpen && box.Text == Second);
            seen = $"{box.Text} {closed}";
        });

        await Assert.That(seen).IsEqualTo("Beta True");
    }

    /// <summary>The list closes when the focus leaves the box, and unloading closes it too.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task LeavingTheBox_ClosesTheList()
    {
        var seen = string.Empty;
        await Run(async (box, input, list, other) =>
        {
            _ = box.Focus();
            input.Text = "a";
            _ = await TestWindow.WaitUntil(() => box.IsSuggestionListOpen);
            _ = other.Focus(FocusState.Programmatic);
            var left = await TestWindow.WaitUntil(() => !box.IsSuggestionListOpen);
            box.IsSuggestionListOpen = true;
            var parent = (Microsoft.UI.Xaml.Controls.StackPanel)box.Parent;
            _ = parent.Children.Remove(box);
            var unloaded = await TestWindow.WaitUntil(() => !box.IsSuggestionListOpen);
            parent.Children.Add(box);
            _ = await TestWindow.WaitUntil(() => box.IsLoaded);
            box.FocusCommand.Execute(null);
            seen = $"{left} {unloaded} {box.Focus()}";
        });

        await Assert.That(seen).IsEqualTo("True True True");
    }

    /// <summary>Objects are filtered and shown by the display member, or by their text.</summary>
    /// <param name="member">The display member, or empty.</param>
    /// <param name="expected">The text of the box after the selection.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("", "city Paris")]
    [Arguments(nameof(City.Name), "Paris")]
    [Arguments("Missing", "city Paris")]
    public async Task Selecting_AnObject_ShowsItsMember(string member, string expected)
    {
        var seen = string.Empty;
        await Run(async (box, input, list, other) =>
        {
            box.DisplayMemberPath = member;
            box.OriginalItemsSource = new List<City> { new("Paris") };
            input.Text = "Par";
            _ = await TestWindow.WaitUntil(() => box.IsSuggestionListOpen && list.Items.Count == 1);
            list.SelectedIndex = 0;
            _ = await TestWindow.WaitUntil(() => box.Text != "Par");
            seen = box.Text;
        });

        await Assert.That(seen).IsEqualTo(expected);
    }

    /// <summary>Escape closes the list, Enter submits the text, and Down moves to an open list with items.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task TextKeys_CloseSubmitAndMoveToTheList()
    {
        var seen = string.Empty;
        await Run(async (box, input, list, other) =>
        {
            List<string> queries = [];
            box.QuerySubmitted += (_, args) => queries.Add(args.QueryText);
            _ = box.Focus();
            var closed = AutoSuggestBox.HandleTextKey(box, VirtualKey.Down, First);
            input.Text = "a";
            _ = await TestWindow.WaitUntil(() => box.IsSuggestionListOpen && list.Items.Count == Items().Count && list.ContainerFromIndex(0) is not null);
            var other1 = AutoSuggestBox.HandleTextKey(box, VirtualKey.A, First);
            var down = AutoSuggestBox.HandleTextKey(box, VirtualKey.Down, First);
            var moved = $"{down} {list.SelectedIndex}";
            var escape = AutoSuggestBox.HandleTextKey(box, VirtualKey.Escape, First);
            var escaped = $"{escape} {box.IsSuggestionListOpen}";
            box.IsSuggestionListOpen = true;
            var enter = AutoSuggestBox.HandleTextKey(box, VirtualKey.Enter, Second);
            seen = $"{closed} {other1}|{moved}|{escaped}|{enter} {box.IsSuggestionListOpen} {string.Join(",", queries)}";
        });

        await Assert.That(seen).IsEqualTo("False False|True 0|False False|False False Beta");
    }

    /// <summary>Only Escape in the list closes it and returns to the text box.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ListKeys_OnlyEscapeLeavesTheList()
    {
        var seen = string.Empty;
        await Run(async (box, input, list, other) =>
        {
            _ = box.Focus();
            input.Text = "a";
            _ = await TestWindow.WaitUntil(() => box.IsSuggestionListOpen);
            var enter = AutoSuggestBox.HandleListKey(box, VirtualKey.Enter);
            var open = box.IsSuggestionListOpen;
            var escape = AutoSuggestBox.HandleListKey(box, VirtualKey.Escape);
            var focused = await TestWindow.WaitUntil(() => input.FocusState != FocusState.Unfocused);
            seen = $"{enter} {open} {escape} {box.IsSuggestionListOpen} {focused}";
        });

        await Assert.That(seen).IsEqualTo("False True True False True");
    }

    /// <summary>A list that is closed and opened again at once stays open when the late closed event arrives.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Reopening_SurvivesTheLateClosedEvent()
    {
        var seen = false;
        await Run(async (box, input, list, other) =>
        {
            _ = box.Focus();
            input.Text = "a";
            _ = await TestWindow.WaitUntil(() => box.IsSuggestionListOpen);
            box.IsSuggestionListOpen = false;
            box.IsSuggestionListOpen = true;

            // The witness closes after the box does, so its event shows that the box's event has arrived.
            var witness = new Microsoft.UI.Xaml.Controls.Primitives.Popup { XamlRoot = box.XamlRoot };
            var closed = false;
            witness.Closed += (_, _) => closed = true;
            witness.IsOpen = true;
            witness.IsOpen = false;
            _ = await TestWindow.WaitUntil(() => closed);
            seen = box.IsSuggestionListOpen;
        });

        await Assert.That(seen).IsTrue();
    }

    /// <summary>Leaving the window closes the list, unless the pointer is on the list.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task LeaveWindow_KeepsTheListUnderThePointer()
    {
        var seen = string.Empty;
        await Run(async (box, input, list, other) =>
        {
            _ = box.Focus();
            input.Text = "a";
            _ = await TestWindow.WaitUntil(() => box.IsSuggestionListOpen);
            AutoSuggestBox.SetPointerOverList(box, true);
            AutoSuggestBox.LeaveWindow(box);
            var kept = box.IsSuggestionListOpen;
            AutoSuggestBox.SetPointerOverList(box, false);
            AutoSuggestBox.LeaveWindow(box);
            seen = $"{kept} {box.IsSuggestionListOpen}";
        });

        await Assert.That(seen).IsEqualTo("True False");
    }

    /// <summary>A box without a template has no parts, and still reports queries and suggestions.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task WithoutATemplate_StillReports()
    {
        var box = new Probe();
        List<string> heard = [];
        box.QuerySubmitted += (_, args) => heard.Add(args.QueryText);
        box.SuggestionChosen += (_, args) => heard.Add($"{args.SelectedItem}");
        box.Submit(First);
        box.Choose(Second);
        box.Text = First;
        box.IsSuggestionListOpen = true;
        var missing = false;
        try
        {
            _ = box.Part();
        }
        catch (ArgumentNullException)
        {
            missing = true;
        }

        var seen = ($"{string.Join(",", heard)} {box.Focus()} {box.Text} {missing}");

        await Assert.That(seen).IsEqualTo("Alpha,Beta False Alpha True");
    }

    /// <summary>A second use of the window closes the first list and unloads the first box.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task OpenSuggestions_CloseWhenTheFixtureReplacesItsContent()
    {
        var sameWindow = false;
        var released = false;

        var first = new AutoSuggestBox { OriginalItemsSource = Items(), Width = BoxWidth };
        var firstWindow = 0UL;
        await TestWindow.Show(first, async () =>
        {
            firstWindow = first.XamlRoot.ContentIslandEnvironment.AppWindowId.Value;
            first.IsSuggestionListOpen = true;
            _ = await TestWindow.WaitUntil(() => Microsoft.UI.Xaml.Media.VisualTreeHelper.GetOpenPopupsForXamlRoot(first.XamlRoot).Count > 0);
        });
        var second = new AutoSuggestBox { Width = BoxWidth };
        await TestWindow.Show(second, async () =>
        {
            sameWindow = second.XamlRoot.ContentIslandEnvironment.AppWindowId.Value == firstWindow;
            released = await TestWindow.WaitUntil(() => !first.IsLoaded && !first.IsSuggestionListOpen);
        });

        await Assert.That(sameWindow).IsTrue();
        await Assert.That(released).IsTrue();
    }

    /// <summary>Gets the suggestions of the box.</summary>
    /// <returns>The suggestions.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static List<string> Items() => [First, Second];

    /// <summary>Shows a box with suggestions above another control and runs a check against its parts.</summary>
    /// <param name="check">The check.</param>
    /// <returns>The completion of the check.</returns>
    private static async Task Run(Func<AutoSuggestBox, Microsoft.UI.Xaml.Controls.TextBox, Microsoft.UI.Xaml.Controls.ListView, Microsoft.UI.Xaml.Controls.Button, Task> check)
    {
        var box = new AutoSuggestBox { OriginalItemsSource = Items(), Width = BoxWidth };
        var other = new Microsoft.UI.Xaml.Controls.Button { Content = "Other" };
        var panel = new Microsoft.UI.Xaml.Controls.StackPanel();
        panel.Children.Add(box);
        panel.Children.Add(other);
        await TestWindow.Show(panel, async () =>
        {
            var input = TestWindow.Find<Microsoft.UI.Xaml.Controls.TextBox>(box, "PART_TextBox")!;
            var popup = TestWindow.Find<Microsoft.UI.Xaml.Controls.Primitives.Popup>(box, "PART_SuggestionsPopup")!;
            var list = (Microsoft.UI.Xaml.Controls.ListView)((FrameworkElement)popup.Child).FindName("PART_SuggestionsList");
            await check(box, input, list, other);
            box.IsSuggestionListOpen = false;
            _ = await TestWindow.WaitUntil(() => !popup.IsOpen);
        });
    }

    /// <summary>Reaches the members that a derived box can use.</summary>
    private sealed class Probe : AutoSuggestBox
    {
        /// <summary>Submits a query.</summary>
        /// <param name="text">The query.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Submit(string text) => OnQuerySubmitted(text);

        /// <summary>Chooses a suggestion.</summary>
        /// <param name="item">The suggestion.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Choose(object item) => OnSuggestionChosen(item);

        /// <summary>Gets the text box part.</summary>
        /// <returns>The part.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Microsoft.UI.Xaml.Controls.TextBox Part() => GetTemplateChild<Microsoft.UI.Xaml.Controls.TextBox>("PART_TextBox", null);
    }

    /// <summary>A suggestion that is not a string.</summary>
    /// <param name="Name">The name.</param>
    private sealed record City(string Name)
    {
        /// <inheritdoc/>
        public override string ToString() => $"city {Name}";
    }
}
