// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>The content of an item and its page tag.</summary>
/// <param name="Content">The letters of the content.</param>
/// <param name="Tag">The letters of the tag.</param>
[System.Diagnostics.DebuggerDisplay("ContentAndTag: {ToString(),nq}")]
internal readonly record struct ContentAndTag(char[] Content, char[] Tag);
