// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A button that shows the state of the command it runs.</summary>
[TemplatePart(Name = ContentPart, Type = typeof(Microsoft.UI.Xaml.Controls.ContentPresenter))]
[TemplatePart(Name = ProgressPart, Type = typeof(Microsoft.UI.Xaml.Controls.ProgressBar))]
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
[Microsoft.UI.Xaml.Data.Bindable]
public partial class CommandButton : Microsoft.UI.Xaml.Controls.Button, ICommandStateControl
{
    /// <summary>Property for <see cref="State"/>.</summary>
    public static readonly DependencyProperty StateProperty = DependencyProperty.Register(
        nameof(State),
        typeof(CommandButtonState),
        typeof(CommandButton),
        new(CommandButtonState.Idle, static (d, _) => ((CommandButton)d).UpdateState()));

    /// <summary>Property for <see cref="Progress"/>.</summary>
    public static readonly DependencyProperty ProgressProperty = DependencyProperty.Register(
        nameof(Progress),
        typeof(double?),
        typeof(CommandButton),
        new(null, static (d, _) => ((CommandButton)d).UpdateState()));

    /// <summary>Property for <see cref="ExecutingContent"/>.</summary>
    public static readonly DependencyProperty ExecutingContentProperty = DependencyProperty.Register(
        nameof(ExecutingContent),
        typeof(object),
        typeof(CommandButton),
        new("Working...", static (d, _) => ((CommandButton)d).UpdateState()));

    /// <summary>Property for <see cref="ErrorContent"/>.</summary>
    public static readonly DependencyProperty ErrorContentProperty = DependencyProperty.Register(
        nameof(ErrorContent),
        typeof(object),
        typeof(CommandButton),
        new(null, static (d, _) => ((CommandButton)d).UpdateState()));

    /// <summary>The name of the presenter that shows the content of the current state.</summary>
    private const string ContentPart = "ContentPresenter";

    /// <summary>The name of the bar that shows the progress.</summary>
    private const string ProgressPart = "PART_Progress";

    /// <summary>The values that change.</summary>
    private CommandButtonControlState _state;

    /// <summary>Initializes a new instance of the <see cref="CommandButton"/> class.</summary>
    public CommandButton() => DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(CommandButton));

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        UpdateIconState();
        _state = _state with
        {
            Presenter = GetTemplateChild(ContentPart) as Microsoft.UI.Xaml.Controls.ContentPresenter,
            ProgressBar = GetTemplateChild(ProgressPart) as Microsoft.UI.Xaml.Controls.ProgressBar,
        };
        UpdateState();
    }

    /// <inheritdoc />
    protected override void OnContentChanged(object oldContent, object newContent)
    {
        base.OnContentChanged(oldContent, newContent);
        UpdateIconState();
        UpdateState();
    }

    /// <summary>Switches the button to the executing state when execution starts, and back to idle when it stops.</summary>
    /// <param name="d">The button.</param>
    /// <param name="e">The property change data that indicates whether the command is executing.</param>
    private static void OnIsExecutingChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var button = (CommandButton)d;
        button.State = CommandButtonTransitions.Next((bool)e.NewValue, button.State);
    }

    /// <summary>Shows the content and the progress of the current state.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void UpdateState() => CommandButtonOperations.Show(in _state, State, Progress, Content, ExecutingContent, ErrorContent);
}
