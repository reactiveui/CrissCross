// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.Maui.UI.Controls;
#else
namespace CrissCross.Maui.UI.Controls;
#endif

/// <summary>Displays progress through a sequence of steps.</summary>
[System.Diagnostics.DebuggerDisplay("Stepper: {StepperState}")]
public class Stepper : ContentView
{
    /// <summary>Bindable property for <see cref="StepperState"/>.</summary>
    public static readonly BindableProperty StepperStateProperty = BindableProperty.Create(
        nameof(StepperState),
        typeof(StepperState),
        typeof(Stepper),
        propertyChanged: static (view, _, _) => ((Stepper)view).Refresh());

    /// <summary>Bindable property for <see cref="StepCommand"/>.</summary>
    public static readonly BindableProperty StepCommandProperty = BindableProperty.Create(
        nameof(StepCommand),
        typeof(ICommand),
        typeof(Stepper),
        propertyChanged: static (view, _, _) => ((Stepper)view).Refresh());

    /// <summary>Provides default spacing between rendered steps.</summary>
    private const double StepSpacing = 8;

    /// <summary>Provides default spacing between command buttons.</summary>
    private const double ActionSpacing = 8;

    /// <summary>Provides the default width for step status glyphs.</summary>
    private const double GlyphWidth = 24;

    /// <summary>Provides the progress label font size.</summary>
    private const double ProgressFontSize = 13;

    /// <summary>Provides vertical default content padding.</summary>
    private const double VerticalPadding = 4;

    /// <summary>Provides the previous navigation offset.</summary>
    private const int PreviousStepOffset = -1;

    /// <summary>Provides the next navigation offset.</summary>
    private const int NextStepOffset = 1;

    /// <summary>Provides the primary text semantic resource key.</summary>
    private const string TextColorResourceKey = "CrissCrossTextColor";

    /// <summary>Provides the muted text semantic resource key.</summary>
    private const string MutedTextColorResourceKey = "CrissCrossMutedTextColor";

    /// <summary>Provides the accent fill semantic resource key.</summary>
    private const string AccentColorResourceKey = "CrissCrossAccentColor";

    /// <summary>Provides the accent text semantic resource key.</summary>
    private const string AccentTextColorResourceKey = "CrissCrossAccentTextColor";

    /// <summary>Provides the neutral surface semantic resource key.</summary>
    private const string NeutralSurfaceColorResourceKey = "CrissCrossNeutralSurfaceColor";

    /// <summary>Provides the success semantic resource key.</summary>
    private const string SuccessColorResourceKey = "CrissCrossSuccessColor";

    /// <summary>Provides the caution semantic resource key.</summary>
    private const string CautionColorResourceKey = "CrissCrossCautionColor";

    /// <summary>Provides the danger semantic resource key.</summary>
    private const string DangerColorResourceKey = "CrissCrossDangerColor";

    /// <summary>Displays compact progress text.</summary>
    private readonly Label _progress = new() { FontSize = ProgressFontSize };

    /// <summary>Hosts rendered step rows.</summary>
    private readonly VerticalStackLayout _steps = new() { Spacing = StepSpacing };

    /// <summary>Moves to the previous allowed step.</summary>
    private readonly Button _previous = new() { Text = "Previous" };

    /// <summary>Moves to the next allowed step.</summary>
    private readonly Button _next = new() { Text = "Next" };

    /// <summary>Emits a finish request when the state allows completion.</summary>
    private readonly Button _finish = new() { Text = "Finish" };

    /// <summary>Command that moves to the previous allowed step.</summary>
    private readonly Command _previousCommand;

    /// <summary>Command that moves to the next allowed step.</summary>
    private readonly Command _nextCommand;

    /// <summary>Command that emits a finish request when allowed.</summary>
    private readonly Command _finishCommand;

    /// <summary>Initializes a new instance of the <see cref="Stepper"/> class.</summary>
    public Stepper()
    {
        _previousCommand = new(() => MoveBy(PreviousStepOffset), () => StepperState?.CanGoPrevious == true);
        _nextCommand = new(() => MoveBy(NextStepOffset), () => StepperState?.CanGoNext == true);
        _finishCommand = new(Finish, () => StepperState?.CanFinish == true);
        _progress.SetDynamicResource(Label.TextColorProperty, MutedTextColorResourceKey);
        _previous.SetDynamicResource(Button.BackgroundColorProperty, NeutralSurfaceColorResourceKey);
        _previous.SetDynamicResource(Button.TextColorProperty, TextColorResourceKey);
        _next.SetDynamicResource(Button.BackgroundColorProperty, AccentColorResourceKey);
        _next.SetDynamicResource(Button.TextColorProperty, AccentTextColorResourceKey);
        _finish.SetDynamicResource(Button.BackgroundColorProperty, AccentColorResourceKey);
        _finish.SetDynamicResource(Button.TextColorProperty, AccentTextColorResourceKey);
        _previous.Command = _previousCommand;
        _next.Command = _nextCommand;
        _finish.Command = _finishCommand;

        HorizontalStackLayout actions = new() { Spacing = ActionSpacing, Children = { _previous, _next, _finish } };
        Content = new VerticalStackLayout { Padding = new(0, VerticalPadding), Spacing = StepSpacing, Children = { _progress, _steps, actions } };
        Refresh();
    }

