// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>A question a surface was asked about the view to go back to.</summary>
/// <param name="ViewModel">The view model going back.</param>
/// <param name="Recorded">The view the engine recorded.</param>
[System.Diagnostics.DebuggerDisplay("ViewQuestion: {ViewModel}")]
internal readonly record struct ViewQuestion(IRxObject ViewModel, IViewFor? Recorded);
