// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using System.Drawing;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using CrissCross.ControlRules;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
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
///         &lt;ui:IconSourceElement&gt;
///             &lt;ui:SymbolIconSource Symbol="Search24" /&gt;
///         &lt;/ui:IconSourceElement&gt;
///     &lt;/ui:AutoSuggestBox.Icon&gt;
/// &lt;/ui:AutoSuggestBox&gt;
/// </code>
/// </example>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(AutoSuggestBox), "AutoSuggestBox.bmp")]
[TemplatePart(Name = ElementTextBox, Type = typeof(System.Windows.Controls.TextBox))]
[TemplatePart(Name = ElementSuggestionsPopup, Type = typeof(Popup))]
[TemplatePart(Name = ElementSuggestionsList, Type = typeof(System.Windows.Controls.ListView))]
[DebuggerDisplay("{ToString(),nq}")]
public partial class AutoSuggestBox : ItemsControl, IIconControl
{
    /// <summary>Property for <see cref="OriginalItemsSource"/>.</summary>
    public static readonly DependencyProperty OriginalItemsSourceProperty = DependencyProperty.Register(
        nameof(OriginalItemsSource),
        typeof(IList),
        typeof(AutoSuggestBox),
        new(Array.Empty<object>()));

    /// <summary>Property for <see cref="IsSuggestionListOpen"/>.</summary>
    public static readonly DependencyProperty IsSuggestionListOpenProperty = DependencyProperty.Register(
        nameof(IsSuggestionListOpen),
        typeof(bool),
        typeof(AutoSuggestBox),
        new(false));

