
using Serialize.Linq.Interfaces;
using System;
using System.Reflection;

namespace Serialize.Linq.Extensions
{
    /// <summary>
    /// Type extension methods.
    /// </summary>
    internal static class TypeExtensions
    {
        /// <summary>
        /// Nullable bindingFlags wrapper on Type.GetMembers methods.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="bindingFlags"></param>
        /// <returns></returns>
        public static MemberInfo[] GetMembers(this Type type, BindingFlags? bindingFlags)
        {
            return bindingFlags.HasValue ? type.GetMembers(bindingFlags.Value) : type.GetMembers();
        }
        /// <summary>
        /// Nullable bindingFlags wrapper on Type.GetFields methods.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="bindingFlags"></param>
        /// <returns></returns>
        public static FieldInfo[] GetFields(this Type type, BindingFlags? bindingFlags)
        {
            return bindingFlags.HasValue ? type.GetFields(bindingFlags.Value) : type.GetFields();
        }
        /// <summary>
        /// Nullable bindingFlags wrapper on Type.GetProperties methods.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="bindingFlags"></param>
        /// <returns></returns>
        public static PropertyInfo[] GetProperties(this Type type, BindingFlags? bindingFlags)
        {
            return bindingFlags.HasValue ? type.GetProperties(bindingFlags.Value) : type.GetProperties();
        }
        /// <summary>
        /// Nullable bindingFlags wrapper on Type.GetMethods methods.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="bindingFlags"></param>
        /// <returns></returns>
        public static MethodInfo[] GetMethods(this Type type, BindingFlags? bindingFlags)
        {
            return bindingFlags.HasValue ? type.GetMethods(bindingFlags.Value) : type.GetMethods();
        }
        /// <summary>
        /// Nullable bindingFlags wrapper on Type.GetConstructors methods.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="bindingFlags"></param>
        /// <returns></returns>
        public static ConstructorInfo[] GetConstructors(this Type type, BindingFlags? bindingFlags)
        {
            return bindingFlags.HasValue ? type.GetConstructors(bindingFlags.Value) : type.GetConstructors();
        }

        private const BindingFlags privateMemberAccessFlags = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        // different from method/field/property as static ctor's should not be invoked manually
        private const BindingFlags privateConstructorAccessFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        public static BindingFlags? GetAccessibilitySettingsAsBindingFlags(this IMemberAccessibilitySettings memberAccessibilitySettings, MemberTypes memberTypes)
        {
            if (memberAccessibilitySettings.AllowPrivateFieldAccess && memberTypes.HasFlag(MemberTypes.Field))
            {
                return privateMemberAccessFlags;
            }

            if (memberAccessibilitySettings.AllowPrivatePropertyAccess && memberTypes.HasFlag(MemberTypes.Property))
            {
                return privateMemberAccessFlags;
            }

            if (memberAccessibilitySettings.AllowPrivateMethodAccess && memberTypes.HasFlag(MemberTypes.Method))
            {
                return privateMemberAccessFlags;
            }

            if (memberAccessibilitySettings.AllowPrivateConstructorAccess && memberTypes.HasFlag(MemberTypes.Constructor))
            {
                return privateConstructorAccessFlags;
            }

            return null;
        }
    }
}