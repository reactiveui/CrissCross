// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using PersonPictureTemplateSettings = CrissCross.Reactive.WinUI.UI.Controls.PersonPictureTemplateSettings;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using PersonPictureTemplateSettings = CrissCross.WinUI.UI.Controls.PersonPictureTemplateSettings;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>PersonPictureTemplateSettings</c>.</summary>
public sealed class PersonPictureTemplateSettingsPropertyTests
{
    /// <summary>Verifies ActualImageBrush reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ActualImageBrush_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new PersonPictureTemplateSettings(),
            PersonPictureTemplateSettings.ActualImageBrushProperty,
            static owner => owner.ActualImageBrush)).IsTrue();

    /// <summary>Verifies ActualInitials reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ActualInitials_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new PersonPictureTemplateSettings(),
            PersonPictureTemplateSettings.ActualInitialsProperty,
            static owner => owner.ActualInitials)).IsTrue();
}
