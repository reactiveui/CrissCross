// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot;

/// <summary>What a label style knows from its last drawing.</summary>
/// <param name="LastRenderPixelRect">The area the label was drawn in.</param>
/// <param name="Texts">The texts it drew, or <see langword="null"/> before the first.</param>
internal readonly record struct LabelStyleState(PixelRect LastRenderPixelRect, DrawnTexts? Texts = null);
