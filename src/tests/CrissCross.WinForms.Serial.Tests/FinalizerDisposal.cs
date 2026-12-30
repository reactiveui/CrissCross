// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinForms.Tests;
#else
namespace CrissCross.WinForms.Tests;
#endif

/// <summary>The state of a frame around the disposal of its form.</summary>
/// <param name="KeptByFinalizerPath">Whether releasing unmanaged resources alone kept the frame.</param>
/// <param name="IsDisposed">Whether disposal released the frame.</param>
[System.Diagnostics.DebuggerDisplay("FinalizerDisposal: {KeptByFinalizerPath}")]
internal readonly record struct FinalizerDisposal(bool KeptByFinalizerPath, bool IsDisposed);
