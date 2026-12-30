// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A button for asynchronous commands that shows the state of the command it runs.</summary>
[TemplatePart(Name = ContentPart, Type = typeof(Microsoft.UI.Xaml.Controls.ContentPresenter))]
[TemplatePart(Name = ProgressPart, Type = typeof(Microsoft.UI.Xaml.Controls.ProgressBar))]
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
[Microsoft.UI.Xaml.Data.Bindable]
public partial class AsyncCommandButton : Microsoft.UI.Xaml.Controls.Button, ICommandStateControl
{
    /// <summary>Property for <see cref="State"/>.</summary>
    public static readonly DependencyProperty StateProperty = DependencyProperty.Register(
        nameof(State),
        typeof(CommandButtonState),
        typeof(AsyncCommandButton),
        new(CommandButtonState.Idle, static (d, _) => ((AsyncCommandButton)d).UpdateState()));

    /// <summary>Property for <see cref="Progress"/>.</summary>
    public static readonly DependencyProperty ProgressProperty = DependencyProperty.Register(
        nameof(Progress),
        typeof(double?),
        typeof(AsyncCommandButton),
        new(null, static (d, _) => ((AsyncCommandButton)d).UpdateState()));

    /// <summary>Property for <see cref="ExecutingContent"/>.</summary>
    public static readonly DependencyProperty ExecutingContentProperty = DependencyProperty.Register(
        nameof(ExecutingContent),
        typeof(object),
        typeof(AsyncCommandButton),
        new("Working...", static (d, _) => ((AsyncCommandButton)d).UpdateState()));

    /// <summary>Property for <see cref="ErrorContent"/>.</summary>
    public static readonly DependencyProperty ErrorContentProperty = DependencyProperty.Register(
        nameof(ErrorContent),
        typeof(object),
        typeof(AsyncCommandButton),
        new(null, static (d, _) => ((AsyncCommandButton)d).UpdateState()));

    /// <summary>Property for <see cref="IsExecuting"/>.</summary>
    public static readonly DependencyProperty IsExecutingProperty = DependencyProperty.Register(
        nameof(IsExecuting),
        typeof(bool),
        typeof(AsyncCommandButton),
        new(false, OnIsExecutingChanged));

    /// <summary>The name of the presenter that shows the content of the current state.</summary>
    private const string ContentPart = "ContentPresenter";

    /// <summary>The name of the bar that shows the progress.</summary>
    private const string ProgressPart = "PART_Progress";

    /// <summary>The values that change.</summary>
    private CommandButtonControlState _state;

    /// <summary>Initializes a new instance of the <see cref="CommandButton"/> class.</summary>
    public AsyncCommandButton() => DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(AsyncCommandButton));

    /// <summary>Switches the button to the executing state when execution starts, and back to idle when it stops.</summary>
    /// <param name="d">The button.</param>
    /// <param name="e">The property change data that indicates whether the command is executing.</param>
    private static void OnIsExecutingChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var button = (AsyncCommandButton)d;
        button.State = CommandButtonTransitions.Next((bool)e.NewValue, button.State);
    }

    /// <summary>Shows the content and the progress of the current state.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void UpdateState() => CommandButtonOperations.Show(in _state, State, Progress, Content, ExecutingContent, ErrorContent);
}
