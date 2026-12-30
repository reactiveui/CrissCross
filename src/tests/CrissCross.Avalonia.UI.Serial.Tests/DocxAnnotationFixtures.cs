// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Validation;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the docx annotation tests share.</summary>
internal static class DocxAnnotationFixtures
{
    /// <summary>Collects schema failures from the Office validator.</summary>
    /// <param name="document">The package.</param>
    /// <returns>The validation failures.</returns>
    internal static List<string> ValidationErrors(WordprocessingDocument document)
    {
        var errors = new List<string>();
        foreach (var error in new OpenXmlValidator(FileFormatVersions.Microsoft365).Validate(document))
        {
            errors.Add($"{error.Part?.Uri} {error.Path?.XPath}: {error.Description}");
        }

        return errors;
    }
}
