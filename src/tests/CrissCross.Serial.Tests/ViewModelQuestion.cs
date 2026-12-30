// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>A question a surface was asked about the view model to go back to.</summary>
/// <param name="Type">The view model type.</param>
/// <param name="Recorded">The view model the engine recorded.</param>
[System.Diagnostics.DebuggerDisplay("ViewModelQuestion: {Type}")]
internal readonly record struct ViewModelQuestion(Type? Type, IRxObject? Recorded);
