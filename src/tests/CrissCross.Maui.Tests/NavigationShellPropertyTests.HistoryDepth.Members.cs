// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.Maui.Controls;

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Maui;
#else
using CrissCross.Maui;
#endif

using static CrissCross.Maui.Tests.NavigationShellDoubles;

namespace CrissCross.Maui.Tests;

/// <summary>Checks that the platform stack keeps to a limited history.</summary>
public sealed partial class NavigationShellPropertyTests
{
    /// <summary>The most moves in one run.</summary>
    private const int MostMoves = 16;

    /// <summary>The largest history limit tried.</summary>
    private const int LargestDepth = 4;

    /// <summary>The extra weight given to moving forward.</summary>
    private const int ForwardWeight = 10;

    /// <summary>A way of moving through a shell.</summary>
    internal enum Move
    {
        /// <summary>Show a new view.</summary>
        Forward = 0,

        /// <summary>Go back.</summary>
        Back = 1,

        /// <summary>Show a new view and forget the history.</summary>
        Reset = 2,

        /// <summary>Change the history limit.</summary>
        Limit = 3,
    }

    /// <summary>Generates moves, mostly forward.</summary>
    /// <returns>The generator.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static Gen<PageMove[]> Moves() =>
        Gen.Select(
            Weighted.Choose(Weighted.Of(ForwardWeight, Gen.Const(Move.Forward)), Weighted.Of(MostMoves, Gen.Enum<Move>())),
            Gen.Int[0, LargestDepth],
            static (kind, value) => new PageMove(kind, value)).Array[1, MostMoves];

    /// <summary>Gets the number of entries a history limit keeps.</summary>
    /// <param name="limit">The limit.</param>
    /// <returns>The number of entries.</returns>
    private static int Kept(int limit) => limit <= 0 ? int.MaxValue : Math.Max(TwoEntries, limit);
}
