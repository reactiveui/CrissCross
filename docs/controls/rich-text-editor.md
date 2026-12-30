# Rich text editor

`CrissCross.Avalonia.UI` has a document editor for Avalonia: `RichTextBox`, with an optional ribbon.
It edits formatted text, tables, pictures and links, lays them out on pages, and opens and saves Word files.

## Add an editor

Load the [Avalonia control styles](avalonia.md#app-styles), then add the ribbon and the editor:

```xml
<StackPanel xmlns="https://github.com/avaloniaui"
            xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
            xmlns:cc="clr-namespace:CrissCross.Avalonia.UI.Controls;assembly=CrissCross.Avalonia.UI">
    <cc:RichTextEditorRibbon Editor="{Binding ElementName=Editor}" />
    <cc:RichTextBox x:Name="Editor" Height="650"
                    IsPageLayoutEnabled="True" IsDocumentEnabled="True"
                    PageSize="794,1123" PagePadding="48" PageSpacing="20" />
</StackPanel>
```

In the `.Reactive` package, the namespace is `CrissCross.Reactive.Avalonia.UI.Controls`.

| Property | Use |
| --- | --- |
| `IsPageLayoutEnabled` | Shows the document as pages. |
| `PageSize`, `PagePadding`, `PageSpacing` | Set the paper size, the margins and the gap between pages. |
| `IsDocumentEnabled` | Lets the user open links with Ctrl+click while editing. |
| `TrackChanges`, `RevisionAuthor` | Record edits as revisions, with a name. |

## Open and save

```csharp
await using var input = File.OpenRead("report.docx");
editor.Load(input, RichTextDataFormat.Docx);

await using var output = File.Create("report.rtf");
editor.Save(output, RichTextDataFormat.Rtf);
```

- **Word (`Docx`) and RTF** keep fonts, colors, links, PNG and JPEG pictures, tables and page breaks.
- **Streams** stay open. Close them yourself.
- **Damaged Word files** throw `InvalidDataException`.
- **Files over a [limit](../limits/README.md#control-limits)** are refused, and the open document stays as it was.

## How HTML is read

The editor has its own HTML parser. It reads HTML as a web browser with scripting turned off does.

- Missing `html`, `head` and `body` tags are added, and unclosed or wrongly nested tags are repaired. No HTML is refused for being badly formed.
- Scripts never run.
- The content of a `template` is kept, but it is not drawn.
- Stylesheet rules apply when the selector is an element name, `*`, a class, an identifier, or a mix of these such as `p.title`.

## Copy and paste

Await the clipboard methods when you need to know that the work is done:

```csharp
editor.SelectAll();
await editor.CopyToClipboardAsync();
await destination.PasteFromClipboardAsync();
```

- Paste picks HTML first, then RTF, then a picture or plain text.
- A selection that is too large to copy with formatting is copied as plain text.
- One pasted paragraph or list item joins the paragraph it lands in.
- Picture files from the clipboard are stored inside the document.

To paste into Word with the same fonts and colors, choose **Keep Source Formatting** in Word.

## Format text

- With text selected, a format changes that text. **Clear formatting** also changes only the selection.
- With nothing selected, a format applies to the text you type next.

## Links

| Action | How |
| --- | --- |
| Open a link while editing | Ctrl+click, with `IsDocumentEnabled` on |
| Open a link in a read-only editor | Click |
| Change or remove a link | Right-click it, or call `EditHyperlink(Uri)` or `RemoveHyperlink()` |

Only `http`, `https` and mail addresses open by themselves.
For other addresses, or to open links your own way, handle `HyperlinkActivated` and set `args.Handled = true`.
`HyperlinkNavigationFailed` reports a link that could not be opened.

## Sections, headers and footers

- `CreateSection(id, size, padding)` gives the selected content its own paper size and margins.
- `SetPageRegion(html, isFooter, sectionId, variant)` sets a header or footer. The variant is `default`, `first`, `even` or `odd`.
- `<span data-page-field="PAGE">1</span>` shows the page number, and `NUMPAGES` shows the page count.

## Notes, bookmarks, comments and changes

| Feature | Methods |
| --- | --- |
| Footnotes and endnotes | `InsertNote`, `SetNoteText` |
| Bookmarks | `AddBookmark`, `NavigateToBookmark` |
| Comments | `AddComment`, `RemoveComment` |
| Tracked changes | `AcceptRevision`, `RejectRevision` |

Undo and redo cover all of these.
Font and color changes are not recorded as revisions.

## Screen readers

Screen readers can read the text, links, pictures and tables on every platform.

On Windows, an extra adapter gives them full text ranges and table navigation.
Turn it on when the window has a handle, and keep the result until the window closes:

```csharp
var registration = RichTextWindowsAutomation.Enable(window);
```

The adapter also works in trimmed and Native AOT apps, with no extra project settings.
It needs a window with no native controls inside it.
`RichTextWindowsAutomation.RegistrationUnavailable` says when the adapter had to stop, and why.

## What it does not do

- Macros, OLE objects and ActiveX controls do not run or show.
- Word files keep content the editor cannot show, but the layout can differ from Word.
- A picture, footnote or merged table row that is taller than a page makes that page longer.
- A section inside another section uses the outer one's paper size.
- Comments have no review pane. Build one from the document's comments if you need it.
