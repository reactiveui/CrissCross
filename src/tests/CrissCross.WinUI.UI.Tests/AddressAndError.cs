// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>An address and the error it met.</summary>
/// <param name="Address">The address.</param>
/// <param name="Error">The error.</param>
[System.Diagnostics.DebuggerDisplay("AddressAndError: {ToString(),nq}")]
internal readonly record struct AddressAndError(Uri Address, Exception Error);
