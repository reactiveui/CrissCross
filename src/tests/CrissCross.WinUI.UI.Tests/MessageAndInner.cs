// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>A message and an inner exception.</summary>
/// <param name="Message">The message.</param>
/// <param name="Inner">The inner exception.</param>
[System.Diagnostics.DebuggerDisplay("MessageAndInner: {ToString(),nq}")]
internal readonly record struct MessageAndInner(string Message, Exception Inner);
