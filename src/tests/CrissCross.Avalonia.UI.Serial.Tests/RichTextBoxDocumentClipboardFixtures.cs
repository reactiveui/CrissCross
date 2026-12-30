// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Text;
using Avalonia.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rich text box document clipboard tests share.</summary>
internal static class RichTextBoxDocumentClipboardFixtures
{
    /// <summary>The expected inherited font size in points.</summary>
    internal const double ExpectedFontSize = 24;

    /// <summary>The start offset of the second word in the partial selection fixture.</summary>
    internal const int PartialSelectionStart = 6;

    /// <summary>The partial selection length.</summary>
    internal const int PartialSelectionLength = 5;

    /// <summary>The cross-run selection start.</summary>
    internal const int CrossRunSelectionStart = 3;

    /// <summary>The cross-run selection length.</summary>
    internal const int CrossRunSelectionLength = 6;

    /// <summary>The selected fragment header template parsed once for formatting.</summary>
    internal static readonly CompositeFormat HeaderFormat = CompositeFormat.Parse("Version:1.0\r\nStartFragment:{0:D10}\r\nEndFragment:{1:D10}\r\n");
}
