// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using CsCheck;
using Grid = System.Windows.Controls.Grid;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using CsCheck;
using Grid = System.Windows.Controls.Grid;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>PersonPicture</c>.</summary>
public sealed partial class PersonPicturePropertyTests
{
    /// <summary>A size that did not change leaves a picture alone, and a changed one squares it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task KeepSquare_ActsOnlyOnAChangedSize()
    {
        const double Wide = 40D;
        const double High = 20D;
        var element = new Grid();
        PersonPicture.KeepSquare(element, new(Wide, High), new(Wide, High));
        var untouched = double.IsNaN(element.Width);
        PersonPicture.KeepSquare(element, default, new(Wide, High));
        await Assert.That(untouched && (int)element.Width == (int)High && (int)element.Height == (int)High).IsTrue();
    }

    /// <summary>Every badge number up to a few dozen names the picture.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BadgeNumber_AlwaysNamesThePicture()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            const int Most = 40;
            var picture = new PersonPicture { DisplayName = "A Person" };
            for (var number = 1; number <= Most; number++)
            {
                picture.BadgeNumber = number;
                if (string.IsNullOrEmpty(System.Windows.Automation.AutomationProperties.GetName(picture)))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
