// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Where a stepper currently stands.</summary>
/// <param name="Key">The stable key of the current step, or <see langword="null"/> when there are no steps.</param>
/// <param name="Index">The zero-based index of the current step, or -1 when there are no steps.</param>
internal readonly record struct StepPosition(string? Key, int Index);
