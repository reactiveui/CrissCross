// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using SymbolIcon = CrissCross.Reactive.WinUI.UI.Controls.SymbolIcon;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using SymbolIcon = CrissCross.WinUI.UI.Controls.SymbolIcon;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>NavigationModel</c>.</summary>
public sealed partial class NavigationModelPropertyTests
{
    /// <summary>Verifies the defaults and that each settable property keeps its value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Properties_KeepTheirValues()
    {
        using var fresh = new NavigationModel(null, []);
        var defaults = fresh.Name.Length == 0 && fresh.Icon is null && !fresh.IsExpander && !fresh.IsSelected
            && fresh.IsExpanded && fresh.NavigationHost == "mainWindow" && fresh.Visibility == Visibility.Visible
            && fresh.Parameter is null;
        Gen.Select(Gen.String, Gen.String, Gen.Enum<Visibility>(), Drawn.Of).Sample(
            static (name, host, visibility) =>
            {
                var icon = new SymbolIcon();
                var parameter = new object();
                using var model = new NavigationModel(typeof(TrackedModel), [], null);
                model.Name = name;
                model.NavigationHost = host;
                model.Visibility = visibility;
                model.Icon = icon;
                model.Parameter = parameter;
                return model.Name == name && model.NavigationHost == host && model.Visibility == visibility
                    && ReferenceEquals(model.Icon, icon) && ReferenceEquals(model.Parameter, parameter);
            },
            iter: 20,
            threads: 1);
        await Assert.That(defaults).IsTrue();
    }

    /// <summary>Verifies an entry without a view model toggles the others only when it is the expander.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigateCommand_OnTheExpander_TogglesEveryEntry()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Bool, Gen.Bool.Array[1, 6], Drawn.Of).Sample(
                static (expander, expanded) =>
                {
                    List<NavigationModel> models = [];
                    foreach (var value in expanded)
                    {
                        models.Add(new(null, models) { IsExpanded = value });
                    }

                    using var entry = new NavigationModel(null, models) { IsExpander = expander };
                    ((ICommand)entry.NavigateCommand).Execute(null);
                    for (var i = 0; i < expanded.Length; i++)
                    {
                        if (models[i].IsExpanded != (expander ? !expanded[i] : expanded[i]))
                        {
                            return false;
                        }
                    }

                    return true;
                },
                iter: 20,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies the list of entries is required.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_RequiresTheEntries() =>
        await Assert.That(static () => new NavigationModel(null, null!)).Throws<ArgumentNullException>();
}
