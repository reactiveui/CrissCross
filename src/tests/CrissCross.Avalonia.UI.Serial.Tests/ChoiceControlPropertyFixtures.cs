// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive;
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Appearance;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Appearance;
using CrissCross.Avalonia.UI.Controls;
#endif
using Grid = Avalonia.Controls.Grid;
using StackPanel = Avalonia.Controls.StackPanel;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the choice control tests share.</summary>
internal static class ChoiceControlPropertyFixtures
{
    /// <summary>The number of samples of the properties which show a window.</summary>
    internal const int Samples = 40;

    /// <summary>The most steps in one run.</summary>
    internal const int Steps = 8;

    /// <summary>The width and height of a star.</summary>
    internal const int Star = 20;

    /// <summary>The space after a star.</summary>
    internal const int Space = 4;

    /// <summary>The height of the middle of a star.</summary>
    internal const double Middle = 10;

    /// <summary>The stars of the example.</summary>
    internal const int ExampleStars = 5;

    /// <summary>A place on the second star of the example.</summary>
    internal const int Second = 30;

    /// <summary>A place on the fourth star of the example.</summary>
    internal const int Fourth = 90;

    /// <summary>Presses and drags over the stars.</summary>
    /// <param name="stars">The number of stars.</param>
    /// <param name="halves">Whether half stars count.</param>
    /// <param name="isReadOnly">Whether it takes no input.</param>
    /// <param name="places">Where the pointer goes.</param>
    /// <returns><see langword="true"/> when the value follows.</returns>
    internal static bool Rates(int stars, bool halves, bool isReadOnly, int[] places)
    {
        var rating = new ExposedRating
        {
            MaxRating = stars,
            HalfStarEnabled = halves,
            IsReadOnly = isReadOnly,
            StarSize = Star,
            StarSpacing = Space,
            HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Left,
        };
        using ControlHost host = new(rating);
        host.Window.UpdateLayout();
        var panel = host.Find<StackPanel>("PART_StarsPanel");
        var value = 0.0;
        var isDown = false;
        foreach (var raw in places)
        {
            // The first press has to land on the stars; a drag may leave them.
            var place = isDown ? raw : ((raw - 1) % ((stars * (Star + Space)) - Space)) + 1;
            var point = host.GetPosition(panel, place, Middle);
            if (isDown)
            {
                host.Window.MouseMove(point, RawInputModifiers.LeftMouseButton);
            }
            else
            {
                host.Window.MouseDown(point, MouseButton.Left);
                isDown = true;
            }

            value = isReadOnly ? value : Math.Min(stars, Rating(place, halves));
            if (rating.Value.CompareTo(value) != 0 || !Fills(panel, stars, value))
            {
                return false;
            }
        }

        // A move with no button held rates nothing.
        host.Window.MouseUp(host.GetPosition(panel, 1, Middle), MouseButton.Left);
        host.Window.MouseMove(host.GetPosition(panel, 1, Middle));
        return Every.One(
            rating.Value.CompareTo(value) == 0,
            rating.Templates == 1,
            rating.Presses == 1,
            rating.Moves > 0,
            rating.Changes >= (value > 0 ? 1 : 0));
    }

    /// <summary>Works out the rating a place stands for.</summary>
    /// <param name="place">The distance from the first star.</param>
    /// <param name="halves">Whether half stars count.</param>
    /// <returns>The rating.</returns>
    internal static double Rating(int place, bool halves)
    {
        // A half star counts once the pointer is a fifth of the way into it; without halves, an odd half rounds up.
        const int halfSteps = 2;
        const double counted = 0.8D;
        var units = (int)Math.Floor(((double)place * halfSteps / (Star + Space)) + counted);
        var whole = units < halfSteps ? 0 : units + (units % halfSteps);
        return (double)(halves ? units : whole) / halfSteps;
    }

