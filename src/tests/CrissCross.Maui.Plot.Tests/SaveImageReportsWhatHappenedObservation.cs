// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>SaveImageReportsWhatHappened</c> and the tests like it compare: first, second and save image result.</summary>
/// <param name="First">The first.</param>
/// <param name="Second">The second.</param>
/// <param name="SaveImageResult">The save image result.</param>
[System.Diagnostics.DebuggerDisplay("SaveImageReportsWhatHappenedObservation: {ToString(),nq}")]
internal readonly record struct SaveImageReportsWhatHappenedObservation(DialogMessage First, DialogMessage Second, DialogMessage SaveImageResult);
