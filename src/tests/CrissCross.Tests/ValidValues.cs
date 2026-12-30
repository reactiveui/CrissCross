// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using CsCheck;

namespace CrissCross.Tests;

/// <summary>Generates values in a valid range. The ends of each range come up often, because that is where mistakes hide.</summary>
internal static class ValidValues
{
    /// <summary>How often a value inside the range is drawn, for each draw of an end.</summary>
    private const int InsideWeight = 4;

    /// <summary>A length that no screen reaches.</summary>
    private const int LongestLength = 10_000;

    /// <summary>A count that is quick to work through.</summary>
    private const int LargestCount = 100;

    /// <summary>A full turn in degrees.</summary>
    private const int FullTurn = 360;

    /// <summary>The largest plain number.</summary>
    private const int LargestNumber = 1_000_000;

    /// <summary>Gets a part of a whole, from zero to one.</summary>
    internal static Gen<double> Fraction { get; } = Between(0D, 1D);

    /// <summary>Gets a width, height, thickness or other length.</summary>
    internal static Gen<double> Length { get; } = Between(0D, LongestLength);

    /// <summary>Gets an angle of up to a full turn either way.</summary>
    internal static Gen<double> Angle { get; } = Between((double)-FullTurn, FullTurn);

    /// <summary>Gets any finite number.</summary>
    internal static Gen<double> Number { get; } = Between((double)-LargestNumber, LargestNumber);

    /// <summary>Gets a count or an index.</summary>
    internal static Gen<int> Count { get; } = Between(0, LargestCount);

    /// <summary>Gets any whole number.</summary>
    internal static Gen<int> Whole { get; } = Gen.Int;

    /// <summary>Gets a new command each time. It can always run, and does nothing.</summary>
    internal static Gen<ICommand> Command { get; } = Gen.Const(static () => (ICommand)new IdleCommand());

    /// <summary>Generates whole numbers in a range, ends included.</summary>
    /// <param name="lowest">The lowest value.</param>
    /// <param name="highest">The highest value.</param>
    /// <returns>The values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Gen<int> Between(int lowest, int highest) =>
        Weighted.Choose(Weighted.Of(1, Gen.OneOf(lowest, highest)), Weighted.Of(InsideWeight, Gen.Int[lowest, highest]));

    /// <summary>Generates numbers in a range, ends included.</summary>
    /// <param name="lowest">The lowest value.</param>
    /// <param name="highest">The highest value.</param>
    /// <returns>The values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Gen<double> Between(double lowest, double highest) =>
        Weighted.Choose(Weighted.Of(1, Gen.OneOf(lowest, highest)), Weighted.Of(InsideWeight, Gen.Double[lowest, highest]));

    /// <summary>A command that does nothing.</summary>
    private sealed class IdleCommand : ICommand
    {
        /// <inheritdoc/>
        public event EventHandler? CanExecuteChanged
        {
            add => _ = value;
            remove => _ = value;
        }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => true;

        /// <inheritdoc/>
        public void Execute(object? parameter) => _ = parameter;
    }
}
