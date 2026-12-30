// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>
/// What <c>SettingsCogAndCheckboxOperateNativeEditor</c> and the tests like it compare: text, automation id, description, initial, hidden, restored, opened and
/// closed.
/// </summary>
/// <param name="Text">The text.</param>
/// <param name="AutomationId">The automation id.</param>
/// <param name="Description">The description.</param>
/// <param name="Initial">The initial.</param>
/// <param name="Hidden">The hidden.</param>
/// <param name="Restored">The restored.</param>
/// <param name="Opened">The opened.</param>
/// <param name="Closed">The closed.</param>
[System.Diagnostics.DebuggerDisplay("SettingsCogAndCheckboxOperateNativeEditorObservation: {ToString(),nq}")]
internal readonly record struct SettingsCogAndCheckboxOperateNativeEditorObservation(
    string Text,
    string AutomationId,
    string Description,
    bool Initial,
    bool Hidden,
    bool Restored,
    bool Opened,
    bool Closed);
