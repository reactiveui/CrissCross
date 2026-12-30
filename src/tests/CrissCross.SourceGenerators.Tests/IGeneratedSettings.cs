// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.SourceGenerators.Tests;

/// <summary>A compiled type with saved settings.</summary>
public interface IGeneratedSettings
{
    /// <summary>Gets the compiled type.</summary>
    Type SettingsType { get; }

    /// <summary>Gets an instance of the type.</summary>
    object Target { get; }

    /// <summary>Gets the saved settings, as direct code sees them.</summary>
    IReadOnlyList<GeneratedSetting> Settings { get; }
}
