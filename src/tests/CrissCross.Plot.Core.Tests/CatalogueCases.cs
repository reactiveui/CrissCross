// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the lists, records and helpers that plots keep.</summary>
internal static class CatalogueCases
{
    /// <summary>The largest generated number.</summary>
    internal const int Most = 30;

    /// <summary>The largest rounding error allowed.</summary>
    internal const double Tolerance = 1e-6;

    /// <summary>Makes four positions.</summary>
    internal static readonly Gen<Drawn<int, int, int, int>> Numbers = Gen.Select(Gen.Int[1, Most], Gen.Int[1, Most], Gen.Int[1, Most], Gen.Int[1, Most], Drawn.Of);

    /// <summary>Gets whether two numbers are the same.</summary>
    /// <param name="actual">The number found.</param>
    /// <param name="expected">The number wanted.</param>
    /// <returns>Whether they agree.</returns>
    internal static bool Near(double actual, double expected) => Math.Abs(actual - expected) < Tolerance;

    /// <summary>A menu that only remembers what it is told.</summary>
    internal sealed class RecordingMenu : IPlotMenu
    {
        /// <summary>Gets the entries.</summary>
        public List<ContextMenuItem> ContextMenuItems { get; } = [];

        /// <summary>Restores the entries.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Reset() => ContextMenuItems.Clear();

        /// <summary>Removes the entries.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Clear() => Reset();

        /// <summary>Adds an entry.</summary>
        /// <param name="label">The words.</param>
        /// <param name="action">What it does.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Add(string label, Action<Plot> action) => ContextMenuItems.Add(new() { Label = label, OnInvoke = action });

        /// <summary>Adds a dividing line.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void AddSeparator() => ContextMenuItems.Add(new() { IsSeparator = true });

        /// <summary>Shows nothing, as there is no screen.</summary>
        /// <param name="pixel">Where to show.</param>
        public void ShowContextMenu(Pixel pixel)
        {
        }
    }
}
