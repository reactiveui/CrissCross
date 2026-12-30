// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using Size = Avalonia.Size;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the styled property tests share.</summary>
internal static class StyledPropertyPropertyFixtures
{
    /// <summary>The number of rows sampled.</summary>
    internal const int Samples = 3000;

    /// <summary>The room a control is measured in.</summary>
    internal const double Room = 500;

    /// <summary>A number unlike any default.</summary>
    internal const int Other = 7;

    /// <summary>The least number a value is chosen by.</summary>
    internal const int Least = 2;

    /// <summary>The greatest number a value is chosen by.</summary>
    internal const int Greatest = 40;

    /// <summary>Lists the rows that do not match, so that a failure names them.</summary>
    /// <returns>Each fault.</returns>
    internal static string Failures()
    {
        var failures = new System.Text.StringBuilder();
        foreach (var row in StyledPropertyTable.Rows())
        {
            if (Fault(row, Other) is { } fault)
            {
                _ = failures.Append(row.Owner.Name).Append('.').Append(row.Property.Name).Append(' ').Append(fault).Append("; ");
            }
        }

        return failures.ToString();
    }

    /// <summary>Compares one row with a new control.</summary>
    /// <param name="row">The row.</param>
    /// <param name="pick">Chooses the value set.</param>
    /// <returns>What differs, or nothing.</returns>
    internal static string? Fault(StyledPropertyRow row, int pick)
    {
        var control = row.Create();
        var found = Show(row.Read(control));
        if (row.Property.OwnerType != row.Owner || found != row.Default)
        {
            return $"is {found}";
        }

        return row.Remeasures is { } remeasures ? ChangeFault(row, control, remeasures, pick) : null;
    }

    /// <summary>Changes the property and compares what the control reads and asks for.</summary>
    /// <param name="row">The row.</param>
    /// <param name="control">A new control.</param>
    /// <param name="remeasures">Whether a new measure should be asked for.</param>
    /// <param name="pick">Chooses the value set.</param>
    /// <returns>What differs, or nothing.</returns>
    internal static string? ChangeFault(StyledPropertyRow row, AvaloniaObject control, bool remeasures, int pick)
    {
        if (control is not Control shown)
        {
            return null;
        }

        shown.Measure(new(Room, Room));
        var before = row.Read(control);
        var other = Another(row, before, pick);
        var isNew = Show(other) != Show(before);
        _ = shown.SetValue(row.Property, other);

        // A window's measure belongs to its platform, which answers differently from one run to another.
        if (isNew && shown is not global::Avalonia.Controls.TopLevel && shown.IsMeasureValid == remeasures)
        {
            return remeasures ? "did not ask for a measure" : "asked for a measure";
        }

        var read = Show(row.Read(control));
        return read == Show(other) ? null : $"read {read} for {Show(other)}";
    }

    /// <summary>Writes a value as the table does.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The text.</returns>
    internal static string? Show(object? value) => value switch
    {
        null => null,
        ISolidColorBrush brush => brush.Color.ToString(),
        System.Windows.Input.ICommand => "command",
        string text => text,
        IEnumerable items => Count(items),
        IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
        AvaloniaObject other => other.GetType().Name,
        _ => value.ToString(),
    };

    /// <summary>Writes how many items a collection holds.</summary>
    /// <param name="items">The collection.</param>
    /// <returns>The text.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static string Count(IEnumerable items) => items is ICollection held ? $"{held.Count} items" : items.GetType().Name;

    /// <summary>Makes a value of the property's type.</summary>
    /// <param name="row">The row.</param>
    /// <param name="current">The present value.</param>
    /// <param name="pick">Chooses the value.</param>
    /// <returns>The value.</returns>
    internal static object? Another(StyledPropertyRow row, object? current, int pick)
    {
        var type = row.Property.PropertyType;
        var plain = Nullable.GetUnderlyingType(type) ?? type;
        if (row.Property.Name == "Icon" && plain == typeof(object))
        {
            return new SymbolIcon();
        }

        return plain.IsEnum ? AnotherName(plain, pick) : AnotherScalar(plain, current, pick) ?? AnotherShape(plain, pick) ?? AnotherObject(plain, pick);
    }

    /// <summary>Picks a value of an enum.</summary>
    /// <param name="type">The enum.</param>
    /// <param name="pick">Chooses the value.</param>
    /// <returns>The value.</returns>
    internal static object AnotherName(Type type, int pick)
    {
        var values = Enum.GetValuesAsUnderlyingType(type);
        return Enum.ToObject(type, values.GetValue(pick % values.Length)!);
    }

