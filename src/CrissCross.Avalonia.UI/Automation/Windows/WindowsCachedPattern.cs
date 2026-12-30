// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
namespace CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

/// <summary>A pattern adapter a node has handed out, kept so that the same one is handed out again.</summary>
/// <param name="Source">What the adapter forwards to.</param>
/// <param name="Adapter">The adapter.</param>
internal readonly record struct WindowsCachedPattern(object Source, object Adapter);
