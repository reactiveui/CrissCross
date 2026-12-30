// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Xml.Linq;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>AppBarButton</c>.</summary>
public sealed class AppBarButtonPropertyTests
{
    /// <summary>Verifies the icon reader skips empty path data, reads absent bounds as zero and refuses an empty icon.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GeometryFactory_ToleratesEmptyData()
    {
        GeometryGroup geometry = new();
        AppBarButton.AppBarIconGeometryFactory.AddPathData(geometry, "  ");

        await Assert.That(geometry.Children.Count).IsEqualTo(0);
        await Assert.That(AppBarButton.AppBarIconGeometryFactory.CreateBounds(new("Shape"))).IsEqualTo(default(Rect));
        await Assert.That(() => AppBarButton.AppBarIconGeometryFactory.CompleteGeometry(geometry, "empty")).Throws<InvalidDataException>();
    }
}
