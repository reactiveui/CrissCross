// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>What <c>EvaluateAgreesWithTheCalculation</c> and the tests like it compare: text and value.</summary>
/// <param name="Text">The text.</param>
/// <param name="Value">The value.</param>
[System.Diagnostics.DebuggerDisplay("TextAndValue: {ToString(),nq}")]
internal readonly record struct TextAndValue(string Text, double Value);
