// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using System.Threading;
namespace CrissCross.Reactive.WPF.UI.Designer;
#else
namespace CrissCross.WPF.UI.Designer;
#endif

/// <summary>The values that change after start up.</summary>
/// <param name="IsInDesignMode">Whether WPF reports design mode.</param>
internal sealed record DesignerHelperState(bool IsInDesignMode);
