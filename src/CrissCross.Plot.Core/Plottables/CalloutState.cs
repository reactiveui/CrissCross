// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Plottables;

/// <summary>Where a callout was last drawn.</summary>
/// <param name="TextPixel">The place of the text.</param>
/// <param name="TipPixel">The place of the tip.</param>
internal readonly record struct CalloutState(Pixel TextPixel, Pixel TipPixel);
