// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Styling;
using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive;
using CrissCross.Reactive.Avalonia.UI.Appearance;
using C = CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Appearance;
using C = CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.ThemeContentPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>DataFilterPanel</c>.</summary>
public sealed partial class DataFilterPanelPropertyTests
{
    /// <summary>Checks a filter panel lists each filter and token in every theme.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task FilterPanel_ShowsItsFiltersAndTokens()
    {
        Gen.Select(Words, Words, Gen.Int[0, 2], Drawn.Of).Sample(
            static (filters, tokens, variant) =>
            {
                var descriptors = new FilterDescriptor[filters.Length];
                for (var i = 0; i < filters.Length; i++)
                {
                    descriptors[i] = new($"key{i}", filters[i], FilterEditorKind.Text);
                }

                var expressions = new FilterExpression[tokens.Length];
                for (var i = 0; i < tokens.Length; i++)
                {
                    expressions[i] = new($"key{i}", FilterOperator.Equals, tokens[i], tokens[i]);
                }

                var state = new DataFilterPanelState(descriptors, expressions);
                var panel = new C.DataFilterPanel { FilterState = state };
                var shown = Texts(panel, variant);
                foreach (var descriptor in descriptors)
                {
                    if (!shown.Contains(descriptor.DisplayName))
                    {
                        return false;
                    }
                }

                foreach (var token in state.ActiveTokens)
                {
                    if (!shown.Contains(token.DisplayText))
                    {
                        return false;
                    }
                }

                return state.ActiveTokens.Count == tokens.Length;
            },
            iter: ThemeContentPropertyFixtures.Samples,
            threads: 1);

        await Assert.That(new C.DataFilterPanel().FilterState).IsNull();
    }
}
