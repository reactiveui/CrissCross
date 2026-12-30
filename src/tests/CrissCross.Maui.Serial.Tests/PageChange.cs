// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Tests;

/// <summary>A change to the pages of a shell, with the number it uses.</summary>
/// <param name="Step">The change.</param>
/// <param name="Value">The history limit, or which view to show again.</param>
[System.Diagnostics.DebuggerDisplay("PageChange: {Step} {Value}")]
internal readonly record struct PageChange(NavigationShellPropertyTests.PageStep Step, int Value);
