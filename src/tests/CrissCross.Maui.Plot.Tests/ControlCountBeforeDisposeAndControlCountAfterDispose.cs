// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>
/// What <c>SettingsRebuildQueuedBeforeDisposeDoesNotRebuildStaleControls</c> and the tests like it compare: control count before dispose and control count
/// after dispose.
/// </summary>
/// <param name="ControlCountBeforeDispose">The control count before dispose.</param>
/// <param name="ControlCountAfterDispose">The control count after dispose.</param>
[System.Diagnostics.DebuggerDisplay("ControlCountBeforeDisposeAndControlCountAfterDispose: {ToString(),nq}")]
internal readonly record struct ControlCountBeforeDisposeAndControlCountAfterDispose(int ControlCountBeforeDispose, int ControlCountAfterDispose);
