// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Windows.Resources;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using static CrissCross.Reactive.WPF.UI.Tests.UriLoaderPropertyTests;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using static CrissCross.WPF.UI.Tests.UriLoaderPropertyTests;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>What the parallel and the serial checks of the class both use.</summary>
public sealed partial class UriLoaderPropertyTests
{
    /// <summary>The most bytes a cached file may have in these tests.</summary>
    private const int Limit = 8;
}
