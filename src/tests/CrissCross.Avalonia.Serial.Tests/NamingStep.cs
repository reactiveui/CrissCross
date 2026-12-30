// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Tests;

/// <summary>One thing to do to a window's naming, with the value it uses.</summary>
/// <param name="Step">The step.</param>
/// <param name="Name">The name to use.</param>
/// <param name="Back">The back setting to use.</param>
[System.Diagnostics.DebuggerDisplay("NamingStep: {Step}")]
internal readonly record struct NamingStep(NavigationWindowPropertyTests.Step Step, string? Name, bool? Back);
