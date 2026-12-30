// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>Sent</c> and the tests like it compare: name and type.</summary>
/// <param name="Name">The name.</param>
/// <param name="Type">The type.</param>
[System.Diagnostics.DebuggerDisplay("NameAndType: {ToString(),nq}")]
internal readonly record struct NameAndType(string Name, PlotType Type);
