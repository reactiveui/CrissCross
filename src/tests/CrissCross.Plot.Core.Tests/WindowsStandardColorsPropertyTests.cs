// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using WindowsStandardColors = CrissCross.Plot.NamedColors.WindowsStandardColors;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Compares the Windows Standard colors with the published scheme.</summary>
public sealed partial class WindowsStandardColorsPropertyTests
{
    /// <summary>Checks every color has its published value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task WindowsStandardColors_MatchTheScheme() =>
        NamedColorCheck.Matches("WindowsStandardColors", Members(), NamedColorCheck.ReadScheme(NamedColorCheck.Standard));

    /// <summary>Checks the table lists every color, each of them solid.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task GetAllColors_ListsEveryMember() => NamedColorCheck.Lists(Members(), new WindowsStandardColors().GetAllColors());
}
