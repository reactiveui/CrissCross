// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Interop;
#else
namespace CrissCross.WinUI.UI.Interop;
#endif

/// <summary>The progress shown on a taskbar button.</summary>
/// <param name="State">The native state.</param>
/// <param name="Completed">The finished amount.</param>
/// <param name="Total">The whole amount.</param>
internal readonly record struct TaskbarProgress(int State, int Completed, int Total);
