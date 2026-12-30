// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using ThemeResourceExtension = CrissCross.Reactive.WinUI.UI.Markup.ThemeResourceExtension;
using UiApplication = CrissCross.Reactive.WinUI.UI.UiApplication;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ThemeResourceExtension = CrissCross.WinUI.UI.Markup.ThemeResourceExtension;
using UiApplication = CrissCross.WinUI.UI.UiApplication;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>ThemeResourceExtension</c>.</summary>
public sealed partial class ThemeResourceExtensionPropertyTests
{
    /// <summary>The markup gives the resource that the application holds under the key.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ProvideValue_FindsTheResourceOfTheKey() =>
        await Assert.That(await UiProperty.Sample(
            static () => new Probe(),
            Gen.Enum<Markup.ThemeResource>(),
            static (extension, key) =>
            {
                extension.ResourceKey = key;
                return Equals(extension.Make(), UiApplication.Current.TryFindResource(key.ToString()));
            })).IsTrue();

    /// <summary>Exposes the protected method.</summary>
    private sealed class Probe : ThemeResourceExtension
    {
        /// <summary>Makes the value of the markup.</summary>
        /// <returns>The value.</returns>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal object? Make() => ProvideValue();
    }
}
