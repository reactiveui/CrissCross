// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Interop;
#else
namespace CrissCross.WPF.UI.Interop;
#endif

/// <summary>A progress state and amounts that the taskbar can show.</summary>
/// <param name="Flag">The display state.</param>
/// <param name="Completed">The amount completed.</param>
/// <param name="Total">The whole amount.</param>
internal readonly record struct BoundedProgress(ShObjIdl.ProgressFlag Flag, int Completed, int Total);
