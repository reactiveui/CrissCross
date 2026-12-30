// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Threading;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif
using Separator = System.Windows.Controls.Separator;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>NavigationViewItem</c>.</summary>
public sealed partial class NavigationViewItemPropertyTests
{
    /// <summary>The number of items that can be navigated to directly.</summary>
    private const int Pages = 4;

    /// <summary>Verifies the selected item is the one targeting the view model, or else the one navigated to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigation_SelectsTheItemOfTheViewModel()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            object[] viewModels = [new Uri("http://host/"), new Version(1, 0), new StringBuilder(), new object()];
            Gen.Select(Gen.Int[0, Pages - 1], Gen.Int[0, viewModels.Length - 1], Drawn.Of).Array[1, 6].Sample(
                steps =>
                {
                    var scene = new NavigationScene();
                    var nested = new NavigationViewItem("Nested", typeof(System.Windows.Controls.Image)) { TargetViewModelType = typeof(Version) };
                    scene.Items[0].TargetViewModelType = typeof(Uri);
                    scene.Items[^1].TargetViewModelType = typeof(StringBuilder);
                    _ = scene.Items[1].MenuItems.Add(new Separator());
                    _ = scene.Items[1].MenuItems.Add(nested);
                    _ = scene.View.MenuItems.Add(new Separator());
                    _ = scene.View.FooterMenuItems.Add(new Separator());
                    NavigationViewItem[] targets = [scene.Items[0], nested, scene.Items[^1]];

                    var last = -1;
                    foreach (var (page, model) in steps)
                    {
                        if (page == last)
                        {
                            continue;
                        }

                        last = page;
                        var navigated = scene.View.Navigate(scene.Items[page].TargetPageType!, viewModels[model]);
                        Settle();
                        var expected = model < targets.Length ? targets[model] : scene.Items[page];
                        if (!navigated || !ReferenceEquals(scene.View.SelectedItem, expected))
                        {
                            throw new InvalidOperationException($"Page {page} with view model {model} selected {scene.View.SelectedItem}.");
                        }

                        if (model < targets.Length && !OnlyActive(scene, nested, expected))
                        {
                            throw new InvalidOperationException($"Page {page} with view model {model} left another item active.");
                        }
                    }

                    scene.View.Dispose();
                    scene.View.Dispose();
                },
                iter: 30,
                threads: 1);
            return true;
        }
    }

    /// <summary>Checks one item of the scene is active.</summary>
    /// <param name="scene">The scene.</param>
    /// <param name="nested">The item inside the second one.</param>
    /// <param name="expected">The item that should be active.</param>
    /// <returns>True when it alone is.</returns>
    private static bool OnlyActive(NavigationScene scene, NavigationViewItem nested, NavigationViewItem expected)
    {
        foreach (var item in scene.Items)
        {
            if (item.IsActive != ReferenceEquals(item, expected))
            {
                return false;
            }
        }

        return nested.IsActive == ReferenceEquals(nested, expected);
    }

    /// <summary>Lets the frame and the queued selection finish.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Settle() => Dispatcher.CurrentDispatcher.Invoke(static () => { }, DispatcherPriority.ApplicationIdle);
}
