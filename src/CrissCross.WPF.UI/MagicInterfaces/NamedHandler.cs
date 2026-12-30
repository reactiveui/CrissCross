// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>A handler, the window name it answers for and what registered it.</summary>
/// <typeparam name="T">The type of handler.</typeparam>
/// <param name="Name">The window name.</param>
/// <param name="Host">What registered the handler.</param>
/// <param name="Handler">The handler.</param>
internal readonly record struct NamedHandler<T>(string Name, object Host, T Handler);
