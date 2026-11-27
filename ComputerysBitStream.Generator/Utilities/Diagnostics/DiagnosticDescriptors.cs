using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace ComputerysBitStream.Generator.Diagnostics;

internal readonly record struct DiagnosticValueType(
    DiagnosticDescriptor Descriptor,
    ValueTypeLocation? Location,
    params object?[] MessageArgs
) {
    public Diagnostic ToDiagnostic() => Diagnostic.Create(Descriptor, Location?.ToLocation(), MessageArgs);

    public static bool HasErrors(IEnumerable<DiagnosticValueType> diagnostics) => diagnostics.Any(static diagnostic => diagnostic.Descriptor.DefaultSeverity == DiagnosticSeverity.Error);
}

internal static class DiagnosticDescriptors {
    public static readonly DiagnosticDescriptor DuplicateRole = new DiagnosticDescriptor(
        "CBS001",
        "Multiple methods with the same role",
        "Role '{0}' is defined by more than one [BitStreamPrimitiveMethod] on this primitive",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor DuplicateIncludedPrimitive = new DiagnosticDescriptor(
        "CBS002",
        "Multiple included primitives for the same extension class",
        "Settings interface lists primitive extension '{0}' more than once",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor MultipleGlobalSettings = new DiagnosticDescriptor(
        "CBS003",
        "Multiple global settings",
        "Assembly defines global settings more than once ({0}). Remove duplicate [BitStreamDefaultSettings] attributes or merge the interfaces into one definition.",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor InvalidSettingsInterface = new DiagnosticDescriptor(
        "CBS004",
        "Invalid settings interface",
        "Type '{0}' is not a settings interface. Add [BitStreamSettings].",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor InvalidSettingType = new DiagnosticDescriptor(
        "CBS005",
        "Invalid setting type",
        "Type '{0}' included in settings has none of [BitStreamPrimitive], [BitStreamStruct], or [BitStreamProxyStruct]. Add one of these attributes to register the type as a serializer.",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor NoPrimitiveMethods = new DiagnosticDescriptor(
        "CBS006",
        "No primitive methods on BitStreamPrimitive class",
        "Class '{0}' has [BitStreamPrimitive] but no methods marked with [BitStreamPrimitiveMethod]",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor MethodNotPublicStatic = new DiagnosticDescriptor(
        "CBS007",
        "[BitStreamPrimitiveMethod] must be public static",
        "Method '{0}' marked with [BitStreamPrimitiveMethod] must be public and static",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor InvalidFixedSize = new DiagnosticDescriptor(
        "CBS008",
        "Invalid fixed size in BitStreamFixedSizePrimitive",
        "Size '{0}' in [BitStreamFixedSizePrimitive] must be greater than 0",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor TypeMustBeStatic = new DiagnosticDescriptor(
        "CBS009",
        "Type must be static",
        "Type '{0}' marked with [{1}] must be static",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor InvalidPrimitiveMethodSignature = new DiagnosticDescriptor(
        "CBS010",
        "Invalid primitive method signature",
        "Method '{0}' marked with [BitStreamPrimitiveMethod({1})] does not match the expected signature: {2}",
        "BitStream",
        DiagnosticSeverity.Error,
        true,
        "Each BitStreamPrimitiveMethod role has a required signature. Copy the expected signature from the diagnostic and replace MethodName with your method name."
    );

    public static readonly DiagnosticDescriptor MemberSkipped = new DiagnosticDescriptor(
        "CBS011",
        "Struct member skipped",
        "Member '{0}' was skipped because its {1}",
        "BitStream",
        DiagnosticSeverity.Warning,
        true
    );

    public static readonly DiagnosticDescriptor ProxyStructNotStruct = new DiagnosticDescriptor(
        "CBS012",
        "[BitStreamProxyStruct] target is not a struct",
        "Type '{0}' specified in [BitStreamProxyStruct] is not a struct",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor MissingSizeRole = new DiagnosticDescriptor(
        "CBS013",
        "Missing BitStreamPrimitiveMethod(Size)",
        "Class '{0}' has [BitStreamPrimitive(VariableLength)] but no method marked with [BitStreamPrimitiveMethod(Size)]",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor TypeMustBePartial = new DiagnosticDescriptor(
        "CBS014",
        "Type must be partial",
        "Type '{0}' marked with [{1}] must be partial",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor MissingCompanionAttribute = new DiagnosticDescriptor(
        "CBS015",
        "Missing companion attribute on BitStreamPrimitive",
        "Class '{0}' marked with [BitStreamPrimitive({1})] must also have [{2}]",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor InvalidQuantizedBitRange = new DiagnosticDescriptor(
        "CBS016",
        "Invalid BitStreamQuantizedPrimitive bit range",
        "Minimum bits '{0}' and maximum bits '{1}' in [BitStreamQuantizedPrimitive] must satisfy 0 < minimum <= maximum",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor InvalidQuantizedBitCount = new DiagnosticDescriptor(
        "CBS017",
        "Invalid quantized bit count",
        "Bit count '{0}' on member '{1}' must be greater than 0",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor InvalidQuantizedMember = new DiagnosticDescriptor(
        "CBS018",
        "Invalid quantized member",
        "Quantized member '{0}' on member '{1}' must refer to an accessible const or static readonly member",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor InvalidSizeRole = new DiagnosticDescriptor(
        "CBS019",
        "BitStreamPrimitiveMethod(Size) on non-VariableLength primitive",
        "Method '{0}' marked with [BitStreamPrimitiveMethod(Size)] is only valid on VariableLength primitives",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor TypeMustBePublic = new DiagnosticDescriptor(
        "CBS020",
        "Type must be public",
        "Type '{0}' marked with [{1}] must be public",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor ConflictingStructMemberAttributes = new DiagnosticDescriptor(
        "CBS021",
        "Conflicting struct member attributes",
        "Member '{0}' cannot have both [BitStreamStructInclude] and [BitStreamStructIgnore]",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor DuplicateStructDefinition = new DiagnosticDescriptor(
        "CBS022",
        "Duplicate struct definition",
        "Struct '{0}' with alias '{1}' has more than one [BitStreamStruct] or [BitStreamProxyStruct] definition",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor DuplicatePrimitiveDefinition = new DiagnosticDescriptor(
        "CBS023",
        "Duplicate primitive definition",
        "Type '{0}' with alias '{1}' in namespace '{2}' has more than one [BitStreamPrimitive] definition",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor DuplicateIncludedStruct = new DiagnosticDescriptor(
        "CBS024",
        "Multiple included structs for the same type",
        "Settings interface lists struct type '{0}' more than once",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor DuplicateIncludedExternalStruct = new DiagnosticDescriptor(
        "CBS025",
        "Multiple included external structs for the same type",
        "Settings interface lists external struct type '{0}' more than once",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor DuplicateMemberSerializer = new DiagnosticDescriptor(
        "CBS026",
        "Multiple serializers on struct member",
        "Member '{0}' has more than one [BitStreamSerializer] attribute",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor ProxyMemberTypeMismatch = new DiagnosticDescriptor(
        "CBS027",
        "Proxy member type mismatch",
        "Proxy member '{0}' does not have the same type as the corresponding member on struct '{1}'",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor ProxyMemberNotOnTarget = new DiagnosticDescriptor(
        "CBS028",
        "Proxy member not on target struct",
        "Proxy member '{0}' has no corresponding member on struct '{1}'",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor InvalidAttributeArgument = new DiagnosticDescriptor(
        "CBS029",
        "Invalid attribute argument",
        "Argument '{0}' on [{1}] has an invalid value: '{2}'",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor CircularSettingsReference = new DiagnosticDescriptor(
        "CBS030",
        "Circular settings reference",
        "Settings interface '{0}' includes itself through inherited or nested settings interfaces and cannot be expanded",
        "BitStream",
        DiagnosticSeverity.Error,
        true,
        "A settings interface cannot reference itself directly or through another settings interface in its inheritance chain."
    );

    public static readonly DiagnosticDescriptor PrimitiveMethodCalledOutsidePrimitive = new DiagnosticDescriptor(
        "CBS031",
        "BitStream primitive method called outside primitive context",
        "BitStream primitive method '{0}' is only valid inside a type marked with [BitStreamPrimitive] or [BitStreamPrimitiveContext]",
        "BitStream",
        DiagnosticSeverity.Warning,
        true
    );

    public static readonly DiagnosticDescriptor MissingLengthPrefixHandler = new DiagnosticDescriptor(
        "CBS032",
        "Missing variable-length uint length-prefix handler for primitive",
        "Primitive '{0}' for '{1}' declares length-prefixed span/array methods but no variable-length uint length-prefix handler was found in settings. Length-prefixed methods were not generated.",
        "BitStream",
        DiagnosticSeverity.Info,
        true
    );

    public static readonly DiagnosticDescriptor MissingTryReadRole = new DiagnosticDescriptor(
        "CBS033",
        "Missing BitStreamPrimitiveMethod(TryRead)",
        "Class '{0}' has [BitStreamPrimitive(VariableLength)] but no method marked with [BitStreamPrimitiveMethod(TryRead)]",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor InvalidTryReadRole = new DiagnosticDescriptor(
        "CBS034",
        "BitStreamPrimitiveMethod(TryRead) on non-VariableLength primitive",
        "Method '{0}' marked with [BitStreamPrimitiveMethod(TryRead)] is only valid on VariableLength primitives",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor CyclicStructReference = new DiagnosticDescriptor(
        "CBS035",
        "Cyclic struct reference detected",
        "Struct '{0}' is nested inside itself through struct members and cannot be serialized",
        "BitStream",
        DiagnosticSeverity.Error,
        true,
        "A struct cannot contain a member whose type resolves back to the same struct, directly or through other struct members."
    );

    public static readonly DiagnosticDescriptor StructMemberNotSerializable = new DiagnosticDescriptor(
        "CBS036",
        "Struct member type not serializable",
        "Member '{0}' with type '{1}' could not be serialized using settings '{2}'. Fix errors on the nested struct type first.",
        "BitStream",
        DiagnosticSeverity.Error,
        true,
        "Nested struct resolution failed. Check diagnostics on the member's struct type for cyclic references, missing primitives, or members with no serializer."
    );

    public static readonly DiagnosticDescriptor StructNoSerializableMembers = new DiagnosticDescriptor(
        "CBS037",
        "Struct has no serializable members",
        "Struct '{0}' has no serializable members after skipping inaccessible or unsupported members",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor QuantizedPrimitiveNotInSettings = new DiagnosticDescriptor(
        "CBS038",
        "Quantized primitive not in settings",
        "Member '{0}' uses [BitStreamStructQuantized] but no Quantized serializer for type '{1}' is registered in settings. Register a Quantized primitive on your settings interface.",
        "BitStream",
        DiagnosticSeverity.Error,
        true,
        "Add a BitStreamPrimitive with Quantized serialization mode for the member type, then include it on your settings interface with [BitStreamSerializer]."
    );

    public static readonly DiagnosticDescriptor DuplicateAlias = new DiagnosticDescriptor(
        "CBS039",
        "Duplicate struct alias",
        "Struct alias '{0}' is already used by a primitive or another struct",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor InvalidStructMetadataSize = new DiagnosticDescriptor(
        "CBS040",
        "Invalid size in BitStreamStructMetadata",
        "Size '{0}' in [BitStreamStructMetadata] must be greater than 0 or -1 for variable-length structs",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor InaccessibleStructMember = new DiagnosticDescriptor(
        "CBS041",
        "Struct member is not accessible",
        "Member '{0}' cannot be serialized because it is not public. BitStream struct serializers only support public members.",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor VariableLengthPrimitiveNotInSettings = new DiagnosticDescriptor(
        "CBS042",
        "Variable-length primitive not in settings",
        "Member '{0}' uses [BitStreamStructVariableLength] but no variable-length serializer for type '{1}' is registered in settings. Register a variable-length primitive on your settings interface.",
        "BitStream",
        DiagnosticSeverity.Error,
        true,
        "Add a BitStreamPrimitive with VariableLength serialization mode for the member type, then include it on your settings interface with [BitStreamSerializer]."
    );

    public static readonly DiagnosticDescriptor DefaultPrimitiveNotInSettings = new DiagnosticDescriptor(
        "CBS043",
        "Default primitive not in settings",
        "Member type '{0}' has no fixed-size serializer registered in settings '{1}'. Register a fixed-size primitive on your settings interface, or mark the member with [BitStreamStructVariableLength] and register a variable-length primitive.",
        "BitStream",
        DiagnosticSeverity.Error,
        true,
        "Register a fixed-size BitStreamPrimitive for the member type on your settings interface. For variable-length encoding, add [BitStreamStructVariableLength] on the member and register a VariableLength primitive instead."
    );

    public static readonly DiagnosticDescriptor QuantizedPrimitiveRequiresAttribute = new DiagnosticDescriptor(
        "CBS044",
        "Quantized serializer requires [BitStreamStructQuantized]",
        "Member '{0}' of type '{1}' has a Quantized serializer in settings '{2}', but the member is missing [BitStreamStructQuantized]. Add the attribute or register a fixed-size serializer for this type.",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor ConflictingStructMemberSerializationAttributes = new DiagnosticDescriptor(
        "CBS045",
        "Conflicting struct member serialization attributes",
        "Member '{0}' cannot have both [BitStreamStructVariableLength] and [BitStreamStructQuantized]",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor MissingAttributeArgument = new DiagnosticDescriptor(
        "CBS046",
        "Missing attribute argument",
        "Argument '{0}' is required on [{1}]",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor CollectionMaxEntriesRequired = new DiagnosticDescriptor(
        "CBS047",
        "Array member requires a read limit",
        "Array member '{0}' must have [BitStreamStructCollectionMaxEntries] with one limit for each array dimension or jagged level",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor InvalidCollectionMaxEntries = new DiagnosticDescriptor(
        "CBS048",
        "Invalid array read limit count",
        "Array member '{0}' requires {1} max-read value(s) for its array shape, but the attribute supplied {2}",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor CollectionElementNotSerializable = new DiagnosticDescriptor(
        "CBS049",
        "Array element type not serializable",
        "Array member '{0}' has element type '{1}', which is not serializable using settings '{2}'",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor CollectionMissingLengthPrefixSupport = new DiagnosticDescriptor(
        "CBS050",
        "Array element serializer lacks length-prefixed support",
        "Array member '{0}' uses serializer '{1}', which must support span writes and array or span reads with a variable-length uint length prefix",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor CollectionAttributeOnNonArray = new DiagnosticDescriptor(
        "CBS051",
        "Array read-limit attribute requires an array",
        "Member '{0}' has [BitStreamStructCollectionMaxEntries] but its type is not an array",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor CollectionMaxEntriesNegative = new DiagnosticDescriptor(
        "CBS052",
        "Array read limits must be non-negative",
        "Array member '{0}' has a negative max-read limit in [BitStreamStructCollectionMaxEntries]",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor CollectionMaxEntriesProductOverflow = new DiagnosticDescriptor(
        "CBS053",
        "Array read limits exceed supported maximum",
        "Array member '{0}' max-read limits multiply to more than {1} elements, which is not supported",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor CollectionMissingSizeSupport = new DiagnosticDescriptor(
        "CBS054",
        "Array element serializer lacks Size support",
        "Array member '{0}' uses variable-length serializer '{1}', which must define a Size method",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );

    public static readonly DiagnosticDescriptor DuplicatePrimitiveTargetAndMode = new DiagnosticDescriptor(
        "CBS055",
        "Multiple included primitives for the same type and mode",
        "Settings interface lists more than one '{1}' serializer for type '{0}'",
        "BitStream",
        DiagnosticSeverity.Error,
        true
    );
}
