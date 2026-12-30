// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>
/// What <c>BindInitializationAndCursorReplacementOwnRenderLock</c> and the tests like it compare: all locked, initialization notifications, axes initialized,
/// cursor count and remaining series.
/// </summary>
/// <param name="AllLocked">The all locked.</param>
/// <param name="InitializationNotifications">The initialization notifications.</param>
/// <param name="AxesInitialized">The axes initialized.</param>
/// <param name="CursorCount">The cursor count.</param>
/// <param name="RemainingSeries">The remaining series.</param>
[System.Diagnostics.DebuggerDisplay("BindInitializationAndCursorReplacementOwnRenderLockObservation: {ToString(),nq}")]
internal readonly record struct BindInitializationAndCursorReplacementOwnRenderLockObservation(
    bool AllLocked,
    int InitializationNotifications,
    bool AxesInitialized,
    int CursorCount,
    int RemainingSeries);
