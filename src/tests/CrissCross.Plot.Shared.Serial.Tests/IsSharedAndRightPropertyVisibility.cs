// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>What <c>PointSettingsReachEveryLine</c> and the tests like it compare: is shared and right property visibility.</summary>
/// <param name="IsShared">The is shared.</param>
/// <param name="RightPropertyVisibility">The right property visibility.</param>
[System.Diagnostics.DebuggerDisplay("IsSharedAndRightPropertyVisibility: {ToString(),nq}")]
internal readonly record struct IsSharedAndRightPropertyVisibility(bool IsShared, bool RightPropertyVisibility);
