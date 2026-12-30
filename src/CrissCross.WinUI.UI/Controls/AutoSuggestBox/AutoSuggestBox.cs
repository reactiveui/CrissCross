// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using CrissCross.ControlRules;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using ReactiveUI;
using Windows.System;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows search suggestions as the user types into a text box.</summary>
/// <remarks>
/// Supply <see cref="OriginalItemsSource"/> to use the built-in filter.
/// Handle <see cref="TextChanged"/> to supply suggestions yourself.
/// </remarks>
/// <example>
/// <code lang="xml">
/// &lt;ui:AutoSuggestBox x:Name="AutoSuggestBox" PlaceholderText="Search"&gt;
///     &lt;ui:AutoSuggestBox.Icon&gt;
///         &lt;ui:SymbolIcon Symbol="Search24" /&gt;
///     &lt;/ui:AutoSuggestBox.Icon&gt;
/// &lt;/ui:AutoSuggestBox&gt;
/// </code>
/// </example>
[TemplatePart(Name = ElementTextBox, Type = typeof(TextBox))]
[TemplatePart(Name = ElementSuggestionsPopup, Type = typeof(Popup))]
[TemplatePart(Name = ElementSuggestionsList, Type = typeof(Microsoft.UI.Xaml.Controls.ListView))]
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
public partial class AutoSuggestBox : ItemsControl, IIconControl
{
    /// <summary>Identifies the <see cref="OriginalItemsSource"/> dependency property.</summary>
    public static readonly DependencyProperty OriginalItemsSourceProperty = DependencyProperty.Register(
        nameof(OriginalItemsSource),
        typeof(IList),
        typeof(AutoSuggestBox),
        new(null));

    /// <summary>Identifies the <see cref="IsSuggestionListOpen"/> dependency property.</summary>
    public static readonly DependencyProperty IsSuggestionListOpenProperty = DependencyProperty.Register(
        nameof(IsSuggestionListOpen),
        typeof(bool),
        typeof(AutoSuggestBox),
        new(false, static (d, e) => ((AutoSuggestBox)d).OnIsSuggestionListOpenChanged((bool)e.NewValue)));

