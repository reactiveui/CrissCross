// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot;

/// <summary>Whether an image has been released.</summary>
/// <param name="IsDisposed">Whether it has.</param>
internal readonly record struct ImageState(bool IsDisposed);
