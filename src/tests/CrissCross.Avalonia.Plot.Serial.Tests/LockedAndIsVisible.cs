// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>AppearanceChangesUnderTheLock</c> and the tests like it compare: locked and is visible.</summary>
/// <param name="Locked">The locked.</param>
/// <param name="IsVisible">The is visible.</param>
[System.Diagnostics.DebuggerDisplay("LockedAndIsVisible: {ToString(),nq}")]
internal readonly record struct LockedAndIsVisible(bool Locked, bool IsVisible);
