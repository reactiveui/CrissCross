// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Windows.Media;
using System.Xml.Linq;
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

/// <summary>Takes both sides of the choices in <c>AppBarButton</c>.</summary>
public sealed partial class AppBarButtonPropertyTests
{
    /// <summary>Absent path data and sizes are passed over, and a geometry with nothing in it is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IconGeometry_HandlesPresentAndAbsentData()
    {
        GeometryGroup group = new();
        AppBarButton.AppBarIconGeometryFactory.AddPathData(group, null);
        var empty = group.Children.Count == 0;
        var refused = false;
        try
        {
            _ = AppBarButton.AppBarIconGeometryFactory.CompleteGeometry(group, "none");
        }
        catch (InvalidDataException)
        {
            refused = true;
        }

        AppBarButton.AppBarIconGeometryFactory.AddPathData(group, "M0,0 L1,1");
        var completed = AppBarButton.AppBarIconGeometryFactory.CompleteGeometry(group, "line");
        var bounds = AppBarButton.AppBarIconGeometryFactory.CreateBounds(new("canvas", new XAttribute("Width", "3")));
        await Assert.That(empty && refused && completed.IsFrozen && bounds is { Width: > 0, Height: <= 0 }).IsTrue();
    }
}
