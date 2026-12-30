// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>A suggestion whose text is null.</summary>
internal sealed class NamelessSuggestion
{
    /// <summary>The name that was never set.</summary>
    private readonly string? _name;

    /// <summary>Initializes a new instance of the <see cref="NamelessSuggestion"/> class.</summary>
    internal NamelessSuggestion() => _name = null;

    /// <inheritdoc/>
    public override string ToString() => _name!;
}
