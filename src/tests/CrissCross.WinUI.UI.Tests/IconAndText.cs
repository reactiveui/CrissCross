// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Whether a button has an icon, and the text it holds.</summary>
/// <param name="HasIcon">Whether an icon is set.</param>
/// <param name="Text">The content.</param>
internal readonly record struct IconAndText(bool HasIcon, string? Text);
