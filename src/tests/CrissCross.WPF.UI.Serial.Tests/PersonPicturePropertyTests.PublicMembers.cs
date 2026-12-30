// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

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

/// <summary>Member properties of <c>PersonPicture</c>.</summary>
public sealed partial class PersonPicturePropertyTests
{
    /// <summary>Each picture holds its own template settings under the read-only key.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TemplateSettingsPropertyKey_HoldsEachPicturesOwnSettings()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.String.Sample(
                static name =>
                {
                    using PersonPicture first = new() { DisplayName = name };
                    using PersonPicture second = new() { DisplayName = name };
                    var key = PersonPicture.TemplateSettingsPropertyKey.DependencyProperty;
                    return ReferenceEquals(first.GetValue(key), first.TemplateSettings)
                        && !ReferenceEquals(first.TemplateSettings, second.TemplateSettings);
                },
                threads: 1,
                iter: 20);
            return true;
        }
    }
}
