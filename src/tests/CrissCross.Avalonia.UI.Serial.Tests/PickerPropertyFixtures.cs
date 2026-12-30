// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CalendarDatePicker = CrissCross.Reactive.Avalonia.UI.Controls.CalendarDatePicker;
using DateTimePicker = CrissCross.Reactive.Avalonia.UI.Controls.DateTimePicker;
#else
using CrissCross.Avalonia.UI.Controls;
using CalendarDatePicker = CrissCross.Avalonia.UI.Controls.CalendarDatePicker;
using DateTimePicker = CrissCross.Avalonia.UI.Controls.DateTimePicker;
#endif
using Border = Avalonia.Controls.Border;
using TextBox = Avalonia.Controls.TextBox;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the picker tests share.</summary>
internal static class PickerPropertyFixtures
{
    /// <summary>The number of samples of the properties which show a window.</summary>
    internal const int Samples = 30;

    /// <summary>The side of the things pressed.</summary>
    internal const int Side = 100;

    /// <summary>The way of changing a colour by its slider.</summary>
    internal const int BySlider = 2;

    /// <summary>Opens the calendar and chooses a day.</summary>
    /// <param name="held">The day already set.</param>
    /// <param name="chosen">The day chosen.</param>
    /// <param name="hasDate">Whether a day is already set.</param>
    /// <returns><see langword="true"/> when the date follows.</returns>
    internal static bool Chooses(int held, int chosen, bool hasDate)
    {
        var first = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);
        var start = hasDate ? new DateTimeOffset(first.AddDays(held), TimeSpan.Zero) : (DateTimeOffset?)null;
        var picker = new ExposedCalendar { Date = start };
        using ControlHost host = new(picker);
        picker.Press();
        var calendar = (global::Avalonia.Controls.Calendar?)picker.Popup?.Child;
        if (!picker.IsCalendarOpen || calendar is null)
        {
            return false;
        }

