using System;
using System.Collections.Generic;
using Base.AttributesPackage.Editor.Core;
using Base.UtilityPackage.Logging;
using UnityEditor;
using UnityEngine;

namespace Base.AttributesPackage.Editor.Drawers
{
    /// <summary>
    /// The words the reference picker shows for a type: the project's <see cref="IReferencePickerNames"/> for its base
    /// type, or the namespace and class name without one.
    /// </summary>
    internal static class ReferencePickerNames
    {
        private const string DescriptionSeparator = ": ";
        private const char PathLookalike = '\u2215';
        private const char PathSeparator = '/';

        private static List<IReferencePickerNames> _providers;

        /// <summary>The picker entry of <paramref name="type"/>: its path, then its sentence when it has one.</summary>
        /// <param name="type">An implementation the picker offers.</param>
        /// <returns>The entry, with slashes in the sentence swapped for a lookalike so they make no groups.</returns>
        internal static string EntryFor(Type type)
        {
            string description = DescriptionOf(type);

            return string.IsNullOrEmpty(description)
                ? PathOf(type)
                : PathOf(type) + DescriptionSeparator + description.Replace(PathSeparator, PathLookalike);
        }

        /// <summary>The button of a picked <paramref name="type"/>: its name, with its sentence as tooltip.</summary>
        /// <param name="type">The picked implementation.</param>
        /// <returns>The content of the picker button.</returns>
        internal static GUIContent ContentFor(Type type)
        {
            string path = PathOf(type);
            int separator = path.LastIndexOf(PathSeparator);
            string name = separator < 0
                ? path
                : path.Substring(separator + 1);

            return new GUIContent(name, DescriptionOf(type));
        }

        private static string PathOf(Type type) => Find(type)?.GetPath(type) ?? ManagedReferenceTypes.LabelFor(type);

        private static string DescriptionOf(Type type) => Find(type)?.GetDescription(type);

        // The provider for the most derived base type wins, so a project can name a subfamily differently.
        private static IReferencePickerNames Find(Type type)
        {
            _providers ??= Collect();

            IReferencePickerNames best = null;

            foreach (IReferencePickerNames provider in _providers)
            {
                if (provider.BaseType == null
                    || !provider.BaseType.IsAssignableFrom(type))
                    continue;

                if (best == null
                    || best.BaseType.IsAssignableFrom(provider.BaseType))
                    best = provider;
            }

            return best;
        }

        private static List<IReferencePickerNames> Collect()
        {
            List<IReferencePickerNames> providers = new();

            foreach (Type type in TypeCache.GetTypesDerivedFrom<IReferencePickerNames>())
            {
                if (type.IsAbstract
                    || type.IsInterface
                    || type.GetConstructor(Type.EmptyTypes) == null)
                    continue;

                // Project code, so one that throws must not take the picker down with it.
                try
                {
                    providers.Add((IReferencePickerNames)Activator.CreateInstance(type));
                }
                catch (Exception exception)
                {
                    CustomLogger.LogError($"Could not create {type.Name} for the reference picker: "
                        + (exception.InnerException?.Message ?? exception.Message), null);
                }
            }

            return providers;
        }
    }
}