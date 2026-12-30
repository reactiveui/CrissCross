// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Interactivity.UserActionResponses;

/// <summary>The handles under the pointer and being dragged.</summary>
/// <param name="Hovered">The handle under the pointer.</param>
/// <param name="Interacting">The handle being dragged.</param>
/// <param name="InteractingPlot">The plot of the dragged handle.</param>
internal readonly record struct HandleState(InteractiveHandle? Hovered, InteractiveHandle? Interacting, Plot? InteractingPlot);