    /// <summary>Makes a truth, number or text.</summary>
    /// <param name="type">The type.</param>
    /// <param name="current">The present value.</param>
    /// <param name="pick">Chooses the value.</param>
    /// <returns>The value, or nothing for another type.</returns>
    internal static object? AnotherScalar(Type type, object? current, int pick)
    {
        if (type == typeof(bool))
        {
            return current is not true;
        }

        if (type == typeof(double))
        {
            // A property whose default is one may only take fractions.
            return current is double number && Math.Abs(number - 1) < double.Epsilon ? 1D / pick : (double)pick;
        }

        if (type == typeof(int))
        {
            return pick;
        }

        if (type == typeof(long))
        {
            return (long)pick;
        }

        return type == typeof(string) || type == typeof(object) ? $"changed {pick}" : null;
    }

    /// <summary>Makes a brush, colour or measurement.</summary>
    /// <param name="type">The type.</param>
    /// <param name="pick">Chooses the value.</param>
    /// <returns>The value, or nothing for another type.</returns>
    internal static object? AnotherShape(Type type, int pick)
    {
        var colour = Color.FromRgb((byte)pick, byte.MaxValue, (byte)pick);
        if (typeof(IBrush).IsAssignableFrom(type))
        {
            return new SolidColorBrush(colour);
        }

        if (type == typeof(Color))
        {
            return colour;
        }

        if (type == typeof(Thickness))
        {
            return new Thickness(pick);
        }

        if (type == typeof(CornerRadius))
        {
            return new CornerRadius(pick);
        }

        if (type == typeof(Size))
        {
            return new Size(Room, Room + pick);
        }

        return type == typeof(Geometry) ? new RectangleGeometry() : null;
    }

    /// <summary>Makes an object of another type.</summary>
    /// <param name="type">The type.</param>
    /// <param name="pick">Chooses the value.</param>
    /// <returns>The value.</returns>
    internal static object? AnotherObject(Type type, int pick)
    {
        if (type == typeof(FontFamily))
        {
            return new FontFamily($"Family {pick}");
        }

        if (type == typeof(FontWeight))
        {
            return int.IsEvenInteger(pick) ? FontWeight.Light : FontWeight.Bold;
        }

        if (type == typeof(TimeSpan))
        {
            return TimeSpan.FromHours(pick);
        }

        if (type == typeof(DateTimeOffset))
        {
            return DateTimeOffset.UnixEpoch.AddDays(pick);
        }

        if (type == typeof(Uri))
        {
            return new Uri($"https://example.com/{pick}");
        }

        if (type == typeof(IIconElement))
        {
            return new SymbolIcon();
        }

        return type == typeof(System.Windows.Input.ICommand) ? new NothingCommand() : AnotherPart(type);
    }

    /// <summary>Makes a part that a control holds.</summary>
    /// <param name="type">The type of the part.</param>
    /// <returns>The part.</returns>
    /// <exception cref="InvalidOperationException">The test knows no value of the type.</exception>
    internal static object AnotherPart(Type type)
    {
        if (type == typeof(global::Avalonia.Styling.Style))
        {
            return new global::Avalonia.Styling.Style();
        }

        if (type == typeof(FlowDocument))
        {
            return new FlowDocument();
        }

        if (type == typeof(InfoBadge))
        {
            return new InfoBadge();
        }

        if (type == typeof(NavigationView))
        {
            return new NavigationView();
        }

        if (type == typeof(AutoSuggestBox))
        {
            return new AutoSuggestBox();
        }

        if (type == typeof(BreadcrumbBar))
        {
            return new BreadcrumbBar();
        }

        if (type == typeof(TitleBar))
        {
            return new TitleBar();
        }

        return type == typeof(RichTextBox) ? new RichTextBox() : throw new InvalidOperationException($"No value of {type} is known.");
    }

    /// <summary>A command that does nothing.</summary>
    internal sealed class NothingCommand : System.Windows.Input.ICommand
    {
        /// <inheritdoc/>
        public event EventHandler? CanExecuteChanged
        {
            add => _ = value;
            remove => _ = value;
        }

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => true;

        /// <inheritdoc/>
        public void Execute(object? parameter)
        {
            // Nothing is executed.
        }
    }
}
