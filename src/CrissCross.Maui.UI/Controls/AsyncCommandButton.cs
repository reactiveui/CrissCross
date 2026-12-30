// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.Maui.UI.Controls;
#else
namespace CrissCross.Maui.UI.Controls;
#endif

/// <summary>Represents the AsyncCommandButton type.</summary>
[System.Diagnostics.DebuggerDisplay("AsyncCommandButton: {CancelCommand}")]
public partial class AsyncCommandButton : Button, ICommandStateButton
{
    /// <summary>Bindable property for <see cref="State"/>.</summary>
    public static readonly BindableProperty StateProperty = BindableProperty.Create(
        nameof(State),
        typeof(CommandButtonState),
        typeof(AsyncCommandButton),
        CommandButtonState.Idle);

    /// <summary>Bindable property for <see cref="IsExecuting"/>.</summary>
    public static readonly BindableProperty IsExecutingProperty = BindableProperty.Create(
        nameof(IsExecuting),
        typeof(bool),
        typeof(AsyncCommandButton),
        false,
        propertyChanged: CommandStateButtonOperations.IsExecutingChanged);

    /// <summary>Bindable property for <see cref="Progress"/>.</summary>
    public static readonly BindableProperty ProgressProperty = BindableProperty.Create(
        nameof(Progress),
        typeof(double?),
        typeof(AsyncCommandButton));

    /// <summary>Bindable property for <see cref="ExecutingText"/>.</summary>
    public static readonly BindableProperty ExecutingTextProperty = BindableProperty.Create(
        nameof(ExecutingText),
        typeof(string),
        typeof(AsyncCommandButton),
        "Working...");

    /// <summary>Bindable property for <see cref="ErrorText"/>.</summary>
    public static readonly BindableProperty ErrorTextProperty = BindableProperty.Create(
        nameof(ErrorText),
        typeof(string),
        typeof(AsyncCommandButton));

    /// <summary>Bindable property for <see cref="CancelCommand"/>.</summary>
    public static readonly BindableProperty CancelCommandProperty = BindableProperty.Create(
        nameof(CancelCommand),
        typeof(ICommand),
        typeof(AsyncCommandButton));

    /// <summary>Bindable property for <see cref="CancelText"/>.</summary>
    public static readonly BindableProperty CancelTextProperty = BindableProperty.Create(
        nameof(CancelText),
        typeof(string),
        typeof(AsyncCommandButton),
        "Cancel");

    /// <summary>Gets or sets the command used by templates to cancel the current operation.</summary>
    public ICommand? CancelCommand
    {
        get => (ICommand?)GetValue(CancelCommandProperty);
        set => SetValue(CancelCommandProperty, value);
    }

    /// <summary>Gets or sets the text displayed for the cancellation affordance.</summary>
    public string? CancelText
    {
        get => (string?)GetValue(CancelTextProperty);
        set => SetValue(CancelTextProperty, value);
    }
}
