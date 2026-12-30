// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Markup;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Markup;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>ThemeResourceExtension</c>.</summary>
public sealed class ThemeResourceExtensionTests
{
    /// <summary>The extension finds the resource that markup asks for.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task MarkupExtensions_ProvideTheirValue()
    {
        _ = new Resources().Make();
        var named = new Resources(ThemeResource.ControlFillColorDefaultBrush);
        _ = named.Make();
        var seen = ($"{named.ResourceKey}");

        await Assert.That(seen).IsEqualTo("ControlFillColorDefaultBrush");
        await Assert.That(static () => new ThemeResourceExtension(ThemeResource.Unknown)).Throws<ArgumentNullException>();
    }

    /// <summary>A theme resource extension that the test can call.</summary>
    private sealed class Resources : ThemeResourceExtension
    {
        /// <summary>Initializes a new instance of the <see cref="Resources"/> class.</summary>
        internal Resources()
        {
        }

        /// <summary>Initializes a new instance of the <see cref="Resources"/> class.</summary>
        /// <param name="key">The resource.</param>
        internal Resources(ThemeResource key)
            : base(key)
        {
        }

        /// <summary>Makes the value.</summary>
        /// <returns>The value.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal object? Make() => ProvideValue();
    }
}
