// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Maui.Controls;

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Maui;
#else
using CrissCross.Maui;
#endif

using static CrissCross.Maui.Tests.NavigationShellDoubles;

namespace CrissCross.Maui.Tests;

/// <summary>Exercises the registration, state, history and disposal of the MAUI navigation shell.</summary>
public sealed partial class NavigationShellTests
{
    /// <summary>The number of entries in a two entry history.</summary>
    private const int TwoEntries = 2;
}
