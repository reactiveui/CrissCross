// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Tests.GallerySource;

namespace CrissCross.Tests;

/// <summary>Checks the source of the Avalonia gallery.</summary>
public sealed class AvaloniaGalleryTests
{
    /// <summary>Provides the ViewModels directory name.</summary>
    private const string ViewModelsDirectory = "ViewModels";

    /// <summary>Provides the Views directory name.</summary>
    private const string ViewsDirectory = "Views";

    /// <summary>Provides the Pages directory name.</summary>
    private const string PagesDirectory = "Pages";

    /// <summary>Provides the reactive command factory marker.</summary>
    private const string ReactiveCommandFactoryMarker = "ReactiveCommand.CreateFromTask";

    /// <summary>Provides the observable property helper marker.</summary>
    private const string ObservablePropertyHelperMarker = "ObservableAsPropertyHelper";

    /// <summary>Verifies that the Avalonia gallery includes the reactive playground's view and command examples.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task AvaloniaGallery_IncludesCompleteReactiveFeaturePlayground()
    {
        var viewModel = ReadSource(AvaloniaGalleryProject, ViewModelsDirectory, "FeaturePlaygroundPageViewModel.cs");
        var view = ReadSource(
            AvaloniaGalleryProject,
            ViewsDirectory,
            PagesDirectory,
            "FeaturePlaygroundPageView.axaml");
        var navigation = ReadSource(AvaloniaGalleryProject, ViewModelsDirectory, "MainViewModel.cs");

        await Assert.That(viewModel).Contains(ReactiveCommandFactoryMarker);
        await Assert.That(viewModel).Contains(ObservablePropertyHelperMarker);
        await Assert.That(view).Contains("controls:CommandButton");
        await Assert.That(view).Contains("controls:BusyOverlay");
        await Assert.That(view).Contains("controls:SearchBox");
        await Assert.That(view).Contains("controls:ThemeSwitcher");
        await Assert.That(view).Contains("controls:DataPager");
        await Assert.That(view).Contains("controls:DateTimeRangePicker");
        await Assert.That(view).Contains("controls:SegmentedControl");
        await Assert.That(view).Contains("controls:Stepper");
        await Assert.That(navigation).Contains("GotoFeaturePlayground");
    }

    /// <summary>Verifies that the Avalonia rich text example demonstrates editing, formatting and image controls.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task AvaloniaGallery_RichTextBoxDemo_ShowcasesFullControlSurface()
    {
        var view = ReadSource(AvaloniaGalleryProject, ViewsDirectory, PagesDirectory, "InputPageView.axaml");
        var codeBehind = ReadSource(AvaloniaGalleryProject, ViewsDirectory, PagesDirectory, "InputPageView.axaml.cs");
        var documentation = ReadSource("..", "docs", "controls", "rich-text-editor.md");

        await Assert.That(view).Contains("Formatting toolbar and commands");
        await Assert.That(view).Contains("Context menu");
        await Assert.That(view).Contains("Drag and drop text or images");
        await Assert.That(view).Contains("Copy/paste workflow");
        await Assert.That(view).Contains("Serialization/import/export samples");
        await Assert.That(view).Contains("EditMode=\"Display\"");
        await Assert.That(view).Contains("IsRichClipboardEnabled=\"True\"");
        await Assert.That(view).Contains("IsImagePasteEnabled=\"True\"");
        await Assert.That(view).Contains("IsImageDropEnabled=\"True\"");
        await Assert.That(view).Contains("Toggle Display Mode");
        await Assert.That(view).Contains("Copy Selection");
        await Assert.That(view).Contains("Paste Clipboard Sample");
        await Assert.That(view).Contains("Export HTML");
        await Assert.That(view).Contains("Export Markdown");
        await Assert.That(view).Contains("Save/Load Stream Sample");
        await Assert.That(view).Contains("Undo");
        await Assert.That(view).Contains("Redo");
        await Assert.That(view).Contains("Font Family");
        await Assert.That(view).Contains("Font Size");
        await Assert.That(view).Contains("Foreground");
        await Assert.That(view).Contains("Highlight");
        await Assert.That(codeBehind).Contains("LoadRepresentativeRichTextContent");
        await Assert.That(codeBehind).Contains("SetSelectionFontFamily");
        await Assert.That(codeBehind).Contains("SetSelectionFontSize");
        await Assert.That(codeBehind).Contains("SetSelectionForeground");
        await Assert.That(codeBehind).Contains("SetSelectionHighlight");
        await Assert.That(codeBehind).Contains("Save(memoryStream, RichTextDataFormat.Html");
        await Assert.That(codeBehind).Contains("Load(memoryStream, RichTextDataFormat.Html");
        await Assert.That(codeBehind).Contains("ClipboardAdapter");
        await Assert.That(documentation).Contains("RichTextEditorRibbon");
        await Assert.That(documentation).Contains("editor.Load(input, RichTextDataFormat.Docx)");
        await Assert.That(documentation).Contains("editor.Save(output, RichTextDataFormat.Rtf)");
    }
}
