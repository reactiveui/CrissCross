// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Generic;
using System.ComponentModel;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Configuration;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Storage;
using CrissCross.Reactive.WPF.UI.UIExtensions;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Configuration;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Storage;
using CrissCross.WPF.UI.UIExtensions;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>TreeGrid</c>.</summary>
public sealed class TreeGridPropertyTests
{
    /// <summary>The headers of a tree grid can be replaced.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TreeGrid_TakesNewHeaders()
    {
        var grid = new TreeGrid();
        System.Collections.ObjectModel.ObservableCollection<TreeGridHeader> headers = [new()];
        grid.Headers = headers;
        await Assert.That(ReferenceEquals(grid.Headers, headers)).IsTrue();
    }
}
