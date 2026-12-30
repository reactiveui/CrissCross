// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>A drawn text with a selection inside it.</summary>
/// <param name="Text">The text.</param>
/// <param name="Start">Where the selection starts.</param>
/// <param name="Length">How many characters it covers.</param>
internal readonly record struct SelectionDraw(string Text, int Start, int Length);
