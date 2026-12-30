// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using Microsoft.UI.Xaml.Media.Animation;

namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
using Microsoft.UI.Xaml.Media.Animation;

namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
using System.Windows.Media.Animation;

namespace CrissCross.Reactive.WPF.UI.Controls;
#else
using System.Windows.Media.Animation;

namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>What an animator plays for.</summary>
/// <param name="Owner">The object events report as their sender, or <see langword="null"/> for the animator.</param>
/// <param name="Source">Gets what is being animated.</param>
/// <param name="Repeat">Gets the repeat behavior that was asked for.</param>
[DebuggerDisplay("AnimatorHost: {Owner}")]
internal readonly record struct AnimatorHost(object? Owner, Func<object> Source, Func<RepeatBehavior> Repeat);
