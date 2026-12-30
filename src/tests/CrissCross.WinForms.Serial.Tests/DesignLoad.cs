// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinForms.Tests;
#else
namespace CrissCross.WinForms.Tests;
#endif

/// <summary>What loading a form in the designer left behind.</summary>
/// <param name="Held">Whether the form holds its frame.</param>
/// <param name="Frame">The host name of the frame.</param>
[System.Diagnostics.DebuggerDisplay("DesignLoad: {Held}")]
internal readonly record struct DesignLoad(bool Held, string Frame);
