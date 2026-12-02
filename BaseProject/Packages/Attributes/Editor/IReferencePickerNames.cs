using System;

namespace Base.AttributesPackage.Editor
{
    /// <summary>
    /// Names the types a <see cref="ReferencePickerAttribute"/> field offers in words a designer reads, for every type
    /// derived from <see cref="BaseType"/>. Without one the picker lists each type by namespace and class name. A
    /// project adds one class per base type; it is found by itself.
    /// </summary>
    public interface IReferencePickerNames
    {
        /// <summary>The base type whose implementations this names, including types derived from them.</summary>
        Type BaseType { get; }

        /// <summary>
        /// The menu path of <paramref name="type"/> in the picker, groups split by slashes, like "Score/Mood Streak".
        /// Null keeps the default path.
        /// </summary>
        /// <param name="type">An implementation the picker offers.</param>
        /// <returns>The path, or null.</returns>
        string GetPath(Type type);

        /// <summary>
        /// One plain sentence on what <paramref name="type"/> does, shown after its name in the picker, where the
        /// search finds it too, and as the tooltip of a picked one. Null or empty for none.
        /// </summary>
        /// <param name="type">An implementation the picker offers.</param>
        /// <returns>The sentence, or null.</returns>
        string GetDescription(Type type);
    }
}