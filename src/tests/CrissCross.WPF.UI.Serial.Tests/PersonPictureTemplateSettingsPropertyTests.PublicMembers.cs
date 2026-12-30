// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;
#else
namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Member properties of <c>PersonPictureTemplateSettings</c>.</summary>
public sealed class PersonPictureTemplateSettingsPropertyTests
{
    /// <summary>The read-only keys write the values the settings report.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReadOnlyKeys_WriteTheReportedValues()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.String.Sample(
                static initials =>
                {
                    using PersonPicture picture = new();
                    var settings = picture.TemplateSettings;
                    ImageBrush brush = new();
                    settings.SetValue(PersonPictureTemplateSettings.ActualInitialsPropertyKey, initials);
                    settings.SetValue(PersonPictureTemplateSettings.ActualImageBrushPropertyKey, brush);
                    return settings.ActualInitials == initials
                        && ReferenceEquals(settings.ActualImageBrush, brush)
                        && ReferenceEquals(picture.GetValue(PersonPicture.TemplateSettingsPropertyKey.DependencyProperty), settings);
                },
                threads: 1,
                iter: 30);
            return true;
        }
    }
}
