// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using TUnit.Core.Executors;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Tests;
#else
namespace CrissCross.WPF.Tests;
#endif

/// <summary>Exercises the packaged resource dictionary.</summary>
[TestExecutor<STAThreadExecutor>]
public sealed class CrissCrossWpfDictionaryTests
{
    /// <summary>Verifies the dictionary supplies the navigation window style.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_NewDictionary_HoldsTheNavigationWindowStyle()
    {
        // Reading Application.Current registers the pack URI scheme.
        _ = Application.Current;

        var style = new CrissCrossWpfDictionary()[typeof(NavigationWindow)];

        await Assert.That(style).IsTypeOf<Style>();
    }
}
