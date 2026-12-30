// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace CrissCross.SourceGenerators;

/// <summary>Turns a type with settings attributes into the source that registers its accessors.</summary>
/// <param name="compilation">The user's compilation.</param>
/// <param name="markers">The namespace that holds the attributes.</param>
internal sealed class TrackedTypeReader(CSharpCompilation compilation, INamespaceSymbol markers)
{
    /// <summary>The attribute on the property that identifies an object.</summary>
    private const string IdMarker = "TrackingIdAttribute";

    /// <summary>The attribute on a saved property.</summary>
    private const string PropertyMarker = "TrackableAttribute";

    /// <summary>The attribute on an event that saves the settings.</summary>
    private const string PersistMarker = "PersistOnAttribute";

    /// <summary>The attribute on an event that ends tracking.</summary>
    private const string StopMarker = "StopTrackingOnAttribute";

    /// <summary>The attribute that declares a property's default.</summary>
    private const string DefaultValueName = "System.ComponentModel.DefaultValueAttribute";

    /// <summary>A type's full name, keeping the nullable annotations of its type arguments.</summary>
    private static readonly SymbolDisplayFormat _annotatedFormat =
        SymbolDisplayFormat.FullyQualifiedFormat.AddMiscellaneousOptions(SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier);

    /// <summary>The library namespace that holds the registry.</summary>
    private readonly string _library = markers.ToDisplayString().StartsWith("CrissCross.Reactive.", StringComparison.Ordinal) ? "global::CrissCross.Reactive" : "global::CrissCross";

    /// <summary>The entries for saved properties.</summary>
    private readonly StringBuilder _properties = new();

    /// <summary>The entries for events that save the settings.</summary>
    private readonly StringBuilder _persistEvents = new();

    /// <summary>The entries for events that end tracking.</summary>
    private readonly StringBuilder _stopEvents = new();

    /// <summary>What has been found so far.</summary>
    private TrackedReadState _state;

    /// <summary>Gets the attribute names.</summary>
    public static string[] Markers { get; } = [IdMarker, PropertyMarker, PersistMarker, StopMarker];

    /// <summary>Turns a dotted type name into an identifier that no other type name turns into.</summary>
    /// <param name="name">The dotted name.</param>
    /// <returns>The identifier.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string ToIdentifier(string name) => name.Replace("_", "_u").Replace(".", "_d");

    /// <summary>Checks that generated code can write a type's name without unsafe code, <c>dynamic</c> or an obsolete type.</summary>
    /// <param name="type">The type.</param>
    /// <returns>Whether every part of the name can be written.</returns>
    internal static bool IsNameable(ITypeSymbol type) =>
        type.TypeKind is not (TypeKind.Dynamic or TypeKind.Pointer or TypeKind.FunctionPointer)
        && type switch
        {
            IArrayTypeSymbol array => IsNameable(array.ElementType),
            INamedTypeSymbol named => AreNameablePartsOf(named),
            _ => true,
        };

    /// <summary>Decides whether a marked member stands for its type, so that each type is written once.</summary>
    /// <param name="type">The type.</param>
    /// <param name="member">The marked member.</param>
    /// <param name="marker">The attribute found on it.</param>
    /// <returns>Whether this is the first marker on the first marked member.</returns>
    internal bool IsFirstMarker(INamedTypeSymbol type, ISymbol member, INamedTypeSymbol marker)
    {
        foreach (var candidate in type.GetMembers())
        {
            foreach (var attribute in candidate.GetAttributes())
            {
                if (IsMarker(attribute))
                {
                    return SymbolEqualityComparer.Default.Equals(candidate, member)
                        && SymbolEqualityComparer.Default.Equals(attribute.AttributeClass, marker);
                }
            }
        }

        return false;
    }

