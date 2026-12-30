// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.Plot;
#else
namespace CrissCross.WinUI.Plot;
#endif

/// <summary>An event handler and the object it was added to, kept together so it can be taken off again without a closure.</summary>
/// <typeparam name="TSource">The type of the object that raises the event.</typeparam>
/// <typeparam name="THandler">The type of the handler.</typeparam>
/// <param name="Source">The object that raises the event.</param>
/// <param name="Handler">The handler.</param>
internal readonly record struct HandlerOf<TSource, THandler>(TSource Source, THandler Handler);