    /// <summary>Identifies the <see cref="Text"/> dependency property.</summary>
    public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
        nameof(Text),
        typeof(string),
        typeof(AutoSuggestBox),
        new(string.Empty, static (d, e) => ((AutoSuggestBox)d).OnTextPropertyChanged((string?)e.NewValue ?? string.Empty)));

    /// <summary>The default font size of the icon.</summary>
    private const double IconFontSize = 14D;

    /// <summary>Reads the property that <see cref="ItemsControl.DisplayMemberPath"/> names.</summary>
    private readonly Microsoft.UI.Xaml.Controls.TextBlock _displayMemberReader = new();

    /// <summary>Initializes a new instance of the <see cref="AutoSuggestBox"/> class.</summary>
    public AutoSuggestBox()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(AutoSuggestBox));
        OriginalItemsSource = Array.Empty<object>();
        Loaded += static (sender, _) => ((AutoSuggestBox)sender).AcquireTemplateResources();
        Unloaded += UnloadedEvents.Create<AutoSuggestBox>(static element => element.ReleaseTemplateResources());
        SetValue(FocusCommandProperty, ReactiveCommand.Create(Focus));
        _ = RegisterPropertyChangedCallback(DisplayMemberPathProperty, static (sender, _) => ((AutoSuggestBox)sender).ForwardDisplayMemberPath());
    }

    /// <summary>Occurs when the user presses Enter in the text box to submit the current query.</summary>
    public event EventHandler<AutoSuggestBoxQuerySubmittedEventArgs>? QuerySubmitted;

    /// <summary>Occurs when a list action chooses a suggestion, before the control can copy it into the text box.</summary>
    public event EventHandler<AutoSuggestBoxSuggestionChosenEventArgs>? SuggestionChosen;

    /// <summary>Occurs when the editable text changes. The event reports what caused the change.</summary>
    public event EventHandler<AutoSuggestBoxTextChangedEventArgs>? TextChanged;

    /// <summary>Gets or sets the unfiltered suggestions for the built-in text search. The default is an empty list.</summary>
    public IList OriginalItemsSource
    {
        get => (IList)GetValue(OriginalItemsSourceProperty);
        set => SetValue(OriginalItemsSourceProperty, value);
    }

    /// <summary>Gets or sets the editable text box supplied by the template.</summary>
    private TextBox? TextBox
    {
        get => _state.TextBox;
        set => _state = _state with { TextBox = value };
    }

    /// <summary>Gets or sets the popup supplied by the template.</summary>
    private Popup? SuggestionsPopup
    {
        get => _state.SuggestionsPopup;
        set => _state = _state with { SuggestionsPopup = value };
    }

    /// <summary>Gets or sets the list view supplied by the template.</summary>
    private Microsoft.UI.Xaml.Controls.ListView? SuggestionsList
    {
        get => _state.SuggestionsList;
        set => _state = _state with { SuggestionsList = value };
    }

    /// <summary>Sets focus to the editable text box inside the control.</summary>
    /// <returns><c>true</c> when focus is applied to the inner text box; otherwise, <c>false</c>.</returns>
    public bool Focus() => TextBox?.Focus(FocusState.Programmatic) == true;

    /// <summary>Finds what caused a change of the text.</summary>
    /// <param name="text">The new text.</param>
    /// <param name="expectedText">The text that code last set, or null if no such change is pending.</param>
    /// <param name="expectedReason">The reason for that change.</param>
    /// <returns>The expected reason if the text is the expected text; otherwise, user input.</returns>
    internal static AutoSuggestionBoxTextChangeReason GetReason(
        string text,
        string? expectedText,
        AutoSuggestionBoxTextChangeReason expectedReason) =>
        string.Equals(text, expectedText, StringComparison.Ordinal) ? expectedReason : AutoSuggestionBoxTextChangeReason.UserInput;

    /// <summary>Closes the list on Escape, submits on Enter, or moves to the open list on Down.</summary>
    /// <param name="box">The box.</param>
    /// <param name="key">The key pressed in the text box.</param>
    /// <param name="text">The text in the text box.</param>
    /// <returns>Whether the key must go no further.</returns>
    internal static bool HandleTextKey(AutoSuggestBox box, VirtualKey key, string text)
    {
        switch (key)
        {
            case VirtualKey.Escape:
            {
                box.CloseSuggestions();
                return false;
            }

            case VirtualKey.Enter:
            {
                box.CloseSuggestions();
                box.OnQuerySubmitted(text);
                return false;
            }

            case VirtualKey.Down when box.IsSuggestionListOpen && box.SuggestionsList is { Items.Count: > 0 } list:
            {
                list.SelectedIndex = Math.Max(0, list.SelectedIndex);
                _ = list.Focus(FocusState.Keyboard);
                return true;
            }

            default:
            {
                return false;
            }
        }
    }

    /// <summary>Notes whether the pointer is over the list.</summary>
    /// <param name="box">The box.</param>
    /// <param name="isOver">Whether the pointer is over the list.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void SetPointerOverList(AutoSuggestBox box, bool isOver) => box._state = box._state with { IsPointerOverList = isOver };

    /// <summary>Closes the list after the input focus left the window content, unless the user is in the list.</summary>
    /// <param name="box">The box.</param>
    /// <remarks>The list is in a window of its own, so a click in it takes the input focus from the content.</remarks>
    internal static void LeaveWindow(AutoSuggestBox box)
    {
        if (box._state.IsPointerOverList)
        {
            return;
        }

        box.CloseSuggestions();
    }

    /// <summary>Returns to the text box and closes the list on Escape.</summary>
    /// <param name="box">The box.</param>
    /// <param name="key">The key pressed in the list.</param>
    /// <returns>Whether the key must go no further.</returns>
    internal static bool HandleListKey(AutoSuggestBox box, VirtualKey key)
    {
        if (key != VirtualKey.Escape)
        {
            return false;
        }

        _ = box.Focus();
        box.CloseSuggestions();
        return true;
    }

    /// <summary>Finds the required template parts and attaches their input handlers.</summary>
    /// <remarks>The template must supply a text box, a popup and a list view under their required part names.</remarks>
    protected override void OnApplyTemplate()
    {
        ReleaseTemplateResources();
        base.OnApplyTemplate();

        // A control outside a window has no parts yet, and a template of the app may leave some out. An exception
        // thrown from here ends the process when the framework applies the template itself.
        TextBox = GetTemplateChild(ElementTextBox) as TextBox;
        SuggestionsPopup = GetTemplateChild(ElementSuggestionsPopup) as Popup;
        SuggestionsList = GetTemplateChild(ElementSuggestionsList) as Microsoft.UI.Xaml.Controls.ListView;
        if (SuggestionsPopup is not null)
        {
            SuggestionsPopup.PlacementTarget = TextBox;
        }

        ForwardDisplayMemberPath();

        // An element can have only one parent, so each control needs an icon of its own.
        if (Icon is null && ReadLocalValue(IconProperty) == DependencyProperty.UnsetValue)
        {
            Icon = new SymbolIcon(SymbolRegular.Search24, IconFontSize);
        }

        SetText(Text ?? string.Empty, AutoSuggestionBoxTextChangeReason.ProgrammaticChange);
        AcquireTemplateResources();
    }

    /// <summary>Finds a named template part and verifies its type.</summary>
    /// <typeparam name="T">The expected type of the template part.</typeparam>
    /// <param name="name">The template part name to look up.</param>
    /// <param name="typeHint">A hint for inferring the type. The lookup does not read the value.</param>
    /// <returns>The matching template part.</returns>
    /// <exception cref="ArgumentNullException">The named part is missing or is not of type <typeparamref name="T"/>.</exception>
    protected T GetTemplateChild<T>(string name, T? typeHint)
        where T : DependencyObject
    {
        _ = typeHint;
        return GetTemplateChild(name) as T ?? throw new ArgumentNullException(name);
    }

    /// <summary>Attaches handlers to the loaded template parts.</summary>
    protected virtual void AcquireTemplateResources()
    {
        // The template can load more than once. Each handler must be attached only once.
        ReleaseTemplateResources();
        if (TextBox is not null)
        {
            TextBox.PreviewKeyDown += TextBoxOnPreviewKeyDown;
            TextBox.TextChanged += TextBoxOnTextChanged;
            TextBox.LostFocus += OnPartLostFocus;
        }

        if (SuggestionsPopup is not null)
        {
            SuggestionsPopup.Closed += OnSuggestionsPopupClosed;
        }

        if (SuggestionsList is null)
        {
            return;
        }

        SuggestionsList.SelectionChanged += SuggestionsListOnSelectionChanged;
        SuggestionsList.ItemClick += SuggestionsListOnItemClick;
        SuggestionsList.PreviewKeyDown += SuggestionsListOnPreviewKeyDown;
        SuggestionsList.LostFocus += OnPartLostFocus;
        SuggestionsList.PointerEntered += SuggestionsListOnPointerEntered;
        SuggestionsList.PointerExited += SuggestionsListOnPointerExited;
    }

    /// <summary>Detaches the input handlers and stops watching the window.</summary>
    protected virtual void ReleaseTemplateResources()
    {
        if (TextBox is not null)
        {
            TextBox.PreviewKeyDown -= TextBoxOnPreviewKeyDown;
            TextBox.TextChanged -= TextBoxOnTextChanged;
            TextBox.LostFocus -= OnPartLostFocus;
        }

        if (SuggestionsPopup is not null)
        {
            SuggestionsPopup.Closed -= OnSuggestionsPopupClosed;
        }

        if (SuggestionsList is not null)
        {
            SuggestionsList.SelectionChanged -= SuggestionsListOnSelectionChanged;
            SuggestionsList.ItemClick -= SuggestionsListOnItemClick;
            SuggestionsList.PreviewKeyDown -= SuggestionsListOnPreviewKeyDown;
            SuggestionsList.LostFocus -= OnPartLostFocus;
            SuggestionsList.PointerEntered -= SuggestionsListOnPointerEntered;
            SuggestionsList.PointerExited -= SuggestionsListOnPointerExited;
        }

        IsSuggestionListOpen = false;
    }

    /// <summary>Raises <see cref="QuerySubmitted"/> with the text to search for.</summary>
    /// <param name="queryText">The text the user submitted.</param>
    protected virtual void OnQuerySubmitted(string queryText) => QuerySubmitted?.Invoke(this, new() { QueryText = queryText });

    /// <summary>Raises <see cref="SuggestionChosen"/> and can copy the suggestion's display text into the text box.</summary>
    /// <param name="selectedItem">The suggestion the user chose.</param>
    /// <remarks>To keep the current text, handle the event or disable <see cref="UpdateTextOnSelect"/>.</remarks>
    protected virtual void OnSuggestionChosen(object selectedItem)
    {
        var args = new AutoSuggestBoxSuggestionChosenEventArgs { SelectedItem = selectedItem };
        SuggestionChosen?.Invoke(this, args);
        if (!UpdateTextOnSelect || args.Handled)
        {
            return;
        }

        SetText(GetDisplayText(selectedItem), AutoSuggestionBoxTextChangeReason.SuggestionChosen);
        if (TextBox is null)
        {
            return;
        }

        TextBox.SelectionStart = TextBox.Text.Length;
    }

    /// <summary>Raises <see cref="TextChanged"/> and filters suggestions for unhandled changes from user input.</summary>
    /// <param name="reason">What caused the text to change.</param>
    /// <param name="text">The text after the change.</param>
    protected virtual void OnTextChanged(AutoSuggestionBoxTextChangeReason reason, string text)
    {
        var args = new AutoSuggestBoxTextChangedEventArgs { Reason = reason, Text = text };
        TextChanged?.Invoke(this, args);
        if (args.Handled || reason != AutoSuggestionBoxTextChangeReason.UserInput || OriginalItemsSource is not { } items)
        {
            return;
        }

        ItemsSource = SuggestionFilter.Filter(items, text, GetDisplayText);
    }

    /// <summary>Copies a text that code set into the text box.</summary>
    /// <param name="text">The new text.</param>
    private void OnTextPropertyChanged(string text)
    {
        if (TextBox is null || string.Equals(TextBox.Text, text, StringComparison.Ordinal))
        {
            return;
        }

        SetText(text, AutoSuggestionBoxTextChangeReason.ProgrammaticChange);
    }

    /// <summary>Puts a text in the text box and remembers the reason, because the text box reports the change later.</summary>
    /// <param name="text">The text.</param>
    /// <param name="reason">The reason for the change.</param>
    private void SetText(string text, AutoSuggestionBoxTextChangeReason reason)
    {
        if (TextBox is null || string.Equals(TextBox.Text, text, StringComparison.Ordinal))
        {
            return;
        }

        _state = _state with { ExpectedText = text, ExpectedReason = reason };
        TextBox.Text = text;
    }

    /// <summary>Opens or closes the popup.</summary>
    /// <param name="isOpen">True to open the popup.</param>
    private void OnIsSuggestionListOpenChanged(bool isOpen)
    {
        _state.Dismissal?.Stop();
        _state = _state with { Dismissal = null };
        if (SuggestionsPopup is null)
        {
            return;
        }

        if (isOpen && XamlRoot is { } root)
        {
            _state = _state with { ChosenItem = null, IsPointerOverList = false };
            if (SuggestionsPopup.Child is FrameworkElement content)
            {
                content.MinWidth = ActualWidth;
            }

            WindowDismissal? dismissal = new(root, CloseSuggestions, () => LeaveWindow(this));
            _state = _state with { Dismissal = dismissal };
        }

        SuggestionsPopup.IsOpen = isOpen;
    }

    /// <summary>Closes the list.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void CloseSuggestions() => IsSuggestionListOpen = false;

    /// <summary>Follows the popup when the system closes it.</summary>
    /// <param name="sender">The popup.</param>
    /// <param name="e">The event data.</param>
    private void OnSuggestionsPopupClosed(object? sender, object e)
    {
        // The event arrives later, and by then the list may be open again.
        if (sender is Popup { IsOpen: true })
        {
            return;
        }

        CloseSuggestions();
    }

    /// <summary>Closes suggestions on Escape, submits on Enter, or focuses the open list on Down Arrow.</summary>
    /// <param name="sender">The editable text box that received the keystroke.</param>
    /// <param name="e">The key event data.</param>
    [ExcludeFromCodeCoverage]
    private void TextBoxOnPreviewKeyDown(object sender, KeyRoutedEventArgs e) =>
        e.Handled |= HandleTextKey(this, e.Key, ((TextBox)sender).Text);

    /// <summary>Notes that the pointer is over the list.</summary>
    /// <param name="sender">The list.</param>
    /// <param name="e">The event data.</param>
    [ExcludeFromCodeCoverage]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void SuggestionsListOnPointerEntered(object sender, PointerRoutedEventArgs e) => SetPointerOverList(this, true);

    /// <summary>Notes that the pointer has left the list.</summary>
    /// <param name="sender">The list.</param>
    /// <param name="e">The event data.</param>
    [ExcludeFromCodeCoverage]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void SuggestionsListOnPointerExited(object sender, PointerRoutedEventArgs e) => SetPointerOverList(this, false);

    /// <summary>Closes the suggestions when the focus leaves both the text box and the list.</summary>
    /// <param name="sender">The part that lost focus.</param>
    /// <param name="e">The event data.</param>
    private void OnPartLostFocus(object sender, RoutedEventArgs e)
    {
        if (XamlRoot is { } root && IsInsidePart(FocusManager.GetFocusedElement(root) as DependencyObject))
        {
            return;
        }

        CloseSuggestions();
    }

    /// <summary>Checks whether an element is in the text box or in the list.</summary>
    /// <param name="element">The element.</param>
    /// <returns>True if the element is one of the parts or is inside one; otherwise, false.</returns>
    private bool IsInsidePart(DependencyObject? element)
    {
        while (element is not null)
        {
            if (ReferenceEquals(element, TextBox) || ReferenceEquals(element, SuggestionsList))
            {
                return true;
            }

            element = VisualTreeHelper.GetParent(element);
        }

        return false;
    }

    /// <summary>Reports the change, clears the selected suggestion and opens the list for user input.</summary>
    /// <param name="sender">The editable text box whose content changed.</param>
    /// <param name="e">The text change event data.</param>
    private void TextBoxOnTextChanged(object sender, TextChangedEventArgs e)
    {
        var text = ((TextBox)sender).Text;
        var reason = GetReason(text, _state.ExpectedText, _state.ExpectedReason);
        _state = _state with { ExpectedText = null };
        Text = text;
        OnTextChanged(reason, text);

        // The arrow keys continue from the chosen suggestion, so it stays selected.
        if (reason == AutoSuggestionBoxTextChangeReason.SuggestionChosen)
        {
            return;
        }

        _state = _state with { ChosenItem = null };
        if (SuggestionsList is not null)
        {
            SuggestionsList.SelectedItem = null;
        }

        if (reason != AutoSuggestionBoxTextChangeReason.UserInput)
        {
            return;
        }

        IsSuggestionListOpen = true;
    }

    /// <summary>Closes the list on Escape and puts the focus back in the text box.</summary>
    /// <param name="sender">The suggestions list that received the keystroke.</param>
    /// <param name="e">The key event data.</param>
    [ExcludeFromCodeCoverage]
    private void SuggestionsListOnPreviewKeyDown(object sender, KeyRoutedEventArgs e) => e.Handled |= HandleListKey(this, e.Key);

    /// <summary>Chooses the suggestion that the user clicked or accepted with Enter, and closes the list.</summary>
    /// <param name="sender">The suggestions list.</param>
    /// <param name="e">The event data.</param>
    private void SuggestionsListOnItemClick(object sender, ItemClickEventArgs e)
    {
        Choose(e.ClickedItem);
        _ = Focus();
        CloseSuggestions();
    }

    /// <summary>Chooses a new selection. Clearing the selection has no effect.</summary>
    /// <param name="sender">The suggestions list whose selection changed.</param>
    /// <param name="e">The selection change event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void SuggestionsListOnSelectionChanged(object sender, SelectionChangedEventArgs e) => Choose(((Microsoft.UI.Xaml.Controls.ListView)sender).SelectedItem);

    /// <summary>Chooses a suggestion, once for each time that the user moves to it.</summary>
    /// <param name="item">The suggestion.</param>
    private void Choose(object? item)
    {
        if (item is null || Equals(item, _state.ChosenItem))
        {
            return;
        }

        _state = _state with { ChosenItem = item };
        OnSuggestionChosen(item);
    }

    /// <summary>Gives the list the member that names a suggestion.</summary>
    /// <remarks>A template binding of a member path is reported as unsafe for trimming, so the value is copied here.</remarks>
    private void ForwardDisplayMemberPath()
    {
        if (SuggestionsList is null)
        {
            return;
        }

        SuggestionsList.DisplayMemberPath = DisplayMemberPath;
    }

    /// <summary>Gets the text of a suggestion from the property that <see cref="ItemsControl.DisplayMemberPath"/> names, or from the item itself.</summary>
    /// <param name="item">The suggestion.</param>
    /// <returns>The text.</returns>
    private string GetDisplayText(object item)
    {
        if (item is string text)
        {
            return text;
        }

        if (!string.IsNullOrEmpty(DisplayMemberPath))
        {
            _displayMemberReader.SetBinding(TagProperty, new Binding { Source = item, Path = new(DisplayMemberPath) });
            var member = _displayMemberReader.Tag as string;
            _displayMemberReader.ClearValue(TagProperty);
            if (!string.IsNullOrEmpty(member))
            {
                return member;
            }
        }

        return item.ToString() ?? string.Empty;
    }
}
