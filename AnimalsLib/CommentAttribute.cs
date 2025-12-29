using System;

namespace AnimalsLib
{
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class CommentAttribute : Attribute
    {
        public string Comment { get; }
        public CommentAttribute(string comment) => Comment = comment;
    }
}

