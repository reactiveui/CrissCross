// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CrissCross.SourceGenerators.Tests;

/// <summary>Compiles source text and runs a generator over it.</summary>
internal static class GeneratorHarness
{
    /// <summary>Every assembly the test process can load, which includes the framework and CrissCross.</summary>
    private static readonly MetadataReference[] References = Array.ConvertAll(
        ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator),
        static path => (MetadataReference)MetadataReference.CreateFromFile(path));

    /// <summary>Compiles source files against the framework and the library.</summary>
    /// <param name="version">The language version.</param>
    /// <param name="sources">The source texts.</param>
    /// <returns>The compilation.</returns>
    internal static CSharpCompilation Compile(LanguageVersion version, params string[] sources)
    {
        var nullable = version >= LanguageVersion.CSharp8 ? NullableContextOptions.Enable : NullableContextOptions.Disable;
        return CSharpCompilation.Create(
            $"Input{Guid.NewGuid():N}",
            Array.ConvertAll(sources, source => CSharpSyntaxTree.ParseText(source, new(version))),
            References,
            new(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: nullable, allowUnsafe: true));
    }

    /// <summary>Compiles a field of a type, inside a generic class beside an obsolete one, and reads the type back.</summary>
    /// <param name="type">The type expression.</param>
    /// <returns>The type.</returns>
    internal static ITypeSymbol FieldType(string type)
    {
        var compilation = Compile(
            LanguageVersion.Latest,
            $"[System.Obsolete] public class Gone {{ public class Inner {{ }} }} public class Fine {{ public class Inner {{ }} }} public unsafe class Holder<T> {{ public {type} Value; }}");
        var holder = compilation.GetTypeByMetadataName("Holder`1")!;
        return ((IFieldSymbol)holder.GetMembers("Value")[0]).Type;
    }

    /// <summary>Creates a driver that records its steps.</summary>
    /// <param name="generator">The generator.</param>
    /// <param name="version">The language version.</param>
    /// <returns>The driver.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static GeneratorDriver CreateDriver(IIncrementalGenerator generator, LanguageVersion version = LanguageVersion.Latest) =>
        CSharpGeneratorDriver.Create(
            [generator.AsSourceGenerator()],
            parseOptions: new(version),
            driverOptions: new(IncrementalGeneratorOutputKind.None, trackIncrementalGeneratorSteps: true));

    /// <summary>Runs a generator once.</summary>
    /// <param name="generator">The generator.</param>
    /// <param name="compilation">The input.</param>
    /// <returns>The result, and the compilation with the generated files added.</returns>
    internal static GeneratorRun Run(IIncrementalGenerator generator, CSharpCompilation compilation)
    {
        var driver = CreateDriver(generator, compilation.LanguageVersion).RunGeneratorsAndUpdateCompilation(compilation, out var output, out _);
        return new(driver.GetRunResult().Results[0], output);
    }

    /// <summary>Lists the diagnostics a compiler would show.</summary>
    /// <param name="compilation">The compilation.</param>
    /// <returns>The warnings and errors.</returns>
    internal static Diagnostic[] Problems(Compilation compilation)
    {
        List<Diagnostic> problems = [];
        foreach (var diagnostic in compilation.GetDiagnostics())
        {
            if (diagnostic.Severity != DiagnosticSeverity.Hidden)
            {
                problems.Add(diagnostic);
            }
        }

        return [.. problems];
    }

    /// <summary>Lists the attributes of every method that generated files declare.</summary>
    /// <param name="result">The generated files.</param>
    /// <param name="output">The compilation that holds them.</param>
    /// <returns>Each method's name, then the names of its attributes in order.</returns>
    internal static List<string> MethodAttributes(in GeneratorRunResult result, Compilation output)
    {
        List<string> methods = [];
        foreach (var file in result.GeneratedSources)
        {
            var model = output.GetSemanticModel(file.SyntaxTree);
            foreach (var node in file.SyntaxTree.GetRoot().DescendantNodes())
            {
                if (node is not MethodDeclarationSyntax method)
                {
                    continue;
                }

                var symbol = model.GetDeclaredSymbol(method)!;
                var names = string.Join(", ", symbol.GetAttributes().Select(static attribute => attribute.AttributeClass!.ToDisplayString()));
                methods.Add($"{symbol.Name}: {names}");
            }
        }

        return methods;
    }

    /// <summary>
    /// Emits a compilation with a class that hands a subject to the test, loads it from a temporary folder, runs its module
    /// initializers and deletes the folder.
    /// </summary>
    /// <typeparam name="T">The interface the subject implements.</typeparam>
    /// <param name="compilation">The compilation.</param>
    /// <param name="subject">Source that declares <c>GeneratedSubject</c>, a class implementing <typeparamref name="T"/>.</param>
    /// <returns>The subject.</returns>
    /// <exception cref="InvalidOperationException">The compilation has errors.</exception>
    internal static T Load<T>(Compilation compilation, string subject)
    {
        var name = compilation.AssemblyName!;
        var version = ((CSharpCompilation)compilation).LanguageVersion;
        var registration = $$"""
            internal static class GeneratedSubjectRegistration
            {
                [global::System.Runtime.CompilerServices.ModuleInitializer]
                internal static void Register() => global::CrissCross.SourceGenerators.Tests.GeneratedSubjects.Add("{{name}}", new GeneratedSubject());
            }
            """;
        var complete = compilation.AddSyntaxTrees(
            CSharpSyntaxTree.ParseText(subject, new(version)),
            CSharpSyntaxTree.ParseText(registration, new(version)));
        var folder = Directory.CreateTempSubdirectory("crisscross-generator-");
        try
        {
            var path = Path.Combine(folder.FullName, $"{name}.dll");
            using (var written = File.Create(path))
            {
                var emitted = complete.Emit(written);
                if (!emitted.Success)
                {
                    throw new InvalidOperationException(string.Join(Environment.NewLine, emitted.Diagnostics));
                }
            }

            // The one call into the compiled assembly. Everything else goes through the subject it hands over.
            RuntimeHelpers.RunModuleConstructor(AssemblyLoadContext.Default.LoadFromAssemblyPath(path).ManifestModule.ModuleHandle);
            return GeneratedSubjects.Take<T>(name);
        }
        finally
        {
            Delete(folder);
        }
    }

    /// <summary>Lists why each output of a tracked step was produced.</summary>
    /// <param name="driver">The driver that ran.</param>
    /// <param name="stepName">The tracked step.</param>
    /// <returns>The reasons.</returns>
    internal static List<IncrementalStepRunReason> Reasons(GeneratorDriver driver, string stepName)
    {
        List<IncrementalStepRunReason> reasons = [];
        AddReasons(driver.GetRunResult().Results[0].TrackedSteps[stepName], reasons);
        return reasons;
    }

    /// <summary>Lists why each generated file was, or was not, written again.</summary>
    /// <param name="driver">The driver that ran.</param>
    /// <returns>The reasons.</returns>
    internal static List<IncrementalStepRunReason> OutputReasons(GeneratorDriver driver)
    {
        List<IncrementalStepRunReason> reasons = [];
        foreach (var pair in driver.GetRunResult().Results[0].TrackedOutputSteps)
        {
            AddReasons(pair.Value, reasons);
        }

        return reasons;
    }

    /// <summary>Checks that nothing was worked out again.</summary>
    /// <param name="reasons">The reasons.</param>
    /// <returns>Whether every output was reused.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool AllReused(List<IncrementalStepRunReason> reasons) =>
        reasons.TrueForAll(static reason => reason is IncrementalStepRunReason.Cached or IncrementalStepRunReason.Unchanged);

    /// <summary>Deletes a folder that may hold a loaded assembly.</summary>
    /// <param name="folder">The folder.</param>
    private static void Delete(DirectoryInfo folder)
    {
        try
        {
            folder.Delete(true);
        }
        catch (UnauthorizedAccessException)
        {
            // Windows locks a loaded assembly until the test process ends, so the temporary folder is left behind there.
        }
    }

    /// <summary>Adds why each output of some steps was produced.</summary>
    /// <param name="steps">The steps.</param>
    /// <param name="reasons">The list to add to.</param>
    private static void AddReasons(IEnumerable<IncrementalGeneratorRunStep> steps, List<IncrementalStepRunReason> reasons)
    {
        foreach (var step in steps)
        {
            foreach (var (_, reason) in step.Outputs)
            {
                reasons.Add(reason);
            }
        }
    }
}
