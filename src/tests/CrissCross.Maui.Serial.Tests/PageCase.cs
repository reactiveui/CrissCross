// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Maui.Tests.NavigationShellDoubles;

namespace CrissCross.Maui.Tests;

/// <summary>A kind of page and whether showing it is animated.</summary>
/// <param name="Create">Makes the page.</param>
/// <param name="Animated">Whether showing it is animated.</param>
[System.Diagnostics.DebuggerDisplay("PageCase: {Animated}")]
internal readonly record struct PageCase(Func<TestPage> Create, bool Animated);
