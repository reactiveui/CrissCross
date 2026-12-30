// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>RequireElementGivesTheElementOrRefuses</c> and the tests like it compare: reference equals result and refused result.</summary>
/// <param name="ReferenceEqualsResult">The reference equals result.</param>
/// <param name="RefusedResult">The refused result.</param>
[System.Diagnostics.DebuggerDisplay("RequireElementGivesTheElementOrRefusesObservation: {ToString(),nq}")]
internal readonly record struct RequireElementGivesTheElementOrRefusesObservation(bool ReferenceEqualsResult, bool RefusedResult);
