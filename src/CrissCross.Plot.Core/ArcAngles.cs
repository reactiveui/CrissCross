// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot;

/// <summary>Where an arc starts and how far it sweeps.</summary>
/// <param name="Start">The start of the arc.</param>
/// <param name="Sweep">The sweep of the arc.</param>
internal readonly record struct ArcAngles(Angle Start, Angle Sweep);
