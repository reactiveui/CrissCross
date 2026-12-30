// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCrossExpander = CrissCross.Reactive.Avalonia.UI.Controls.Expander;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCrossExpander = CrissCross.Avalonia.UI.Controls.Expander;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the styled element construction tests share.</summary>
internal static class StyledElementConstructionFixtures
{
    /// <summary>The number of controls in the lightweight construction catalog.</summary>
    internal const int ControlCount = 14;
}
