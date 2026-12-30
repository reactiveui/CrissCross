// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>UnloadedDisconnectsTheSources</c> and the tests like it compare: connected and subscribers.</summary>
/// <param name="Connected">The connected.</param>
/// <param name="Subscribers">The subscribers.</param>
[System.Diagnostics.DebuggerDisplay("ConnectedAndSubscribers: {ToString(),nq}")]
internal readonly record struct ConnectedAndSubscribers(int Connected, int Subscribers);
