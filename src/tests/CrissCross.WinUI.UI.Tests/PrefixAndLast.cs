// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>What <c>Encode</c> and the tests like it compare: prefix and last.</summary>
/// <param name="Prefix">The prefix.</param>
/// <param name="Last">The last.</param>
[System.Diagnostics.DebuggerDisplay("PrefixAndLast: {ToString(),nq}")]
internal readonly record struct PrefixAndLast(int Prefix, byte Last);
