// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>A piece of text and its size in one direction.</summary>
/// <param name="Text">The text.</param>
/// <param name="Extent">The height or width, in pixels.</param>
internal readonly record struct TextExtent(string Text, float Extent);
