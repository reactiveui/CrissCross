// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Text;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rich text box rtf integration tests share.</summary>
internal static class RichTextBoxRtfIntegrationFixtures
{
    /// <summary>The length of the replaced plain text.</summary>
    internal const int ReplacedPlainTextLength = 3;

    /// <summary>The length of the pasted rich text.</summary>
    internal const int PastedRichTextLength = 4;

    /// <summary>The length of the copied rich selection.</summary>
    internal const int CopiedRichTextLength = 7;

    /// <summary>The initial prefix length before the copied rich selection.</summary>
    internal const int RichTextPrefixLength = 7;

    /// <summary>The expected read-only selection start.</summary>
    internal const int ReadOnlySelectionStart = 1;

    /// <summary>The prefix length before the selected clipboard text.</summary>
    internal const int ClipboardSelectionStart = 6;
}
