// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>Property checks for <see cref="ViewModelRoutedViewHost"/>.</summary>
public sealed class ViewModelRoutedViewHostPropertyTests
{
    /// <summary>Checks back navigation is offered only when it is permitted and there is an earlier entry.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task CanGoBack_NeedsPermissionAndAnEarlierEntry() =>
        Gen.Select(Gen.OneOf((bool?)null, true, false), Gen.Bool, Drawn.Of)
            .SampleAsync(static input =>
            {
                var (enabled, hasPrevious) = input;
                return Task.FromResult(ViewModelRoutedViewHost.CanGoBack(enabled, hasPrevious) == (enabled is true && hasPrevious));
            });
}
