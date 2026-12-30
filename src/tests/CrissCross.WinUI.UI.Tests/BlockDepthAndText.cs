// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>How many blocks were built and the text of the innermost one.</summary>
/// <param name="Built">The number of blocks.</param>
/// <param name="Text">The innermost text.</param>
[System.Diagnostics.DebuggerDisplay("BlockDepthAndText: {ToString(),nq}")]
internal readonly record struct BlockDepthAndText(int Built, string Text);
