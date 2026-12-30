// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>ControlMenuIsTheViewModelsCollection</c> and the tests like it compare: reference equals result and value.</summary>
/// <param name="ReferenceEqualsResult">The reference equals result.</param>
/// <param name="Value">The value.</param>
[System.Diagnostics.DebuggerDisplay("ControlMenuIsTheViewModelsCollectionObservation: {ToString(),nq}")]
internal readonly record struct ControlMenuIsTheViewModelsCollectionObservation(bool ReferenceEqualsResult, int? Value);
