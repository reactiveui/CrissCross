// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>
/// What <c>CommandsSelectHistoricStudiesAndLiveSources</c> and the tests like it compare: historic, study count, live count and restored count.
/// </summary>
/// <param name="Historic">The historic.</param>
/// <param name="StudyCount">The study count.</param>
/// <param name="LiveCount">The live count.</param>
/// <param name="RestoredCount">The restored count.</param>
[System.Diagnostics.DebuggerDisplay("CommandsSelectHistoricStudiesAndLiveSourcesObservation: {ToString(),nq}")]
internal readonly record struct CommandsSelectHistoricStudiesAndLiveSourcesObservation(bool Historic, int StudyCount, int LiveCount, int RestoredCount);
