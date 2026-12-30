// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml;
#if REACTIVE_SHIM
using CommonToggleButtonBase = CrissCross.Reactive.WinUI.UI.Controls.CommonToggleButtonBase;
using UiApplication = CrissCross.Reactive.WinUI.UI.UiApplication;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CommonToggleButtonBase = CrissCross.WinUI.UI.Controls.CommonToggleButtonBase;
using UiApplication = CrissCross.WinUI.UI.UiApplication;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>CommonToggleButtonBase</c>.</summary>
public sealed partial class CommonToggleButtonBasePropertyTests
{
    /// <summary>A known style name gives the style of the application, and an unknown one gives nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ControlStyle_FindsTheStyleOfTheName() =>
        await Assert.That(await UiProperty.Sample(
            static () => new StyleProbe(),
            Gen.OneOf("CaptionTextBlockStyle", "BodyTextBlockStyle", "TitleTextBlockStyle", "missing"),
            static (_, name) => ReferenceEquals(StyleProbe.Find(name), UiApplication.Current.TryFindResource(name) as Style))).IsTrue();

    /// <summary>Exposes the protected method.</summary>
    private sealed class StyleProbe : CommonToggleButtonBase
    {
        /// <summary>Finds a style.</summary>
        /// <param name="name">The name.</param>
        /// <returns>The style.</returns>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal static Style? Find(string name) => ControlStyle(name);
    }
}
