// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Maui.Plot.Tests;
using TUnit.Core.Executors;

// Every test of the parallel assembly needs the immediate schedulers, so that the tests can run at the same time.
[assembly: TestExecutor<ChartUiTestExecutor>]
