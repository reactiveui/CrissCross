// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.Maui.Controls;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Maui;
#else
using CrissCross.Maui;
#endif

using static CrissCross.Maui.Tests.NavigationShellDoubles;

namespace CrissCross.Maui.Tests;

/// <summary>Property tests for the public members of the MAUI navigation shell and the decisions behind them.</summary>
public sealed partial class NavigationShellPropertyTests
{
    /// <summary>The number of entries in a two entry history.</summary>
    private const int TwoEntries = 2;

    /// <summary>Generates a shell name suffix.</summary>
    private static readonly Gen<string> _text = Gen.String[Gen.Char.AlphaNumeric, 0, 12];
}
