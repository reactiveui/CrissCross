// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>ViewModelCanBeReplaced</c> and the tests like it compare: followed, ignored old, choices matches, posted and untouched.</summary>
/// <param name="Followed">The followed.</param>
/// <param name="IgnoredOld">The ignored old.</param>
/// <param name="ChoicesMatches">The choices matches.</param>
/// <param name="Posted">The posted.</param>
/// <param name="Untouched">The untouched.</param>
[System.Diagnostics.DebuggerDisplay("ViewModelCanBeReplacedObservation: {ToString(),nq}")]
internal readonly record struct ViewModelCanBeReplacedObservation(bool Followed, bool IgnoredOld, bool ChoicesMatches, bool Posted, bool Untouched);
