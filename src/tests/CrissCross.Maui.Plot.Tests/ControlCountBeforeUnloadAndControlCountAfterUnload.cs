// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>
/// What <c>SettingsRebuildQueuedBeforeUnloadDoesNotRebuildStaleControls</c> and the tests like it compare: control count before unload and control count after
/// unload.
/// </summary>
/// <param name="ControlCountBeforeUnload">The control count before unload.</param>
/// <param name="ControlCountAfterUnload">The control count after unload.</param>
[System.Diagnostics.DebuggerDisplay("ControlCountBeforeUnloadAndControlCountAfterUnload: {ToString(),nq}")]
internal readonly record struct ControlCountBeforeUnloadAndControlCountAfterUnload(int ControlCountBeforeUnload, int ControlCountAfterUnload);
