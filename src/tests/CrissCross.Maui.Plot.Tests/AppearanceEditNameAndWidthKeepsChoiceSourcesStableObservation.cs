// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>
/// What <c>AppearanceEditNameAndWidthKeepsChoiceSourcesStable</c> and the tests like it compare: colors retained, visibilities retained, name and width.
/// </summary>
/// <param name="ColorsRetained">The colors retained.</param>
/// <param name="VisibilitiesRetained">The visibilities retained.</param>
/// <param name="Name">The name.</param>
/// <param name="Width">The width.</param>
[System.Diagnostics.DebuggerDisplay("AppearanceEditNameAndWidthKeepsChoiceSourcesStableObservation: {ToString(),nq}")]
internal readonly record struct AppearanceEditNameAndWidthKeepsChoiceSourcesStableObservation(
    bool ColorsRetained,
    bool VisibilitiesRetained,
    string Name,
    string Width);
