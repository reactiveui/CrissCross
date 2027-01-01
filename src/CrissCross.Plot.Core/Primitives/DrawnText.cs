// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>A text that was drawn before.</summary>
/// <param name="Text">The text.</param>
/// <param name="Glyphs">Its glyphs in place, or <see langword="null"/> when the text has none.</param>
internal sealed record DrawnText(string Text, SKTextBlob? Glyphs);
