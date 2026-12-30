// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CsCheck;
using TUnit.Core.Executors;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Tests;
#else
namespace CrissCross.WPF.Tests;
#endif

/// <summary>Properties of the packaged resource dictionary.</summary>
[TestExecutor<STAThreadExecutor>]
public sealed class CrissCrossWpfDictionaryPropertyTests
{
    /// <summary>Verifies every new instance loads the navigation window style from this assembly.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_EveryInstance_LoadsTheNavigationWindowStyle()
    {
        // Reading Application.Current registers the pack URI scheme.
        _ = Application.Current;
        var checkedInputs = 0;
        Gen.Int[1, 4].Sample(
            count =>
            {
                checkedInputs++;
                for (var index = 0; index < count; index++)
                {
                    var dictionary = new CrissCrossWpfDictionary();
                    if (!dictionary.Source.OriginalString.EndsWith("component/Themes/Generic.xaml", StringComparison.Ordinal)
                        || dictionary[typeof(NavigationWindow)] is not Style { TargetType: var target }
                        || target != typeof(NavigationWindow))
                    {
                        return false;
                    }
                }

                return true;
            },
            iter: 5,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