    /// <summary>Gets or sets the shared CrissCross state projected by this control.</summary>
    public StepperState? StepperState
    {
        get => (StepperState?)GetValue(StepperStateProperty);
        set => SetValue(StepperStateProperty, value);
    }

    /// <summary>Gets or sets the command invoked by the control surface.</summary>
    public ICommand? StepCommand
    {
        get => (ICommand?)GetValue(StepCommandProperty);
        set => SetValue(StepCommandProperty, value);
    }

    /// <summary>Gets the glyph for a step status.</summary>
    /// <param name="status">The step status.</param>
    /// <param name="isCurrent">A value indicating whether the step is current.</param>
    /// <returns>The visible glyph.</returns>
    internal static string GetStatusGlyph(StepStatus status, bool isCurrent) => status switch
    {
        StepStatus.Completed => "\u2713",
        StepStatus.Skipped => "\u2212",
        StepStatus.Warning => "!",
        StepStatus.Error => "\u00D7",
        _ => isCurrent ? "\u25CF" : "\u25CB",
    };

    /// <summary>Gets the semantic resource key for a step status.</summary>
    /// <param name="status">The step status.</param>
    /// <param name="isCurrent">A value indicating whether the step is current.</param>
    /// <returns>The dynamic resource key.</returns>
    internal static string GetStatusResource(StepStatus status, bool isCurrent) => status switch
    {
        StepStatus.Completed => SuccessColorResourceKey,
        StepStatus.Warning => CautionColorResourceKey,
        StepStatus.Error => DangerColorResourceKey,
        _ => isCurrent ? AccentColorResourceKey : MutedTextColorResourceKey,
    };

    /// <summary>Creates an empty row for one step.</summary>
    /// <returns>The row, holding a status glyph and a title.</returns>
    private static HorizontalStackLayout CreateStepRow()
    {
        Label glyph = new() { FontAttributes = FontAttributes.Bold, HorizontalTextAlignment = TextAlignment.Center, WidthRequest = GlyphWidth };
        return new() { Spacing = StepSpacing, Children = { glyph, new Label() } };
    }

    /// <summary>Shows a step in a row.</summary>
    /// <param name="row">The row.</param>
    /// <param name="step">The step.</param>
    /// <param name="isCurrent">Whether the step is the current one.</param>
    private static void UpdateStepRow(HorizontalStackLayout row, StepDescriptor step, bool isCurrent)
    {
        var glyph = (Label)row.Children[0];
        var title = (Label)row.Children[1];
        glyph.Text = GetStatusGlyph(step.Status, isCurrent);
        title.FontAttributes = isCurrent ? FontAttributes.Bold : FontAttributes.None;
        title.Text = step.DisplayTitle;
        glyph.SetDynamicResource(Label.TextColorProperty, GetStatusResource(step.Status, isCurrent));
        title.SetDynamicResource(Label.TextColorProperty, step.IsAvailable ? TextColorResourceKey : MutedTextColorResourceKey);
    }

    /// <summary>Emits a finish request through the external command.</summary>
    private void Finish()
    {
        var state = StepperState;
        if (state?.CanFinish != true)
        {
            return;
        }

        EmitStep(state.CurrentStep!);
    }

    /// <summary>Moves relative to the current step when that movement is allowed.</summary>
    /// <param name="offset">The relative step offset.</param>
    private void MoveBy(int offset)
    {
        // The state only allows a move to an existing and available step.
        var state = StepperState;
        if ((offset == PreviousStepOffset ? state?.CanGoPrevious : state?.CanGoNext) != true)
        {
            return;
        }

        EmitStep(state!.Steps[state.CurrentIndex + offset]);
    }

    /// <summary>Emits an allowed step through per-step and aggregate commands.</summary>
    /// <param name="step">The emitted step.</param>
    private void EmitStep(StepDescriptor step)
    {
        // A step is only emitted from a state that allows it, so that state has a current step.
        StepTransitions.Run(StepperState!.CurrentStep, step);
        _ = CommandExecution.TryExecute(StepCommand, step);
    }

    /// <summary>Updates the composed native content from the current stepper snapshot.</summary>
    private void Refresh()
    {
        var state = StepperState;
        var progressText = state?.ProgressText ?? "No steps";
        _progress.Text = progressText;
        var steps = state?.Steps;
        var count = steps?.Count ?? 0;
        while (_steps.Children.Count > count)
        {
            _steps.Children.RemoveAt(_steps.Children.Count - 1);
        }

        // The rows are kept, so moving between steps only changes what they show.
        for (var index = 0; index < count; index++)
        {
            if (index == _steps.Children.Count)
            {
                _steps.Children.Add(CreateStepRow());
            }

            var step = steps![index];
            UpdateStepRow((HorizontalStackLayout)_steps.Children[index], step, ReferenceEquals(step, state!.CurrentStep));
        }

        RefreshCommandAvailability();
        SemanticProperties.SetDescription(this, progressText);
    }

    /// <summary>Updates command availability and button enabled states.</summary>
    private void RefreshCommandAvailability()
    {
        _previousCommand.ChangeCanExecute();
        _nextCommand.ChangeCanExecute();
        _finishCommand.ChangeCanExecute();
        _previous.IsEnabled = _previousCommand.CanExecute(null);
        _next.IsEnabled = _nextCommand.CanExecute(null);
        _finish.IsEnabled = _finishCommand.CanExecute(null);
    }
}
