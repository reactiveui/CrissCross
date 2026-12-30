// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>PersonPicture</c>.</summary>
[TUnit.Core.Executors.TestExecutor<WpfUiTestExecutor>]
public sealed class PersonPictureTests
{
    /// <summary>Verifies glyph and symbolic characters prevent unsafe truncation even when followed by Latin characters.</summary>
    /// <param name="displayName">The display name to project.</param>
    /// <param name="expectedInitials">The safe initials or null for the generic picture glyph.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("John Smith", "JS")]
    [Arguments("\u4E2DA", null)] // CJK character for middle
    [Arguments("\u0627A", null)] // Arabic alef
    [Arguments("A\u0627", null)]
    public async Task DisplayName_WithMixedScripts_PreservesCharacterPrecedence(string displayName, string? expectedInitials)
    {
        using var picture = new PersonPicture { DisplayName = displayName };

        await Assert.That(picture.TemplateSettings.ActualInitials).IsEqualTo(expectedInitials);
    }
}