    /// <summary>Checks the filled stars match the value.</summary>
    /// <param name="panel">The stars.</param>
    /// <param name="stars">How many there should be.</param>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when they match.</returns>
    internal static bool Fills(StackPanel panel, int stars, double value)
    {
        if (panel.Children.Count != stars)
        {
            return false;
        }

        for (var i = 0; i < stars; i++)
        {
            var filled = ((Grid)panel.Children[i]).Children[^1];
            var fraction = Math.Clamp(value - i, 0, 1);
            if (filled.IsVisible != fraction > 0 || (filled.Clip is null) != (fraction >= 1) || (filled.Clip is { } clip && clip.Bounds.Width.CompareTo(Star * fraction) != 0))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Presses thumbs and keeps the state they should leave.</summary>
    /// <param name="ups">For each press, whether the thumb is up.</param>
    /// <param name="allows">Whether the commands may run.</param>
    /// <returns><see langword="true"/> when they agree.</returns>
    internal static bool Toggles(bool[] ups, bool allows)
    {
        List<object?> up = [];
        List<object?> down = [];
        List<object?> announced = [];
        List<object?> routed = [];
        var thumbs = new ExposedThumbs { ThumbUpCommand = new Gate(allows, up), ThumbDownCommand = new Gate(allows, down) };
        thumbs.StateChanged += (_, e) => announced.Add(e);
        thumbs.AddHandler(ThumbRate.StateChangedEvent, (_, e) => routed.Add(e));
        var state = ThumbRateState.None;
        var wentUp = 0;
        var wentDown = 0;
        foreach (var isUp in ups)
        {
            var target = isUp ? ThumbRateState.Liked : ThumbRateState.Disliked;
            state = state == target ? ThumbRateState.None : target;
            if (isUp)
            {
                thumbs.ThumbUp();
                wentUp++;
            }
            else
            {
                thumbs.ThumbDown();
                wentDown++;
            }

            if (thumbs.State != state)
            {
                return false;
            }
        }

        return Every.One(
            announced.Count == ups.Length && routed.Count == ups.Length,
            thumbs.Changes == ups.Length,
            up.Count == (allows ? wentUp : 0),
            down.Count == (allows ? wentDown : 0));
    }

    /// <summary>Makes a choice and checks what it did.</summary>
    /// <param name="choice">The choice, and whether it goes through the command.</param>
    /// <param name="system">The system's theme.</param>
    /// <param name="allows">Whether the command may run.</param>
    /// <param name="highContrast">Whether high contrast is supported.</param>
    /// <returns><see langword="true"/> when the theme and state agree.</returns>
    internal static bool Sets(Drawn<object?, bool> choice, ApplicationTheme system, bool allows, bool highContrast)
    {
        List<object?> told = [];
        var themes = new Themes(system);
        var switcher = new ExposedSwitcher { ThemeService = themes, ThemeChangedCommand = new Gate(allows, told), SupportsHighContrast = highContrast };
        var changes = 0;
        switcher.ApplyThemeCommand.CanExecuteChanged += (_, _) => changes++;
        var canRun = switcher.ApplyThemeCommand.CanExecute(choice.First);
        if (choice.Second)
        {
            switcher.ApplyThemeCommand.Execute(choice.First);
        }
        else
        {
            switcher.ApplyChoice(choice.First);
        }

        var (selected, systemChoice) = Meant(choice.First, system);
        var expected = new ThemePreferenceState(selected, systemChoice, highContrast);
        var applied = selected == ThemeChoice.System ? system : ThemeFor(expected.EffectiveChoice);
        var created = switcher.CreateState();
        var isMoved = Moved(selected, systemChoice, highContrast);
        return Every.One(
            canRun && changes == (choice.Second? 1 : 0),
            themes.Applied is [var only] && only == applied,
            switcher.CurrentState?.EffectiveChoice == expected.EffectiveChoice,
            created.SelectedChoice == selected && created.EffectiveChoice == expected.EffectiveChoice,
            switcher.SelectedChoice == selected && switcher.SystemChoice == systemChoice,
            told.Count == (allows ? 1 : 0),
            switcher.Changes > 0 == isMoved);
    }

    /// <summary>Works out the choices a value and system theme stand for.</summary>
    /// <param name="value">The value chosen.</param>
    /// <param name="system">The system's theme.</param>
    /// <returns>The choice made and the system's choice.</returns>
    internal static Drawn<ThemeChoice, ThemeChoice> Meant(object? value, ApplicationTheme system)
    {
        var selected = value switch
        {
            ThemeChoice choice => choice,
            "dark" => ThemeChoice.Dark,
            _ => ThemeChoice.System,
        };
        var systemChoice = system switch
        {
            ApplicationTheme.Dark => ThemeChoice.Dark,
            ApplicationTheme.HighContrast => ThemeChoice.HighContrast,
            _ => ThemeChoice.Light,
        };
        return new(selected, systemChoice);
    }

    /// <summary>Gets whether any choice differs from a new switcher's.</summary>
    /// <param name="selected">The choice made.</param>
    /// <param name="system">The system's choice.</param>
    /// <param name="highContrast">Whether high contrast is supported.</param>
    /// <returns><see langword="true"/> when one differs.</returns>
    internal static bool Moved(ThemeChoice selected, ThemeChoice system, bool highContrast)
    {
        var untouched = new ThemeSwitcher();
        return selected != untouched.SelectedChoice || system != untouched.SystemChoice || highContrast != untouched.SupportsHighContrast;
    }

    /// <summary>Gets the theme a choice applies.</summary>
    /// <param name="choice">The effective choice.</param>
    /// <returns>The theme.</returns>
    internal static ApplicationTheme ThemeFor(ThemeChoice choice) => choice switch
    {
        ThemeChoice.Dark => ApplicationTheme.Dark,
        ThemeChoice.HighContrast => ApplicationTheme.HighContrast,
        _ => ApplicationTheme.Light,
    };

    /// <summary>A command which may refuse.</summary>
    /// <param name="allows">Whether it may run.</param>
    /// <param name="runs">The parameters it ran with.</param>
    [System.Diagnostics.DebuggerDisplay("Gate")]
    internal sealed class Gate(bool allows, List<object?> runs) : ICommand
    {
        /// <inheritdoc/>
        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => allows;

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void Execute(object? parameter) => runs.Add(parameter);
    }

    /// <summary>A theme service which records what is applied.</summary>
    /// <param name="system">The system's theme.</param>
    [System.Diagnostics.DebuggerDisplay("Themes: {Applied.Count}")]
    internal sealed class Themes(ApplicationTheme system) : IThemeService
    {
        /// <summary>Gets the themes applied.</summary>
        internal List<ApplicationTheme> Applied { get; } = [];

        /// <inheritdoc/>
        public ApplicationTheme GetTheme() => Applied is [.., var last] ? last : system;

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public ApplicationTheme GetSystemTheme() => system;

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public SystemTheme GetNativeSystemTheme() => default;

        /// <inheritdoc/>
        public bool SetTheme(ApplicationTheme applicationTheme)
        {
            Applied.Add(applicationTheme);
            return true;
        }

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public bool SetSystemAccent() => false;

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public bool SetAccent(Color accentColor) => false;

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public bool SetAccent(SolidColorBrush accentSolidBrush) => false;
    }

    /// <summary>A rating control which counts its input.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedRating: {Value}")]
    internal sealed class ExposedRating : RatingControl
    {
        /// <summary>Gets the templates applied.</summary>
        internal int Templates { get; private set; }

        /// <summary>Gets the presses.</summary>
        internal int Presses { get; private set; }

        /// <summary>Gets the moves.</summary>
        internal int Moves { get; private set; }

        /// <summary>Gets the changes of value.</summary>
        internal int Changes { get; private set; }

        /// <inheritdoc/>
        protected override Type StyleKeyOverride => typeof(RatingControl);

        /// <inheritdoc/>
        protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
        {
            if (e is not null)
            {
                Templates++;
            }

            base.OnApplyTemplate(e!);
        }

        /// <inheritdoc/>
        protected override void OnPointerPressed(PointerPressedEventArgs e)
        {
            if (e is not null)
            {
                Presses++;
            }

            base.OnPointerPressed(e!);
        }

        /// <inheritdoc/>
        protected override void OnPointerMoved(PointerEventArgs e)
        {
            if (e is not null)
            {
                Moves++;
            }

            base.OnPointerMoved(e!);
        }

        /// <inheritdoc/>
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property == ValueProperty)
            {
                Changes++;
            }

            base.OnPropertyChanged(change);
        }
    }

    /// <summary>A thumb rating which counts changes of its state.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedThumbs: {State}")]
    internal sealed class ExposedThumbs : ThumbRate
    {
        /// <summary>Gets the changes of state.</summary>
        internal int Changes { get; private set; }

        /// <inheritdoc/>
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property == StateProperty)
            {
                Changes++;
            }

            base.OnPropertyChanged(change);
        }
    }

    /// <summary>A theme switcher which counts changes of its choices.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedSwitcher: {SelectedChoice}")]
    internal sealed class ExposedSwitcher : ThemeSwitcher
    {
        /// <summary>Gets the changes of the choices.</summary>
        internal int Changes { get; private set; }

        /// <inheritdoc/>
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property == SupportsHighContrastProperty || change.Property == SelectedChoiceProperty || change.Property == SystemChoiceProperty)
            {
                Changes++;
            }

            base.OnPropertyChanged(change);
        }
    }
}
