// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace CrissCross.ControlRules;

/// <summary>Holds the group a tree grid header belongs to.</summary>
internal static class TreeGridGroups
{
    /// <summary>Gets the group of a header.</summary>
    /// <param name="group">The group that was set.</param>
    /// <param name="title">The title of the header.</param>
    /// <returns>The set group, or the trimmed title in lower case without one.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string Resolve(string? group, string? title) =>
        group is { Length: > 0 } ? group : title?.Trim().ToLowerInvariant() ?? string.Empty;
}
