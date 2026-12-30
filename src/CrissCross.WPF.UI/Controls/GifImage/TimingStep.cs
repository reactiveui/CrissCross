// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Where playback is after moving on by one frame.</summary>
/// <param name="State">The playback position.</param>
/// <param name="Completed">Whether this step reached the playback limit.</param>
internal readonly record struct TimingStep(TimingState State, bool Completed);
