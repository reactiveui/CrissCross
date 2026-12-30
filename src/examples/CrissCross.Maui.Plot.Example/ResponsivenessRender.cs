// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Example;

/// <summary>What the native plot last drew.</summary>
/// <param name="Render">The data rectangle and axis limits, as text.</param>
/// <param name="HasRender">Whether the drawn area has a size.</param>
internal readonly record struct ResponsivenessRender(string Render, bool HasRender);
