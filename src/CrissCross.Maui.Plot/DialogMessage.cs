// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#else
namespace CrissCross.Maui.Plot;
#endif

/// <summary>A message to show the user in a dialog.</summary>
/// <param name="Title">The title.</param>
/// <param name="Message">The text.</param>
[System.Diagnostics.DebuggerDisplay("DialogMessage: {ToString(),nq}")]
internal readonly record struct DialogMessage(string Title, string Message);
