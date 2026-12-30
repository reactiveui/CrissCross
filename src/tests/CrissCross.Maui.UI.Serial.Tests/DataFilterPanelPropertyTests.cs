// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.Maui.Dispatching;
using static CrissCross.Maui.UI.Tests.MauiPropertyTestSupport;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the data filter panel builds editors and query states that agree with its descriptors.</summary>
public sealed partial class DataFilterPanelPropertyTests
{
    /// <summary>Checks a page can set the search text before or just after the state without the panel looking changed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SearchText_SetWithTheState_IsNotAChange()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Text, Text, Gen.Bool, Drawn.Of), static input =>
        {
            var (loaded, typed, textFirst) = input;
            var dispatcher = (MauiTestDispatcher)DispatcherProvider.Current;
            var panel = new DataFilterPanel { ApplyFiltersCommand = new RecordingCommand() };
            dispatcher.IsHolding = true;
            try
            {
                if (textFirst)
                {
                    panel.SearchText = loaded;
                    panel.FilterPanelState = State();
                }
                else
                {
                    panel.FilterPanelState = State();
                    panel.SearchText = loaded;
                }
            }
            finally
            {
                dispatcher.IsHolding = false;
            }

            var fresh = !panel.ApplyCommand.CanExecute(null);
            while (dispatcher.Held.TryDequeue(out var action))
            {
                action();
            }

            var settled = !panel.ApplyCommand.CanExecute(null);
            panel.SearchText = typed;
            return fresh && settled && panel.ApplyCommand.CanExecute(null) == ((typed ?? string.Empty) != (loaded ?? string.Empty));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
