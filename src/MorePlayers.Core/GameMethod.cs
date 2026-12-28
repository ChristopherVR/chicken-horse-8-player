using System;
using System.Reflection;

namespace MorePlayers.Core
{
    /// <summary>Names a method in the game, including the kinds that the compiler gives a name of its own.</summary>
    public sealed class GameMethod : IEquatable<GameMethod>
    {
        private const string GetterPrefix = "get_";
        private const string IteratorClassFormat = "<{0}>d__";
        private const string IteratorBody = "MoveNext";

        private GameMethod(string type, string name, string iteratorClassPrefix = null)
        {
            Type = type;
            Name = name;
            IteratorClassPrefix = iteratorClassPrefix;
        }

        /// <summary>Full name of the class.</summary>
        public string Type { get; }

        /// <summary>Name of the method as compiled.</summary>
        public string Name { get; }

        /// <summary>Start of the name of the nested class that has the method, or null when the class itself has it.</summary>
        public string IteratorClassPrefix { get; }

        public static GameMethod Named(string type, string name) => new GameMethod(type, name);

        public static GameMethod Constructor(string type) => new GameMethod(type, ConstructorInfo.ConstructorName);

        public static GameMethod Getter(string type, string property) => new GameMethod(type, GetterPrefix + property);

        /// <summary>The body of a method that uses yield, which the compiler moves to a class of its own.</summary>
        public static GameMethod Iterator(string type, string name) =>
            new GameMethod(type, IteratorBody, string.Format(IteratorClassFormat, name));

        public bool Equals(GameMethod other) =>
            other != null && (Type, Name, IteratorClassPrefix).Equals((other.Type, other.Name, other.IteratorClassPrefix));

        public override bool Equals(object obj) => Equals(obj as GameMethod);

        public override int GetHashCode() => (Type, Name, IteratorClassPrefix).GetHashCode();

        public override string ToString() => $"{Type}.{IteratorClassPrefix}{Name}";
    }
}
