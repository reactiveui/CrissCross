// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>What <c>ReadRestoresCompressedData</c> and the tests like it compare: data and size.</summary>
/// <param name="Data">The data.</param>
/// <param name="Size">The size.</param>
[System.Diagnostics.DebuggerDisplay("DataAndSize: {ToString(),nq}")]
internal readonly record struct DataAndSize(byte[] Data, int Size);
