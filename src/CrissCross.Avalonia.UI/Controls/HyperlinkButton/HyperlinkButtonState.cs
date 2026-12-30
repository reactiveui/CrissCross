// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>How a hyperlink button opens addresses.</summary>
/// <param name="Launch">What opens the address.</param>
internal readonly record struct HyperlinkButtonState(Func<ProcessStartInfo, Process?> Launch);
