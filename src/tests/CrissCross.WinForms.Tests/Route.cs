// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinForms.Tests;
#else
namespace CrissCross.WinForms.Tests;
#endif

/// <summary>A navigation caller that reaches a host through the registry, by name.</summary>
/// <param name="Name">The host name.</param>
internal sealed record Route(string Name) : ISetNavigation, IUseHostedNavigation;
