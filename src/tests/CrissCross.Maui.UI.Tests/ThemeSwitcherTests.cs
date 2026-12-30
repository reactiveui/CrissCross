// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Maui.UI.Gallery;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Tests for <c>ThemeSwitcher</c>.</summary>
public sealed partial class ThemeSwitcherTests
{
    /// <summary>Verifies step selection consumes a descriptor and updates the selected key.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [Test]
    public async Task StepCommand_AcceptsTheControlDescriptorPayload()
    {
        using var gallery = new GalleryViewModel();
        var step = gallery.StepperState.Steps[0];
        gallery.SelectStepCommand.Execute(step);
        await Assert.That(gallery.StepperState.CurrentStep?.Key).IsEqualTo(step.Key);
    }

    /// <summary>Verifies submitted filters become the gallery search state.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [Test]
    public async Task ApplyFilters_AcceptsTheSubmittedQuery()
    {
        using var gallery = new GalleryViewModel();
        var query = new SearchQueryState("pump");
        gallery.ApplyFiltersCommand.Execute(query);
        await Assert.That(gallery.SearchState).IsSameReferenceAs(query);
        await Assert.That(gallery.FilterPanelState.Descriptors.Count).IsGreaterThan(0);
    }

    /// <summary>Verifies committing an edited descriptor establishes a new unmodified baseline.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [Test]
    public async Task CommitProperties_PreservesTheEditedValueAsTheBaseline()
    {
        using var gallery = new GalleryViewModel();
        var edited = new PropertyDescriptorModel("tag", "Equipment tag", new() { Value = "PUMP-102", OriginalValue = "PUMP-101" });
        gallery.UpdatePropertyCommand.Execute(new PropertyGridState([edited]));
        var committed = gallery.PropertyGridState.Descriptors[0];
        await Assert.That(committed.Value).IsEqualTo(edited.Value);
        await Assert.That(committed.OriginalValue).IsEqualTo(edited.Value);
        await Assert.That(committed.IsModified).IsFalse();
    }
}
