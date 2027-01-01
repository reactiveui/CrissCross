// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace CrissCross.ControlRules;

/// <summary>Holds one object for each truth value, because a property system that stores objects would create one on every write.</summary>
internal static class BooleanBoxes
{
    /// <summary>The objects for <see langword="false"/> and <see langword="true"/>, in that order.</summary>
    private static readonly object[] _boxes = [false, true];

    /// <summary>Gets the shared object for a value.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The same object each time for the same value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static object Of(bool value) => _boxes[value ? 1 : 0];
}
