// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using WindowsVistaColors = CrissCross.Plot.NamedColors.WindowsVistaColors;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Compares the Windows Vista colors with the published scheme.</summary>
public sealed partial class WindowsVistaColorsPropertyTests
{
    /// <summary>Checks every color has its published value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task WindowsVistaColors_MatchTheScheme() =>
        NamedColorCheck.Matches("WindowsVistaColors", Members(), NamedColorCheck.ReadScheme(NamedColorCheck.Vista));

    /// <summary>Checks the table lists every color, each of them solid.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task GetAllColors_ListsEveryMember() => NamedColorCheck.Lists(Members(), new WindowsVistaColors().GetAllColors());
}
