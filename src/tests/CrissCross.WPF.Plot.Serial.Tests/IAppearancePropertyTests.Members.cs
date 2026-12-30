// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks the rules every <see cref="IAppearance"/> implementation keeps.</summary>
public sealed partial class IAppearancePropertyTests
{
    /// <summary>Every implementation.</summary>
    private static readonly Dictionary<Type, Func<IAppearance>> Implementations = new() { [typeof(ChartObjects)] = static () => new ChartObjects() };
}
