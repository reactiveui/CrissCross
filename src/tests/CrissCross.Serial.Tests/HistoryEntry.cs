// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>An entry the surface property expects in the history.</summary>
/// <param name="ViewModel">The view model.</param>
/// <param name="View">The view.</param>
[System.Diagnostics.DebuggerDisplay("HistoryEntry: {ViewModel}")]
internal readonly record struct HistoryEntry(RecordingViewModel ViewModel, RecordingView View);
