// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>
/// What <c>CrossHairAfterTheViewModelIsRemovedDoesNotChangeItsLines</c> and the tests like it compare: while connected and is cross hair visible.
/// </summary>
/// <param name="WhileConnected">The while connected.</param>
/// <param name="IsCrossHairVisible">The is cross hair visible.</param>
[System.Diagnostics.DebuggerDisplay("WhileConnectedAndIsCrossHairVisible: {ToString(),nq}")]
internal readonly record struct WhileConnectedAndIsCrossHairVisible(bool WhileConnected, bool IsCrossHairVisible);
