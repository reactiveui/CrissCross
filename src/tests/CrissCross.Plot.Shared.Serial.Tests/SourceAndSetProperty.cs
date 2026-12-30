// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>What <c>Assign</c> and the tests like it compare: source and set property.</summary>
/// <param name="Source">The source.</param>
/// <param name="SetProperty">The set property.</param>
[System.Diagnostics.DebuggerDisplay("SourceAndSetProperty: {ToString(),nq}")]
internal readonly record struct SourceAndSetProperty(object Source, Action SetProperty);
