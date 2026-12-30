// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>What <c>StreamOnlyReadsForward</c> and the tests like it compare: can read, can seek and can write.</summary>
/// <param name="CanRead">The can read.</param>
/// <param name="CanSeek">The can seek.</param>
/// <param name="CanWrite">The can write.</param>
[System.Diagnostics.DebuggerDisplay("CanReadCanSeekAndCanWrite: {ToString(),nq}")]
internal readonly record struct CanReadCanSeekAndCanWrite(bool CanRead, bool CanSeek, bool CanWrite);
