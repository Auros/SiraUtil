using HarmonyLib;
using System;
using System.Linq;
using System.Runtime.CompilerServices;

namespace SiraUtil.Affinity
{
    /// <summary>
    /// An attribute for defining Affinity patch data.
    /// </summary>
    [JetBrains.Annotations.MeansImplicitUse]
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
    public class AffinityPatchAttribute : Attribute
    {
        internal Type? DeclaringType { get; }
        internal string? MethodName { get; }
        internal Type[]? ArgumentTypes { get; }
        internal MethodType MethodType { get; }
        internal ArgumentType[]? ArgumentVariations { get; }
        internal Type[]? GenericTypes { get; }

        internal bool Complete => DeclaringType != null && MethodName != null;

        /// <summary>
        /// The constructor for an Affinity patch.
        /// </summary>
        /// <param name="declaringType">The type that the method is on.</param>
        /// <param name="methodName">The name of the method.</param>
        /// <param name="methodType">The type of the method.</param>
        /// <param name="argumentVariations">The argument variations of the method.</param>
        /// <param name="argumentTypes">The argument types of the method (for overloads).</param>
        [Obsolete("Use the overload that has an explicit array for argumentTypes")]
        [OverloadResolutionPriority(-1)]
        public AffinityPatchAttribute(Type declaringType, string? methodName = null, AffinityMethodType methodType = AffinityMethodType.Normal, AffinityArgumentType[]? argumentVariations = null, params Type[]? argumentTypes)
        {
            if (methodType is not AffinityMethodType.Constructor and not AffinityMethodType.StaticConstructor && string.IsNullOrEmpty(methodName))
            {
                throw new ArgumentException($"Method name cannot be null or empty if the method type is not a constructor.", nameof(methodName));
            }

            MethodName = methodName;
            DeclaringType = declaringType;
            MethodType = (MethodType)methodType;

            if (argumentVariations is not null)
            {
                ArgumentVariations = [.. argumentVariations.Select(aat => (ArgumentType)aat)];
            }

            if (argumentTypes is not null && argumentTypes.Length != 0)
            {
                ArgumentTypes = argumentTypes;
            }
        }

        /// <summary>
        /// The constructor for an Affinity patch.
        /// </summary>
        /// <param name="declaringType">The type that the method is on.</param>
        /// <param name="methodName">The name of the method.</param>
        /// <param name="methodType">The type of the method.</param>
        /// <param name="argumentTypes">The argument types of the method (for overloads).</param>
        /// <param name="argumentVariations">The argument variations of the method.</param>
        [Obsolete("Use the overload that supports generic types")]
        [OverloadResolutionPriority(-1)]
        public AffinityPatchAttribute(Type declaringType, string? methodName, AffinityMethodType methodType, Type[]? argumentTypes, AffinityArgumentType[]? argumentVariations)
            : this(declaringType, methodName, methodType, argumentTypes, argumentVariations, null)
        {
        }

        /// <summary>
        /// The constructor for an Affinity patch.
        /// </summary>
        /// <param name="declaringType">The type that the method is on.</param>
        /// <param name="methodName">The name of the method.</param>
        /// <param name="methodType">The type of the method.</param>
        /// <param name="argumentTypes">The argument types of the method (for overloads).</param>
        /// <param name="argumentVariations">The argument variations of the method.</param>
        /// <param name="genericTypes">The generic types of the method.</param>
        public AffinityPatchAttribute(Type declaringType, string? methodName = null, AffinityMethodType methodType = AffinityMethodType.Normal, Type[]? argumentTypes = null, AffinityArgumentType[]? argumentVariations = null, Type[]? genericTypes = null)
        {
            if (methodType is not AffinityMethodType.Constructor and not AffinityMethodType.StaticConstructor && string.IsNullOrEmpty(methodName))
            {
                throw new ArgumentException($"Method name cannot be null or empty if the method type is not a constructor.", nameof(methodName));
            }

            if (methodType is not AffinityMethodType.Normal && genericTypes is not null)
            {
                throw new ArgumentException("Generic types are only supported on normal methods", nameof(genericTypes));
            }

            MethodName = methodName;
            DeclaringType = declaringType;
            MethodType = (MethodType)methodType;
            ArgumentTypes = argumentTypes;
            GenericTypes = genericTypes;

            if (argumentVariations is not null)
            {
                ArgumentVariations = [.. argumentVariations.Select(aat => (ArgumentType)aat)];
            }
        }

        /// <summary>
        /// Marks this as an affinity patch.
        /// </summary>
        public AffinityPatchAttribute()
        {
        }
    }
}