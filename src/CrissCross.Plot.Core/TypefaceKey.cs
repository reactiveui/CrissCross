// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot;

/// <summary>The choices that a cached typeface was made for.</summary>
/// <param name="FontName">The family name.</param>
/// <param name="Weight">The weight.</param>
/// <param name="Slant">The slant.</param>
/// <param name="Spacing">The spacing.</param>
internal readonly record struct TypefaceKey(string FontName, FontWeight Weight, FontSlant Slant, FontSpacing Spacing);