    /// <summary>Property for <see cref="Text"/>.</summary>
    public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
        nameof(Text),
        typeof(string),
        typeof(AutoSuggestBox),
        new(string.Empty, TextPropertyChangedCallback));

    /// <summary>Routed event for <see cref="QuerySubmitted"/>.</summary>
    public static readonly RoutedEvent QuerySubmittedEvent = EventManager.RegisterRoutedEvent(
        nameof(QuerySubmitted),
        RoutingStrategy.Bubble,
        typeof(EventHandler<AutoSuggestBoxQuerySubmittedEventArgs>),
        typeof(AutoSuggestBox));

    /// <summary>Routed event for <see cref="SuggestionChosen"/>.</summary>
    public static readonly RoutedEvent SuggestionChosenEvent = EventManager.RegisterRoutedEvent(
        nameof(SuggestionChosen),
        RoutingStrategy.Bubble,
        typeof(EventHandler<AutoSuggestBoxSuggestionChosenEventArgs>),
        typeof(AutoSuggestBox));

    /// <summary>Routed event for <see cref="TextChanged"/>.</summary>
    public static readonly RoutedEvent TextChangedEvent = EventManager.RegisterRoutedEvent(
        nameof(TextChanged),
        RoutingStrategy.Bubble,
        typeof(EventHandler<AutoSuggestBoxTextChangedEventArgs>),
        typeof(AutoSuggestBox));

    /// <summary>Reads the property that <see cref="ItemsControl.DisplayMemberPath"/> names.</summary>
    private readonly FrameworkElement _displayMemberReader = new();

    /// <summary>Initializes a new instance of the <see cref="AutoSuggestBox"/> class.</summary>
    public AutoSuggestBox()
    {
        Loaded += static (sender, _) =>
        {
            ((AutoSuggestBox)sender).AcquireTemplateResources();
        };

        Unloaded += static (sender, _) =>
        {
            ((AutoSuggestBox)sender).ReleaseTemplateResources();
        };

        SetValue(FocusCommandProperty, ReactiveCommand.Create(Focus));
    }

    /// <summary>Occurs when the user presses Enter in the text box to submit the current query.</summary>
    public event EventHandler<AutoSuggestBoxQuerySubmittedEventArgs> QuerySubmitted
    {
        add => AddHandler(QuerySubmittedEvent, value);
        remove => RemoveHandler(QuerySubmittedEvent, value);
    }

    /// <summary>Occurs when a list action chooses a suggestion, before the control can copy it into the text box.</summary>
    public event EventHandler<AutoSuggestBoxSuggestionChosenEventArgs> SuggestionChosen
    {
        add => AddHandler(SuggestionChosenEvent, value);
        remove => RemoveHandler(SuggestionChosenEvent, value);
    }

    /// <summary>Occurs when the editable text changes. The event reports what caused the change.</summary>
    public event EventHandler<AutoSuggestBoxTextChangedEventArgs> TextChanged
    {
        add => AddHandler(TextChangedEvent, value);
        remove => RemoveHandler(TextChangedEvent, value);
    }

    /// <summary>Gets or sets the unfiltered suggestions for the built-in text search.</summary>
    /// <value>The source list. The default is an empty list.</value>
    public IList OriginalItemsSource
    {
        get => (IList)GetValue(OriginalItemsSourceProperty);
        set => SetValue(OriginalItemsSourceProperty, value);
    }

    /// <summary>Gets or sets the editable text box supplied by the template.</summary>
    private System.Windows.Controls.TextBox? TextBox
    {
        get => _state.TextBox;
        set => _state = _state with { TextBox = value };
    }

    /// <summary>Gets or sets the list view supplied by the template.</summary>
    private System.Windows.Controls.ListView? SuggestionsList
    {
        get => _state.SuggestionsList;
        set => _state = _state with { SuggestionsList = value };
    }

    /// <summary>Finds the required template parts and attaches their input handlers.</summary>
    /// <remarks>The template must supply a text box, a popup and a list view under their required part names.</remarks>
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        // The parts of an earlier template must stop reporting to this box.
        ReleaseTemplateResources();

        // A template may leave out a part; the box then does without what that part offers.
        TextBox = GetTemplateChild(ElementTextBox) as System.Windows.Controls.TextBox;
        SuggestionsList = GetTemplateChild(ElementSuggestionsList) as System.Windows.Controls.ListView;
        _state = _state with { IsHwndHookSubscribed = false };

        AcquireTemplateResources();
    }

    /// <summary>Sets focus to the editable text box inside the control.</summary>
    /// <returns><c>true</c> when focus is applied to the inner text box; otherwise, <c>false</c>.</returns>
    public new bool Focus() => TextBox?.Focus() == true;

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
        if (GetTemplateChild(name) is not T dependencyObject)
        {
            throw new ArgumentNullException(name);
        }

        return dependencyObject;
    }

    /// <summary>Attaches handlers to the loaded template parts and listens for native window changes.</summary>
    protected virtual void AcquireTemplateResources()
    {
        // Unsubscribe each handler before subscription, to prevent memory leak from double subscriptions.
        // Unsubscription is safe, even if event has never been subscribed to.
        if (TextBox is not null)
        {
            TextBox.PreviewKeyDown -= TextBoxOnPreviewKeyDown;
            TextBox.PreviewKeyDown += TextBoxOnPreviewKeyDown;
            TextBox.TextChanged -= TextBoxOnTextChanged;
            TextBox.TextChanged += TextBoxOnTextChanged;
            TextBox.LostKeyboardFocus -= TextBoxOnLostKeyboardFocus;
            TextBox.LostKeyboardFocus += TextBoxOnLostKeyboardFocus;
        }

        if (SuggestionsList is not null)
        {
            SuggestionsList.SelectionChanged -= SuggestionsListOnSelectionChanged;
            SuggestionsList.SelectionChanged += SuggestionsListOnSelectionChanged;
            SuggestionsList.PreviewKeyDown -= SuggestionsListOnPreviewKeyDown;
            SuggestionsList.PreviewKeyDown += SuggestionsListOnPreviewKeyDown;
            SuggestionsList.LostKeyboardFocus -= SuggestionsListOnLostKeyboardFocus;
            SuggestionsList.LostKeyboardFocus += SuggestionsListOnLostKeyboardFocus;
            SuggestionsList.PreviewMouseLeftButtonUp -= SuggestionsListOnPreviewMouseLeftButtonUp;
            SuggestionsList.PreviewMouseLeftButtonUp += SuggestionsListOnPreviewMouseLeftButtonUp;
        }

        if (_state.IsHwndHookSubscribed != false)
        {
            return;
        }

        // A template can be applied before the control is in a window. Loading tries again.
        if (PresentationSource.FromVisual(this) is not HwndSource hwnd)
        {
            return;
        }

        hwnd.AddHook(Hook);
        _state = _state with { IsHwndHookSubscribed = true };
    }

    /// <summary>Detaches the input handlers and releases the native window listener.</summary>
    protected virtual void ReleaseTemplateResources()
    {
        if (TextBox is not null)
        {
            TextBox.PreviewKeyDown -= TextBoxOnPreviewKeyDown;
            TextBox.TextChanged -= TextBoxOnTextChanged;
            TextBox.LostKeyboardFocus -= TextBoxOnLostKeyboardFocus;
        }

        if (SuggestionsList is not null)
        {
            SuggestionsList.SelectionChanged -= SuggestionsListOnSelectionChanged;
            SuggestionsList.PreviewKeyDown -= SuggestionsListOnPreviewKeyDown;
            SuggestionsList.LostKeyboardFocus -= SuggestionsListOnLostKeyboardFocus;
            SuggestionsList.PreviewMouseLeftButtonUp -= SuggestionsListOnPreviewMouseLeftButtonUp;
        }

        if (_state.IsHwndHookSubscribed != true || PresentationSource.FromVisual(this) is not HwndSource source)
        {
            return;
        }

        source.RemoveHook(Hook);
        _state = _state with { IsHwndHookSubscribed = false };
    }

    /// <summary>Raises <see cref="QuerySubmitted"/> with the text to search for.</summary>
    /// <param name="queryText">The text the user submitted.</param>
    protected virtual void OnQuerySubmitted(string queryText)
    {
        var args = new AutoSuggestBoxQuerySubmittedEventArgs(QuerySubmittedEvent, this) { QueryText = queryText };

        RaiseEvent(args);
    }

    /// <summary>Raises <see cref="SuggestionChosen"/> and can copy the suggestion's display text into the text box.</summary>
    /// <param name="selectedItem">The suggestion the user chose.</param>
    /// <remarks>To keep the current text, handle the event or disable <see cref="UpdateTextOnSelect"/>.</remarks>
    protected virtual void OnSuggestionChosen(object selectedItem)
    {
        var args = new AutoSuggestBoxSuggestionChosenEventArgs(SuggestionChosenEvent, this) { SelectedItem = selectedItem, };

        RaiseEvent(args);

        if (!UpdateTextOnSelect || args.Handled)
        {
            return;
        }

        UpdateTexBoxTextAfterSelection(selectedItem);
    }

    /// <summary>Raises <see cref="TextChanged"/> and filters suggestions for unhandled changes from user input.</summary>
    /// <param name="reason">What caused the text to change.</param>
    /// <param name="text">The text after the change.</param>
    protected virtual void OnTextChanged(AutoSuggestionBoxTextChangeReason reason, string text)
    {
        var args = new AutoSuggestBoxTextChangedEventArgs(TextChangedEvent, this) { Reason = reason, Text = text };

        RaiseEvent(args);

        if (args.Handled || args.Reason != AutoSuggestionBoxTextChangeReason.UserInput)
        {
            return;
        }

        DefaultFiltering(text);
    }

    /// <summary>Copies a changed dependency property value into the template text box.</summary>
    /// <param name="d">The suggestion box whose text property changed.</param>
    /// <param name="e">The change data, including the new text.</param>
    private static void TextPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var self = (AutoSuggestBox)d;
        var newText = (string)e.NewValue;

        if (self.TextBox is null)
        {
            return;
        }

        if (self.TextBox.Text == newText)
        {
            return;
        }

        self._state = self._state with { IsChangedTextOutSideOfTextBox = true };

        self.TextBox.SetCurrentValue(System.Windows.Controls.TextBox.TextProperty, newText);

        self._state = self._state with { IsChangedTextOutSideOfTextBox = false };
    }

    /// <summary>Closes suggestions on Escape, submits on Enter, or focuses the open list on Down Arrow.</summary>
    /// <param name="sender">The editable text box that received the keystroke.</param>
    /// <param name="e">The key event data.</param>
    private void TextBoxOnPreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key is Key.Escape)
        {
            SetCurrentValue(IsSuggestionListOpenProperty, BooleanBoxes.Of(false));

            return;
        }

        if (e.Key is Key.Enter)
        {
            SetCurrentValue(IsSuggestionListOpenProperty, BooleanBoxes.Of(false));

            OnQuerySubmitted(((System.Windows.Controls.TextBox)sender).Text);

            return;
        }

        if (e.Key is not Key.Down || !IsSuggestionListOpen)
        {
            return;
        }

        _ = SuggestionsList?.Focus();
    }

    /// <summary>Closes suggestions unless keyboard focus moves from the text box to a list view.</summary>
    /// <param name="sender">The editable text box that lost focus.</param>
    /// <param name="e">The focus change data, including the new target.</param>
    private void TextBoxOnLostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        if (e.NewFocus is ListView)
        {
            return;
        }

        SetCurrentValue(IsSuggestionListOpenProperty, BooleanBoxes.Of(false));
    }

    /// <summary>Reports the change, clears the selected suggestion and opens the list for user input.</summary>
    /// <param name="sender">The editable text box whose content changed.</param>
    /// <param name="e">The text change event data.</param>
    private void TextBoxOnTextChanged(object sender, TextChangedEventArgs e)
    {
        var changeReason = AutoSuggestionBoxTextChangeReason.UserInput;

        if (_state.ChangingTextAfterSuggestionChosen)
        {
            changeReason = AutoSuggestionBoxTextChangeReason.SuggestionChosen;
        }

        if (_state.IsChangedTextOutSideOfTextBox)
        {
            changeReason = AutoSuggestionBoxTextChangeReason.ProgrammaticChange;
        }

        OnTextChanged(changeReason, ((System.Windows.Controls.TextBox)sender).Text);

        SuggestionsList?.SetCurrentValue(Selector.SelectedItemProperty, null);

        if (changeReason is not AutoSuggestionBoxTextChangeReason.UserInput)
        {
            return;
        }

        SetCurrentValue(IsSuggestionListOpenProperty, BooleanBoxes.Of(true));
    }

    /// <summary>Closes the suggestions popup unless keyboard focus moves to a list item.</summary>
    /// <param name="sender">The suggestions list that lost focus.</param>
    /// <param name="e">The focus change data, including the new target.</param>
    private void SuggestionsListOnLostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        // The list makes standard items, so the library's own item type is too narrow a test.
        if (e.NewFocus is System.Windows.Controls.ListViewItem)
        {
            return;
        }

        SetCurrentValue(IsSuggestionListOpenProperty, BooleanBoxes.Of(false));
    }

    /// <summary>Closes the popup and chooses the selected or last chosen suggestion when the user presses Enter.</summary>
    /// <param name="sender">The suggestions list that received the keystroke.</param>
    /// <param name="e">The key event data.</param>
    private void SuggestionsListOnPreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key is not Key.Enter)
        {
            return;
        }

        SetCurrentValue(IsSuggestionListOpenProperty, BooleanBoxes.Of(false));

        // Writing a choice into the text box clears the list selection, so the last choice stands in for it.
        if ((SuggestionsList!.SelectedItem ?? GetStandingChoice()) is not { } selected)
        {
            return;
        }

        OnSelectedChanged(selected);
    }

    /// <summary>Closes the popup on mouse release if the list has cleared its selection, then uses the last selected item if present.</summary>
    /// <param name="sender">The suggestions list that received the mouse event.</param>
    /// <param name="e">The mouse button release event data.</param>
    private void SuggestionsListOnPreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (SuggestionsList!.SelectedItem is not null)
        {
            return;
        }

        SetCurrentValue(IsSuggestionListOpenProperty, BooleanBoxes.Of(false));

        if (GetStandingChoice() is not { } chosen)
        {
            return;
        }

        OnSuggestionChosen(chosen);
    }

    /// <summary>Processes a new suggestion selection. Clearing the selection has no effect.</summary>
    /// <param name="sender">The suggestions list whose selection changed.</param>
    /// <param name="e">The selection change event data.</param>
    private void SuggestionsListOnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (SuggestionsList!.SelectedItem is null)
        {
            return;
        }

        OnSelectedChanged(SuggestionsList.SelectedItem);
    }

    /// <summary>Closes the suggestions popup when the native window changes position or activation state.</summary>
    /// <param name="hwnd">The native window handle. The callback ignores it.</param>
    /// <param name="msg">The Windows message identifier.</param>
    /// <param name="wparam">The first native message argument. The callback ignores it.</param>
    /// <param name="lparam">The second native message argument. The callback ignores it.</param>
    /// <param name="handled">The message's handled flag. The callback leaves it unchanged.</param>
    /// <returns>A zero native result.</returns>
    private IntPtr Hook(IntPtr hwnd, int msg, IntPtr wparam, IntPtr lparam, ref bool handled)
    {
        _ = hwnd;
        _ = wparam;
        _ = lparam;
        if (!IsSuggestionListOpen)
        {
            return IntPtr.Zero;
        }

        if (((User32.WindowMessage)msg) is User32.WindowMessage.NCACTIVATE or User32.WindowMessage.WINDOWPOSCHANGED)
        {
            SetCurrentValue(IsSuggestionListOpenProperty, BooleanBoxes.Of(false));
        }

        return IntPtr.Zero;
    }

    /// <summary>Raises the chosen event and remembers the item after the list clears its selection.</summary>
    /// <param name="selectedObj">The item selected in the suggestions list.</param>
    private void OnSelectedChanged(object selectedObj)
    {
        OnSuggestionChosen(selectedObj);

        _state = _state with { SelectedItem = selectedObj, ChosenText = TextBox?.Text };
    }

    /// <summary>Gets the last choice, unless the user has since changed the text or the list no longer has it.</summary>
    /// <returns>The choice, or <see langword="null"/>.</returns>
    private object? GetStandingChoice() =>
        _state.SelectedItem is { } chosen
        && string.Equals(TextBox?.Text, _state.ChosenText, StringComparison.Ordinal)
        && SuggestionsList!.Items.Contains(chosen)
            ? chosen
            : null;

    /// <summary>Copies the suggestion's display text into the text box as a selection change.</summary>
    /// <param name="selectedObj">The suggestion whose text replaces the editable text.</param>
    private void UpdateTexBoxTextAfterSelection(object selectedObj)
    {
        _state = _state with { ChangingTextAfterSuggestionChosen = true };

        TextBox?.SetCurrentValue(System.Windows.Controls.TextBox.TextProperty, GetStringFromObj(selectedObj));

        _state = _state with { ChangingTextAfterSuggestionChosen = false };
    }

    /// <summary>Shows items whose display text contains every space-separated search term, ignoring case.</summary>
    /// <param name="text">The search text. Empty text restores the full source list.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void DefaultFiltering(string text) =>
        SetCurrentValue(
            ItemsSourceProperty,
            string.IsNullOrEmpty(text) ? OriginalItemsSource : SuggestionFilter.Filter(OriginalItemsSource, text, GetStringFromObj));

    /// <summary>Finds display text from the named display property or the item's string representation.</summary>
    /// <param name="obj">The suggestion to display or compare during filtering.</param>
    /// <returns>The display text, or <see langword="null"/> if the item provides no string representation.</returns>
    private string GetStringFromObj(object? obj)
    {
        if (obj is null)
        {
            return string.Empty;
        }

        var text = string.Empty;

        if (!string.IsNullOrEmpty(DisplayMemberPath))
        {
            // A one-time binding reads the path the way the list itself does, and holds nothing on the item.
            _ = BindingOperations.SetBinding(
                _displayMemberReader,
                TagProperty,
                new Binding(DisplayMemberPath) { Source = obj, Mode = BindingMode.OneTime });
            text = _displayMemberReader.Tag as string ?? string.Empty;
            BindingOperations.ClearBinding(_displayMemberReader, TagProperty);
        }

        if (string.IsNullOrEmpty(text))
        {
            text = (obj as string) ?? obj.ToString() ?? string.Empty;
        }

        return text;
    }
}
