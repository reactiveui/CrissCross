// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules;

/// <summary>What choosing a date range preset gives.</summary>
/// <param name="Preset">The preset.</param>
/// <param name="DisplayName">The name of the preset.</param>
/// <param name="Range">The range.</param>
internal readonly record struct DateRangeChoice(DateTimeRangePreset Preset, string DisplayName, DateTimeRange Range);
