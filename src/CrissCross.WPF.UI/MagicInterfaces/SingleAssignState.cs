// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using System.Threading;
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>The values that change after start up.</summary>
/// <typeparam name="T">The type of the value.</typeparam>
/// <param name="Value">The assigned value, or the default until one is assigned.</param>
internal readonly record struct SingleAssignState<T>(T? Value);
