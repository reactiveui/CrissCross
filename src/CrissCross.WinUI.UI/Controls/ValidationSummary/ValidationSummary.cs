// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Lists validation messages and can send the selected message to a field navigation command.</summary>
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
[Microsoft.UI.Xaml.Data.Bindable]
public partial class ValidationSummary : ItemsControl, IItemCommandSource
{
    /// <summary>Property for <see cref="SummaryState"/>.</summary>
    public static readonly DependencyProperty SummaryStateProperty = DependencyProperty.Register(
        nameof(SummaryState),
        typeof(ValidationSummaryState),
        typeof(ValidationSummary),
        new(null, OnSummaryStateChanged));

    /// <summary>Property for <see cref="NavigateToFieldCommand"/>.</summary>
    public static readonly DependencyProperty NavigateToFieldCommandProperty = DependencyProperty.Register(
        nameof(NavigateToFieldCommand),
        typeof(ICommand),
        typeof(ValidationSummary),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="ValidationSummary"/> class.</summary>
    public ValidationSummary() => DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(ValidationSummary));

    /// <summary>Gets or sets the state that supplies the displayed messages. Null clears the list.</summary>
    public ValidationSummaryState? SummaryState
    {
        get => (ValidationSummaryState?)GetValue(SummaryStateProperty);
        set => SetValue(SummaryStateProperty, value);
    }

    /// <summary>Gets or sets the command invoked to navigate to the selected field message.</summary>
    public ICommand? NavigateToFieldCommand
    {
        get => (ICommand?)GetValue(NavigateToFieldCommandProperty);
        set => SetValue(NavigateToFieldCommandProperty, value);
    }

    /// <inheritdoc />
    bool IItemCommandSource.HasItemCommand(string name) => name == nameof(NavigateToFieldCommand);

    /// <summary>Replaces the item source with the new summary's messages, or clears it when there is no summary.</summary>
    /// <param name="dependencyObject">The validation summary whose state changed.</param>
    /// <param name="args">The change data that supplies the replacement state.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static void OnSummaryStateChanged(
        DependencyObject dependencyObject,
        DependencyPropertyChangedEventArgs args) =>
        ((ValidationSummary)dependencyObject).SetValue(
            ItemsSourceProperty,
            args.NewValue is ValidationSummaryState state ? ItemList.Create(state.Messages) : null);
}
