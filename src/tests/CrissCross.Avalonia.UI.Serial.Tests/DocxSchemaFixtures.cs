// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Runtime.CompilerServices;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Validation;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the docx schema tests share.</summary>
internal static class DocxSchemaFixtures
{
    /// <summary>The portable image used in the schema fixture.</summary>
    internal const string ImageSource = "data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+jYuoAAAAASUVORK5CYII=";

    /// <summary>The native package fixture copied from Microsoft Word.</summary>
    internal const string NativeFixtureName = "WordNativeSample.docx";

    /// <summary>The custom paper width in device independent pixels.</summary>
    internal const int PaperWidth = 640;

    /// <summary>The custom paper height in device independent pixels.</summary>
    internal const int PaperHeight = 880;

    /// <summary>The uniform paper margin in device independent pixels.</summary>
    internal const int PaperMargin = 32;

    /// <summary>The number of Word twips in a device independent pixel.</summary>
    internal const int TwipsPerPixel = 15;

    /// <summary>Requires an element or attribute in the exported fixture.</summary>
    /// <typeparam name="T">The required object type.</typeparam>
    /// <param name="value">The exported object.</param>
    /// <returns>The required object.</returns>
    /// <exception cref="InvalidDataException">Thrown when <c>value</c> is <see langword="null"/>.</exception>
    internal static T Required<T>(T? value)
        where T : class => value ?? throw new InvalidDataException("The expected Word package element is absent.");

    /// <summary>Finds the first authored run font in the native story.</summary>
    /// <param name="body">The native body.</param>
    /// <returns>The exported run font.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static DocumentFormat.OpenXml.Wordprocessing.RunFonts FindFont(DocumentFormat.OpenXml.Wordprocessing.Body body) => Required(
        body.GetFirstChild<DocumentFormat.OpenXml.Wordprocessing.Paragraph>()?.GetFirstChild<DocumentFormat.OpenXml.Wordprocessing.Run>()
            ?.GetFirstChild<DocumentFormat.OpenXml.Wordprocessing.RunProperties>()?.GetFirstChild<DocumentFormat.OpenXml.Wordprocessing.RunFonts>());

    /// <summary>Collects schema failures with their document locations.</summary>
    /// <param name="document">The package to validate.</param>
    /// <returns>The complete validation errors.</returns>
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