    /// <summary>Reads a type and its base types.</summary>
    /// <param name="type">The type.</param>
    /// <param name="token">Cancels the read.</param>
    /// <returns>The file, or null if the type needs reflection.</returns>
    internal GeneratedFile? Read(INamedTypeSymbol type, CancellationToken token)
    {
        if (!CanName(type))
        {
            return null;
        }

        var owner = type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
        if (!TryAddMembers(type, owner, token))
        {
            return null;
        }

        var name = type.ToDisplayString().Replace("@", string.Empty);

        // A type marked for both package families gets one file for each.
        var isReactive = _library.EndsWith(".Reactive", StringComparison.Ordinal);
        var identifier = isReactive ? $"{ToIdentifier(name)}_Reactive" : ToIdentifier(name);
        var hintName = isReactive ? $"{name}.Reactive.Tracking.g.cs" : $"{name}.Tracking.g.cs";
        return new(hintName, Write(owner, identifier));
    }

    /// <summary>Checks the parts of a named type's name: itself, the types around it and its type arguments.</summary>
    /// <param name="type">The type.</param>
    /// <returns>Whether every part can be written.</returns>
    private static bool AreNameablePartsOf(INamedTypeSymbol type)
    {
        if (IsObsolete(type) || (type.ContainingType is { } outer && !IsNameable(outer)))
        {
            return false;
        }

        foreach (var argument in type.TypeArguments)
        {
            if (!IsNameable(argument))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Checks whether using a symbol would raise an obsolete warning.</summary>
    /// <param name="symbol">The symbol.</param>
    /// <returns>Whether it is obsolete.</returns>
    private static bool IsObsolete(ISymbol symbol)
    {
        foreach (var attribute in symbol.GetAttributes())
        {
            if (attribute.AttributeClass!.ToDisplayString() == "System.ObsoleteAttribute")
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Checks whether a constant can be written out in source. Enum values are written as their number.</summary>
    /// <param name="constant">The constant.</param>
    /// <returns>Whether it is a finite number, text, a Boolean, an enum value or null.</returns>
    private static bool IsWritable(TypedConstant constant) =>
        constant.Kind is TypedConstantKind.Primitive or TypedConstantKind.Enum
        && constant.Value switch
        {
            double number => !double.IsNaN(number) && !double.IsInfinity(number),
            float number => !float.IsNaN(number) && !float.IsInfinity(number),
            _ => true,
        };

    /// <summary>Writes a constant, cast so that it boxes as its declared type.</summary>
    /// <param name="constant">The constant.</param>
    /// <returns>The expression.</returns>
    private static string WriteConstant(TypedConstant constant)
    {
        if (constant.Value is not { } value)
        {
            return "null";
        }

        var type = constant.Type!.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
        return $"({type})({SymbolDisplay.FormatPrimitive(value, quoteStrings: true, useHexadecimalNumbers: false)})";
    }

    /// <summary>Checks whether an attribute class derives from <c>DefaultValueAttribute</c>.</summary>
    /// <param name="type">The attribute class.</param>
    /// <returns>Whether it does.</returns>
    private static bool DerivesFromDefaultValue(INamedTypeSymbol type)
    {
        for (var current = type.BaseType; current is not null; current = current.BaseType)
        {
            if (current.ToDisplayString() == DefaultValueName)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Checks that generated code can refer to a type by name.</summary>
    /// <param name="type">The type.</param>
    /// <returns>Whether the type is a visible, non-generic class that can be named in any file.</returns>
    private bool CanName(INamedTypeSymbol type)
    {
        for (var current = type; current is not null; current = current.ContainingType)
        {
            if (current.IsGenericType || current.IsFileLocal || IsObsolete(current))
            {
                return false;
            }
        }

        return type.TypeKind == TypeKind.Class && IsVisible(type);
    }

    /// <summary>Adds the entries for the public properties and events of a type and its base types.</summary>
    /// <param name="type">The type.</param>
    /// <param name="owner">The full name of the type.</param>
    /// <param name="token">Cancels the read.</param>
    /// <returns>False if a member needs reflection.</returns>
    private bool TryAddMembers(INamedTypeSymbol type, string owner, CancellationToken token)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        for (var current = type; current is not null; current = current.BaseType)
        {
            token.ThrowIfCancellationRequested();
            foreach (var member in current.GetMembers())
            {
                // Any member the generated code can see hides a base member of the same name, whatever its kind.
                var isNew = IsVisible(member) && seen.Add(member.Name);
                if (member is IPropertySymbol or IEventSymbol
                    && member.DeclaredAccessibility == Accessibility.Public
                    && !TryAdd(member, owner, isNew))
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>Adds the entries for a member, if it carries any attributes.</summary>
    /// <param name="member">The member.</param>
    /// <param name="owner">The full name of the type being read.</param>
    /// <param name="isNew">Whether no more derived type has a member of this name.</param>
    /// <returns>False if the member needs reflection.</returns>
    private bool TryAdd(ISymbol member, string owner, bool isNew)
    {
        foreach (var attribute in member.GetAttributes())
        {
            if (!IsMarker(attribute))
            {
                continue;
            }

            // Reflection has its own rules for which attributes an override inherits, so leave those types to it.
            if (!isNew || member.IsStatic || member.IsOverride || IsObsolete(member))
            {
                return false;
            }

            var added = member is IPropertySymbol property
                ? TryAddProperty(property, owner, attribute.AttributeClass!.Name)
                : TryAddEvent((IEventSymbol)member, owner, attribute.AttributeClass!.Name);
            if (!added)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Adds an identifier or a saved property.</summary>
    /// <param name="property">The property.</param>
    /// <param name="owner">The full name of the type being read.</param>
    /// <param name="marker">The attribute name.</param>
    /// <returns>False if the property needs reflection.</returns>
    private bool TryAddProperty(IPropertySymbol property, string owner, string marker)
    {
        if (property.IsIndexer || property.RefKind != RefKind.None || property.GetMethod is not { } getter || !IsVisible(getter))
        {
            return false;
        }

        var access = $"(({owner})target).@{property.Name}";
        if (marker == IdMarker)
        {
            // Two identifiers are an error, which the tracker reports when it reads the type by reflection.
            var isOnlyId = _state.ReadId is null;
            _state = _state with { ReadId = $"static target => ((object?){access})?.ToString()" };
            return isOnlyId;
        }

        return CanWrite(property) && TryWriteProperty(property, access);
    }

    /// <summary>Checks that generated code can set a property from a boxed value.</summary>
    /// <param name="property">The property.</param>
    /// <returns>Whether it has a usable setter and type.</returns>
    private bool CanWrite(IPropertySymbol property) =>
        property.SetMethod is { IsInitOnly: false } setter && IsVisible(setter) && !property.Type.IsRefLikeType && IsNameable(property.Type) && IsVisible(property.Type);

    /// <summary>Writes the entry for a saved property.</summary>
    /// <param name="property">The property.</param>
    /// <param name="access">The expression that reaches it.</param>
    /// <returns>False if its default needs reflection.</returns>
    private bool TryWriteProperty(IPropertySymbol property, string access)
    {
        if (!TryWriteDefault(property, out var defaultValue))
        {
            return false;
        }

        // typeof cannot name a nullable reference type, so only its type arguments keep their annotations there.
        var type = property.Type.ToDisplayString(_annotatedFormat);
        var typeOf = property.Type.WithNullableAnnotation(NullableAnnotation.None).ToDisplayString(_annotatedFormat);
        _ = _properties
            .Append("                    new(\"").Append(property.Name).Append("\", typeof(").Append(typeOf).Append("), static target => ").Append(access)
            .Append(", static (target, value) => ").Append(access).Append(" = (").Append(type).Append(")value!, ").Append(defaultValue).Append("),\n");
        return true;
    }

    /// <summary>Adds an event.</summary>
    /// <param name="member">The event.</param>
    /// <param name="owner">The full name of the type being read.</param>
    /// <param name="marker">The attribute name.</param>
    /// <returns>False if the event needs reflection.</returns>
    private bool TryAddEvent(IEventSymbol member, string owner, string marker)
    {
        if (member.Type is not INamedTypeSymbol { DelegateInvokeMethod: { ReturnsVoid: true } invoke } || !IsVisible(member.Type) || !IsNameable(member.Type))
        {
            return false;
        }

        var parameters = new string[invoke.Parameters.Length];
        for (var index = 0; index < parameters.Length; index++)
        {
            if (invoke.Parameters[index].RefKind != RefKind.None || !IsNameable(invoke.Parameters[index].Type))
            {
                return false;
            }

            parameters[index] = $"argument{index}";
        }

        var type = member.Type.WithNullableAnnotation(NullableAnnotation.None).ToDisplayString(_annotatedFormat);
        _ = (marker == PersistMarker ? _persistEvents : _stopEvents)
            .Append("                    new(\"").Append(member.Name).Append("\", static (target, action) =>\n")
            .Append("                    {\n")
            .Append("                        var source = (").Append(owner).Append(")target;\n")
            .Append("                        var handler = new ").Append(type).Append("((").Append(string.Join(", ", parameters)).Append(") => action());\n")
            .Append("                        source.@").Append(member.Name).Append(" += handler;\n")
            .Append("                        return global::ReactiveUI.Primitives.Disposables.Scope.Create(() => source.@").Append(member.Name).Append(" -= handler);\n")
            .Append("                    }),\n");
        return true;
    }

    /// <summary>Writes a property's declared default.</summary>
    /// <param name="property">The property.</param>
    /// <param name="text">The two arguments that describe the default.</param>
    /// <returns>False if the default cannot be written as a constant.</returns>
    private bool TryWriteDefault(IPropertySymbol property, out string text)
    {
        text = "false, null";
        foreach (var attribute in property.GetAttributes())
        {
            // Reflection reads a derived attribute's value, which only running its constructor can tell.
            if (DerivesFromDefaultValue(attribute.AttributeClass!))
            {
                return false;
            }

            if (attribute.AttributeClass!.ToDisplayString() != DefaultValueName)
            {
                continue;
            }

            if (attribute.ConstructorArguments.Length != 1 || !IsWritableDefault(attribute.ConstructorArguments[0]))
            {
                return false;
            }

            text = $"true, {WriteConstant(attribute.ConstructorArguments[0])}";
        }

        return true;
    }

    /// <summary>Checks whether generated code can write a default value and name its type.</summary>
    /// <param name="constant">The value.</param>
    /// <returns>Whether it can.</returns>
    private bool IsWritableDefault(TypedConstant constant) =>
        IsWritable(constant) && IsNameable(constant.Type!) && IsVisible(constant.Type!);

    /// <summary>Checks whether an attribute is one of the tracker's.</summary>
    /// <param name="attribute">The attribute.</param>
    /// <returns>Whether it is.</returns>
    private bool IsMarker(AttributeData attribute) =>
        attribute.AttributeClass is { } type
        && Array.IndexOf(Markers, type.Name) >= 0
        && SymbolEqualityComparer.Default.Equals(type.ContainingNamespace, markers);

    /// <summary>Checks whether generated code may use a symbol.</summary>
    /// <param name="symbol">The symbol.</param>
    /// <returns>Whether it is visible throughout the user's assembly.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private bool IsVisible(ISymbol symbol) => compilation.IsSymbolAccessibleWithin(symbol, compilation.Assembly);

    /// <summary>Writes the file.</summary>
    /// <param name="owner">The full name of the type.</param>
    /// <param name="identifier">The type name as one identifier.</param>
    /// <returns>The source text.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private string Write(string owner, string identifier) =>
        string.Format(
            CultureInfo.InvariantCulture,
            """
            // <auto-generated/>
            #nullable enable

            namespace CrissCross.Generated
            {{
                /// <summary>Registers the settings accessors for one type.</summary>
                internal static class {0}_Tracking
                {{
                    /// <summary>Runs when the assembly loads.</summary>
                    {7}
                    {8}
                    [global::System.Runtime.CompilerServices.ModuleInitializer]
                    internal static void Register() =>
                        {1}.TrackedTypeRegistry.Register(typeof({2}), new(
                            {3},
                            new {1}.TrackedPropertyAccessor[]
                            {{
            {4}                }},
                            new {1}.TrackedEventAccessor[]
                            {{
            {5}                }},
                            new {1}.TrackedEventAccessor[]
                            {{
            {6}                }}));
                }}
            }}

            """,
            identifier,
            _library,
            owner,
            _state.ReadId ?? "null",
            _properties,
            _persistEvents,
            _stopEvents,
            GeneratedMemberAttributes.GeneratedCode(typeof(TrackedTypeGenerator)),
            GeneratedMemberAttributes.ExcludeFromCodeCoverage);
}
