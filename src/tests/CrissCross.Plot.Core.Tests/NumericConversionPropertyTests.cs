// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Numerics;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="NumericConversion"/> against the conversions and operators of .NET.</summary>
public sealed partial class NumericConversionPropertyTests
{
    /// <summary>The largest whole number every numeric type can hold.</summary>
    private const int Small = 100;

    /// <summary>The largest number of values in a list.</summary>
    private const int MaximumLength = 8;

    /// <summary>The earliest year a plot can show.</summary>
    private const int FirstYear = 100;

    /// <summary>The latest year a plot can show.</summary>
    private const int LastYear = 9999;

    /// <summary>Checks every numeric type converts to a double and back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EveryNumberType_GoesToDoubleAndBack()
    {
        var checks = PropertyCheck.Holds(Gen.Int[0, Small].Array[0, MaximumLength], static values =>
            Converts<double>(values) && Converts<float>(values) && Converts<int>(values) && Converts<uint>(values)
            && Converts<long>(values) && Converts<ulong>(values) && Converts<short>(values) && Converts<ushort>(values)
            && Converts<decimal>(values) && Converts<byte>(values) && Converts<sbyte>(values));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks arithmetic on optional decimals gives nothing when either side is nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OptionalDecimals_AddMultiplyAndSubtract()
    {
        var value = Gen.Select(Gen.Int[-Small, Small], Gen.Bool, Drawn.Of).Select(static input => input.Second ? (decimal?)input.First : null);
        var checks = PropertyCheck.Holds(Gen.Select(value, value, Drawn.Of), static input =>
        {
            var (first, second) = input;
            var both = first.HasValue && second.HasValue;
            return OutFunctions.Add<decimal?>()(first, second) == (both ? first!.Value + second!.Value : null)
                && OutFunctions.Mult<decimal?>()(first, second) == (both ? first!.Value * second!.Value : null)
                && OutFunctions.Subtract<decimal?>()(first, second) == (both ? first!.Value - second!.Value : null);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the built-in functions wrap around on overflow, over the whole range of each type.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BuiltInFunctions_WrapAroundLikeTheOperators()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Long, Gen.Long, Drawn.Of), static input =>
        {
            var (first, second) = input;
            return Wraps<long>(first, second) && Wraps<short>(first, second) && Wraps<ushort>(first, second)
                && Wraps<uint>(first, second) && Wraps<ulong>(first, second)
                && Wraps<Half>(first % Small, second % Small)
                && OutFunctions.LessThanOrEqual<sbyte>()(unchecked((sbyte)first), unchecked((sbyte)second))
                    == (unchecked((sbyte)first) <= unchecked((sbyte)second));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the operator methods, which compile nothing, against the operators of the type.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OperatorMethods_AreTheOperators()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Long, Gen.Long, Drawn.Of), static input =>
        {
            var (a, b) = input;
            var c = unchecked((sbyte)a);
            var d = unchecked((sbyte)b);
            return NumericConversion.AddValues(a, b) == unchecked(a + b)
                && NumericConversion.MultiplyValues(a, b) == unchecked(a * b)
                && NumericConversion.SubtractValues(a, b) == unchecked(a - b)
                && NumericConversion.IsLessThanOrEqual(a, b) == (a <= b)
                && NumericConversion.AddValues(c, d) == unchecked((sbyte)(c + d))
                && NumericConversion.MultiplyValues(c, d) == unchecked((sbyte)(c * d))
                && NumericConversion.SubtractValues(c, d) == unchecked((sbyte)(c - d));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a type of a user's own is refused, because its operators are not looked up at run time.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OwnOperators_AreNotLookedUp()
    {
        await Assert.That(static () => OutFunctions.Add<Amount>()).Throws<InvalidOperationException>();
        await Assert.That(static () => OutFunctions.Mult<Amount>()).Throws<InvalidOperationException>();
        await Assert.That(static () => OutFunctions.Subtract<Amount>()).Throws<InvalidOperationException>();
        await Assert.That(static () => OutFunctions.LessThanOrEqual<Amount>()).Throws<InvalidOperationException>();
    }

    /// <summary>Checks the types with no operator in an expression are still refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TypesWithoutAnOperator_AreRefused()
    {
        await Assert.That(OutFunctions.Add<sbyte>).Throws<InvalidOperationException>();
        await Assert.That(OutFunctions.Mult<sbyte>).Throws<InvalidOperationException>();
        await Assert.That(OutFunctions.Subtract<sbyte>).Throws<InvalidOperationException>();
        await Assert.That(OutFunctions.Add<nint>).Throws<InvalidOperationException>();
        await Assert.That(OutFunctions.Mult<nint>).Throws<InvalidOperationException>();
        await Assert.That(OutFunctions.Subtract<nint>).Throws<InvalidOperationException>();
        await Assert.That(OutFunctions.LessThanOrEqual<nint>).Throws<InvalidOperationException>();
    }

    /// <summary>Checks dates convert as OLE Automation dates, held within the years a plot can show.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dates_AreAutomationDates()
    {
        var checks = PropertyCheck.Holds(Gen.DateTime, static date =>
        {
            var expected = date.Year < FirstYear ? Start(FirstYear).ToOADate() : date.ToOADate();
            var value = date;
            var number = NumericConversion.GenericToDouble(ref value);
            return Exactly.Same(number, expected)
                && Exactly.Same(NumericConversion.ToNumber(date), expected)
                && NumericConversion.ToDateTime(number).DateTime == DateTime.FromOADate(number)
                && OutFunctions.Typed<DateTime>(number) == DateTime.FromOADate(number);
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(NumericConversion.ToDateTime(double.NegativeInfinity).DateTime).IsEqualTo(Start(FirstYear));
        await Assert.That(NumericConversion.ToDateTime(double.PositiveInfinity).DateTime).IsEqualTo(Start(LastYear));
    }

    /// <summary>Checks other types convert through <see cref="Convert"/>.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task OtherTypes_ConvertThroughConvert()
    {
        var checks = PropertyCheck.Holds(Gen.Int[0, Small], static number =>
        {
            var text = number.ToString(CultureInfo.CurrentCulture);
            return Exactly.Same(NumericConversion.GenericToDouble(ref text), number)
                && NumericConversion.DoubleToGeneric<string>(number) == text;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks pairs of values become points in order, and unequal lists are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Pairs_BecomePoints()
    {
        var values = Gen.Int[0, Small].Array[0, MaximumLength];

        var checks = PropertyCheck.Holds(Gen.Select(values, values, Drawn.Of), static input =>
        {
            var (xs, ys) = input;
            if (xs.Length != ys.Length)
            {
                return IsRefused(xs, ys);
            }

            var points = NumericConversion.GenericToCoordinates((IEnumerable<int>)xs, ys);
            var doubles = NumericConversion.GenericToDoubleArray((IEnumerable<int>)xs);
            var matches = points.Length == xs.Length && doubles.Length == xs.Length;
            for (var i = 0; matches && i < points.Length; i++)
            {
                matches = points[i] == new Coordinates(xs[i], ys[i]) && Exactly.Same(doubles[i], xs[i]);
            }

            return matches;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the functions made for each type agree with the operators of that type.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Functions_MatchTheOperators()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, Small], Gen.Int[0, Small], Drawn.Of), static input =>
        {
            var (a, b) = input;
            return Agrees<double>(a, b) && Agrees<float>(a, b) && Agrees<int>(a, b) && Agrees<decimal>(a, b)
                && Agrees<long>(a, b) && AgreesOnBytes((byte)a, (byte)b) && AgreesOnNullable(a, b);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks each way to limit a value agrees with <see cref="Math"/>.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Clamp_KeepsValuesInRange()
    {
        var number = Gen.Int[0, Small];
        var checks = PropertyCheck.Holds(Gen.Select(number, number, number, Drawn.Of), static input =>
        {
            var (value, first, second) = input;
            var low = Math.Min(first, second);
            var high = Math.Max(first, second);
            return ClampsSmall(value, low, high) && ClampsLarge(value, low, high);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks which numbers are finite, and the next number up and down.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Neighbours_AreTheClosestNumbers()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Double.Special, Gen.Float.Special, Drawn.Of), static input =>
        {
            var (value, single) = input;
            if (NumericConversion.IsReal(value) != double.IsFinite(value) || NumericConversion.IsReal(single) != float.IsFinite(single)
                || NumericConversion.AreReal(value, 0) != double.IsFinite(value) || NumericConversion.AreReal(0, value) != double.IsFinite(value))
            {
                return false;
            }

            return !double.IsFinite(value) || Math.Abs(value) >= double.MaxValue
                || (Exactly.Same(NumericConversion.IncrementLargeDouble(value), Math.BitIncrement(value))
                    && Exactly.Same(NumericConversion.DecrementLargeDouble(value), Math.BitDecrement(value)));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the byte arithmetic agrees with whole numbers and generic values convert to numbers.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NumericConversion_AgreesWithArithmetic()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Byte, Gen.Byte, Drawn.Of), static input =>
        {
            var (a, b) = input;
            int[] values = [a, b];
            int across = a;
            int up = b;
            var point = NumericConversion.GenericToCoordinates(ref across, ref up);
            NumericConversion.DoubleToGeneric(a, out int whole);
            return NumericConversion.AddBytes(a, b) == (byte)(a + b) && NumericConversion.Multiply(a, b) == (byte)(a * b)
                && NumericConversion.SubtractBytes(a, b) == (byte)(a - b) && NumericConversion.LessThanOrEqualBytes(a, b) == (a <= b)
                && Math.Abs(NumericConversion.GenericToDouble(values, 1) - b) < SharedUtilityMemberCases.Tolerance
                && Math.Abs(point.X - a) < SharedUtilityMemberCases.Tolerance && Math.Abs(point.Y - b) < SharedUtilityMemberCases.Tolerance && whole == a;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Gets the first day of a year.</summary>
    /// <param name="year">The year.</param>
    /// <returns>The day.</returns>
    private static DateTime Start(int year) => new(year, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);

    /// <summary>Checks lists of different lengths cannot be paired.</summary>
    /// <param name="xs">The first list.</param>
    /// <param name="ys">The second list.</param>
    /// <returns>Whether they were refused.</returns>
    private static bool IsRefused(int[] xs, int[] ys)
    {
        try
        {
            return NumericConversion.GenericToCoordinates((IEnumerable<int>)xs, ys) is null;
        }
        catch (ArgumentException)
        {
            return true;
        }
    }

    /// <summary>Checks a list of whole numbers converts to a type and back to the same doubles.</summary>
    /// <typeparam name="T">The number type.</typeparam>
    /// <param name="values">The values.</param>
    /// <returns>Whether every way of converting agrees.</returns>
    private static bool Converts<T>(int[] values)
        where T : INumber<T>
    {
        var doubles = Array.ConvertAll(values, static value => (double)value);
        var typed = new T[doubles.Length];
        var copied = new T[doubles.Length];
        doubles.ConvertTo(typed);
        doubles.ConvertTo(copied);
        var back = NumericConversion.GenericToDoubleArray(typed);
        var read = NumericConversion.GenericToDoubleArray((IEnumerable<T>)typed);
        var matches = typed.Length == values.Length && copied.Length == values.Length;
        for (var i = 0; matches && i < values.Length; i++)
        {
            var expected = T.CreateChecked(values[i]);
            matches = typed[i] == expected && copied[i] == expected && NumericConversion.DoubleToGeneric<T>(doubles[i]) == expected
                && Exactly.Same(back[i], doubles[i]) && Exactly.Same(read[i], doubles[i])
                && Exactly.Same(NumericConversion.GenericToDouble((IReadOnlyList<T>)typed, i), doubles[i]);
        }

        return matches;
    }

    /// <summary>Checks the four made functions of a type on values cut down to it.</summary>
    /// <typeparam name="T">The number type.</typeparam>
    /// <param name="first">The first value.</param>
    /// <param name="second">The second value.</param>
    /// <returns>Whether they match the operators.</returns>
    private static bool Wraps<T>(long first, long second)
        where T : INumber<T>
    {
        var a = T.CreateTruncating(first);
        var b = T.CreateTruncating(second);
        return OutFunctions.Add<T>()(a, b) == unchecked(a + b)
            && OutFunctions.Mult<T>()(a, b) == unchecked(a * b)
            && OutFunctions.Subtract<T>()(a, b) == unchecked(a - b)
            && OutFunctions.LessThanOrEqual<T>()(a, b) == (a <= b);
    }

    /// <summary>Checks the four made functions of a type.</summary>
    /// <typeparam name="T">The number type.</typeparam>
    /// <param name="first">The first value.</param>
    /// <param name="second">The second value.</param>
    /// <returns>Whether they match the operators.</returns>
    private static bool Agrees<T>(int first, int second)
        where T : INumber<T>
    {
        var a = T.CreateChecked(first);
        var b = T.CreateChecked(second);
        return OutFunctions.Add<T>()(a, b) == a + b
            && OutFunctions.Mult<T>()(a, b) == a * b
            && OutFunctions.Subtract<T>()(a, b) == a - b
            && OutFunctions.LessThanOrEqual<T>()(a, b) == (a <= b);
    }

    /// <summary>Checks the byte functions, which wrap around.</summary>
    /// <param name="a">The first value.</param>
    /// <param name="b">The second value.</param>
    /// <returns>Whether they match.</returns>
    private static bool AgreesOnBytes(byte a, byte b) =>
        OutFunctions.Add<byte>()(a, b) == unchecked((byte)(a + b))
        && OutFunctions.Mult<byte>()(a, b) == unchecked((byte)(a * b))
        && OutFunctions.Subtract<byte>()(a, b) == unchecked((byte)(a - b))
        && OutFunctions.LessThanOrEqual<byte>()(a, b) == (a <= b);

    /// <summary>Checks the functions for decimals that may be missing.</summary>
    /// <param name="a">The first value.</param>
    /// <param name="b">The second value.</param>
    /// <returns>Whether they match.</returns>
    private static bool AgreesOnNullable(decimal? a, decimal? b) =>
        OutFunctions.Add<decimal?>()(a, b) == a + b
        && OutFunctions.Mult<decimal?>()(a, b) == a * b
        && OutFunctions.Subtract<decimal?>()(a, b) == a - b
        && OutFunctions.LessThanOrEqual<decimal?>()(a, b) == (a <= b);

    /// <summary>Checks the limits of the types up to 32 bits.</summary>
    /// <param name="value">The value.</param>
    /// <param name="low">The lowest value allowed.</param>
    /// <param name="high">The highest value allowed.</param>
    /// <returns>Whether they match.</returns>
    private static bool ClampsSmall(int value, int low, int high)
    {
        var expected = Math.Clamp(value, low, high);
        return NumericConversion.Clamp((sbyte)value, (sbyte)low, (sbyte)high) == expected
            && NumericConversion.Clamp((byte)value, (byte)low, (byte)high) == expected
            && NumericConversion.Clamp((short)value, (short)low, (short)high) == expected
            && NumericConversion.Clamp((ushort)value, (ushort)low, (ushort)high) == expected
            && NumericConversion.Clamp(value, low, high) == expected
            && NumericConversion.Clamp((uint)value, (uint)low, (uint)high) == (uint)expected;
    }

    /// <summary>Checks the limits of the larger types and anything that can be compared.</summary>
    /// <param name="value">The value.</param>
    /// <param name="low">The lowest value allowed.</param>
    /// <param name="high">The highest value allowed.</param>
    /// <returns>Whether they match.</returns>
    private static bool ClampsLarge(int value, int low, int high)
    {
        var expected = Math.Clamp(value, low, high);
        return NumericConversion.Clamp((long)value, low, high) == expected
            && NumericConversion.Clamp((ulong)value, (ulong)low, (ulong)high) == (ulong)expected
            && Exactly.Same(NumericConversion.Clamp((float)value, low, high), expected)
            && Exactly.Same(NumericConversion.Clamp((double)value, low, high), expected)
            && NumericConversion.Clamp((decimal)value, low, high) == expected
            && NumericConversion.Clamp<IComparable>(value, low, high).Equals(expected);
    }

    /// <summary>A number with operators of its own.</summary>
    /// <param name="Value">The number.</param>
    private readonly record struct Amount(int Value) : IComparable<Amount>
    {
        public static bool operator <(Amount left, Amount right) => left.Value < right.Value;

        public static bool operator >(Amount left, Amount right) => left.Value > right.Value;

        public static Amount operator +(Amount left, Amount right) => new(unchecked(left.Value + right.Value));

        public static Amount operator *(Amount left, Amount right) => new(unchecked(left.Value * right.Value));

        public static Amount operator -(Amount left, Amount right) => new(unchecked(left.Value - right.Value));

        public static bool operator <=(Amount left, Amount right) => left.Value <= right.Value;

        public static bool operator >=(Amount left, Amount right) => left.Value >= right.Value;

        /// <summary>Compares the numbers.</summary>
        /// <param name="other">The other number.</param>
        /// <returns>The order of the two.</returns>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public int CompareTo(Amount other) => Value.CompareTo(other.Value);
    }
}
