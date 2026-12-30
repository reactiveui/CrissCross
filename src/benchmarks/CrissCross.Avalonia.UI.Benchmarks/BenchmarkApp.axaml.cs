// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Markup.Xaml;

namespace CrissCross.Avalonia.UI.Benchmarks;

/// <summary>An application with the themes a user of the controls includes.</summary>
public sealed class BenchmarkApp : Application
{
    /// <inheritdoc/>
    public override void Initialize() => AvaloniaXamlLoader.Load(this);
}