        var day = first.AddDays(chosen);
        var isSame = hasDate && held == chosen;
        picker.Press();
        var isClosed = !picker.IsCalendarOpen;
        picker.Press();
        calendar.SelectedDate = day;
        var chosenOffset = TimeZoneInfo.Local.GetUtcOffset(day);
        return Every.One(
            isClosed,
            isSame ? picker.Date == start : picker.Date == new DateTimeOffset(day, chosenOffset),
            isSame || !picker.IsCalendarOpen,
            isSame || picker.Selections > 0,
            picker.Clicks > 0 && picker.Openings > 0,
            ReferenceEquals(picker.Popup!.Child, calendar));
    }

    /// <summary>Changes a colour in several ways and compares every part.</summary>
    /// <param name="steps">The changes.</param>
    /// <returns><see langword="true"/> when the parts always agree.</returns>
    internal static bool Mixes(Drawn<int, uint, bool>[] steps)
    {
        var red = new global::Avalonia.Controls.Slider { Name = "PART_RedSlider", Maximum = byte.MaxValue };
        var text = new TextBox { Name = "PART_HexTextBox" };
        var preview = new Border { Name = "PART_ColorPreview" };
        var picker = new ExposedColour
        {
            Template = new FuncControlTemplate<ColorPicker>((_, scope) =>
            {
                scope.Register("PART_RedSlider", red);
                scope.Register("PART_HexTextBox", text);
                scope.Register("PART_ColorPreview", preview);
                return new global::Avalonia.Controls.StackPanel { Children = { red, text, preview } };
            }),
        };
        using ControlHost host = new(picker);
        var initial = picker.Color;
        var isMoved = false;
        foreach (var (kind, value, alpha) in steps)
        {
            var colour = Color.FromUInt32(value);
            isMoved |= picker.Color != initial;
            var expected = Change(picker, red, kind, colour, alpha);
            var hex = picker.IsAlphaEnabled
                ? $"#{expected.A:X2}{expected.R:X2}{expected.G:X2}{expected.B:X2}"
                : $"#{expected.R:X2}{expected.G:X2}{expected.B:X2}";
            if (!Shows(picker, expected, hex) || text.Text != hex || red.Value.CompareTo(expected.R) != 0 || (preview.Background as SolidColorBrush)?.Color != expected)
            {
                return false;
            }
        }

        isMoved |= picker.Color != initial;
        return picker.Templates == 1 && (!isMoved || picker.Changes > 0);
    }

    /// <summary>Makes one change to a colour picker.</summary>
    /// <param name="picker">The picker.</param>
    /// <param name="red">Its red slider.</param>
    /// <param name="kind">The way of changing.</param>
    /// <param name="colour">The colour asked for.</param>
    /// <param name="alpha">Whether alpha is shown.</param>
    /// <returns>The colour it should hold.</returns>
    internal static Color Change(ColorPicker picker, global::Avalonia.Controls.Slider red, int kind, Color colour, bool alpha)
    {
        var before = picker.Color;
        switch (kind)
        {
            case 0:
                {
                    picker.Color = colour;
                    return colour;
                }

            case 1:
                {
                    picker.Red = colour.R;
                    picker.Green = colour.G;
                    picker.Blue = colour.B;
                    picker.Alpha = colour.A;
                    return colour;
                }

            case BySlider:
                {
                    red.Value = colour.R;
                    return new(before.A, colour.R, before.G, before.B);
                }

            default:
                {
                    picker.IsAlphaEnabled = alpha;
                    return before;
                }
        }
    }

    /// <summary>Compares a picker's properties with a colour.</summary>
    /// <param name="picker">The picker.</param>
    /// <param name="colour">The colour.</param>
    /// <param name="hex">Its text.</param>
    /// <returns><see langword="true"/> when they agree.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static bool Shows(ColorPicker picker, Color colour, string hex) => Every.One(
        picker.Color == colour,
        picker.Red == colour.R && picker.Green == colour.G,
        picker.Blue == colour.B && picker.Alpha == colour.A,
        picker.HexValue == hex);

    /// <summary>Presses one place on a square slider and drags to another.</summary>
    /// <param name="x">The first distance across.</param>
    /// <param name="y">The first distance down.</param>
    /// <param name="toX">The second distance across.</param>
    /// <param name="toY">The second distance down.</param>
    /// <returns><see langword="true"/> when the values and thumb follow.</returns>
    internal static bool Drags(int x, int y, int toX, int toY)
    {
        var canvas = new Canvas { Name = "PART_Canvas", Width = Side, Height = Side, Background = Brushes.White };
        var thumb = new Border { Name = "PART_Thumb" };
        var slider = new ExposedSquare
        {
            MinimumX = 0,
            MaximumX = Side,
            MinimumY = 0,
            MaximumY = Side,
            ThumbSize = 0,
            Template = new FuncControlTemplate<SquareSlider>((_, scope) =>
            {
                scope.Register("PART_Canvas", canvas);
                scope.Register("PART_Thumb", thumb);
                canvas.Children.Add(thumb);
                return canvas;
            }),
        };
        using ControlHost host = new(slider);
        host.Window.UpdateLayout();

        // Moving without a press picks nothing.
        var left = slider.ValueX;
        var up = slider.ValueY;
        host.Window.MouseMove(host.GetPosition(canvas, toX, toY));
        var isIdle = slider.ValueX.CompareTo(left) == 0 && slider.ValueY.CompareTo(up) == 0;
        host.Window.MouseDown(host.GetPosition(canvas, x, y), MouseButton.Left);
        var isPressed = Picks(slider, thumb, x, y);
        host.Window.MouseMove(host.GetPosition(canvas, toX, toY), RawInputModifiers.LeftMouseButton);
        var isDragged = Picks(slider, thumb, toX, toY);
        host.Window.MouseUp(host.GetPosition(canvas, toX, toY), MouseButton.Left);
        slider.MaximumX = 1;
        slider.MaximumY = 1;
        return Every.One(isIdle, isPressed, isDragged, slider.ValueX <= 1 && slider.ValueY <= 1, slider.Templates == 1, slider.Changes > 0);
    }

    /// <summary>Compares a square slider with a place on it.</summary>
    /// <param name="slider">The slider.</param>
    /// <param name="thumb">Its thumb.</param>
    /// <param name="x">The distance across.</param>
    /// <param name="y">The distance down.</param>
    /// <returns><see langword="true"/> when they agree.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static bool Picks(SquareSlider slider, Border thumb, int x, int y) => Every.One(
        Math.Abs(slider.ValueX - x) < 1,
        Math.Abs(slider.ValueY - (Side - y)) < 1,
        Math.Abs(Canvas.GetLeft(thumb) - x) < 1,
        Math.Abs(Canvas.GetTop(thumb) - y) < 1);

    /// <summary>A calendar picker which shows its popup.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedCalendar: {Date}")]
    internal sealed class ExposedCalendar : CalendarDatePicker
    {
        /// <summary>Gets the clicks.</summary>
        internal int Clicks { get; private set; }

        /// <summary>Gets the times opened.</summary>
        internal int Openings { get; private set; }

        /// <summary>Gets the days selected.</summary>
        internal int Selections { get; private set; }

        /// <summary>Gets the popup, once made.</summary>
        internal Popup? Popup
        {
            get
            {
                foreach (var child in LogicalChildren)
                {
                    if (child is Popup popup)
                    {
                        return popup;
                    }
                }

                return null;
            }
        }

        /// <summary>Clicks it.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Press() => OnClick();

        /// <inheritdoc/>
        protected override void OnClick()
        {
            if (Every.Ran(base.OnClick))
            {
                Clicks++;
            }
        }

        /// <inheritdoc/>
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property == IsCalendarOpenProperty)
            {
                Openings++;
            }

            base.OnPropertyChanged(change);
        }

        /// <inheritdoc/>
        protected override void OnSelectedDatesChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (e is not null)
            {
                Selections++;
            }

            base.OnSelectedDatesChanged(sender, e!);
        }
    }

    /// <summary>A date and time picker which counts changes of its moment.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedMoment: {SelectedDate}")]
    internal sealed class ExposedMoment : DateTimePicker
    {
        /// <summary>Gets the changes of the moment.</summary>
        internal int Changes { get; private set; }

        /// <inheritdoc/>
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property == SelectedDateProperty)
            {
                Changes++;
            }

            base.OnPropertyChanged(change);
        }
    }

    /// <summary>A colour picker which counts its templates and changes.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedColour: {HexValue}")]
    internal sealed class ExposedColour : ColorPicker
    {
        /// <summary>Gets the templates applied.</summary>
        internal int Templates { get; private set; }

        /// <summary>Gets the changes of colour.</summary>
        internal int Changes { get; private set; }

        /// <inheritdoc/>
        protected override Type StyleKeyOverride => typeof(ColorPicker);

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
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property == ColorProperty)
            {
                Changes++;
            }

            base.OnPropertyChanged(change);
        }
    }

    /// <summary>A square slider which counts its templates and changes.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedSquare: {ValueX}")]
    internal sealed class ExposedSquare : SquareSlider
    {
        /// <summary>Gets the templates applied.</summary>
        internal int Templates { get; private set; }

        /// <summary>Gets the changes across.</summary>
        internal int Changes { get; private set; }

        /// <inheritdoc/>
        protected override Type StyleKeyOverride => typeof(SquareSlider);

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
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property == ValueXProperty)
            {
                Changes++;
            }

            base.OnPropertyChanged(change);
        }
    }
}
