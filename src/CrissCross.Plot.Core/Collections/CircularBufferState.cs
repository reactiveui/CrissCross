// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Collections;

/// <summary>Where the items of a ring are.</summary>
/// <param name="Start">The place of the oldest item.</param>
/// <param name="End">The place the next item goes.</param>
internal readonly record struct CircularBufferState(int Start, int End);
