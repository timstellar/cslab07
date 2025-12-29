using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;
using AnimalsLib;

// See https://aka.ms/new-console-template for more information

class Program
{
    static void Main()
    {
        var asm = typeof(Animal).Assembly;
        var types = asm.GetTypes().Where(t => t.Namespace == "AnimalsLib").OrderBy(t => t.Name).ToList();

        var doc = new XDocument(new XElement("AnimalsDiagram"));
        doc.Declaration = new XDeclaration("1.0", "utf-8", null);

        var root = doc.Root!;

        // Enums
        var enums = types.Where(t => t.IsEnum).ToList();
        var enumsNode = new XElement("Enums");
        foreach (var e in enums)
        {
            var enumNode = new XElement("Enum",
                new XAttribute("Name", e.Name)
            );
            foreach (var name in Enum.GetNames(e))
                enumNode.Add(new XElement("Member", new XAttribute("Name", name)));
            enumsNode.Add(enumNode);
        }
        root.Add(enumsNode);

        // Classes and abstract classes
        var classes = types.Where(t => t.IsClass).ToList();
        var classesNode = new XElement("Classes");

        foreach (var c in classes)
        {
            var kind = c.IsAbstract ? "AbstractClass" : "Class";
            var classNode = new XElement("Type",
                new XAttribute("Name", c.Name),
                new XAttribute("Kind", kind)
            );

            // Base type
            if (c.BaseType != null && c.BaseType != typeof(object))
                classNode.Add(new XElement("BaseType", c.BaseType.Name));

            // Custom attributes (Comment)
            var commentAttr = c.GetCustomAttribute<CommentAttribute>();
            if (commentAttr != null)
            {
                classNode.Add(new XElement("Comment", commentAttr.Comment));
            }

            // Properties
            var props = c.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
            var propsNode = new XElement("Properties");
            foreach (var p in props)
            {
                propsNode.Add(new XElement("Property",
                    new XAttribute("Name", p.Name),
                    new XAttribute("Type", p.PropertyType.Name)));
            }
            classNode.Add(propsNode);

            // Methods (including constructors)
            var methodsNode = new XElement("Methods");

            // Constructors
            var ctors = c.GetConstructors(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
            foreach (var ctor in ctors)
            {
                var ctorNode = new XElement("Constructor", new XAttribute("Name", c.Name));
                var ps = ctor.GetParameters();
                foreach (var p in ps)
                    ctorNode.Add(new XElement("Param", new XAttribute("Name", p.Name), new XAttribute("Type", p.ParameterType.Name)));
                methodsNode.Add(ctorNode);
            }

            // Other methods
            var methods = c.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Where(m => !m.IsSpecialName);
            foreach (var m in methods)
            {
                var mNode = new XElement("Method",
                    new XAttribute("Name", m.Name),
                    new XAttribute("ReturnType", m.ReturnType.Name)
                );
                foreach (var p in m.GetParameters())
                    mNode.Add(new XElement("Param", new XAttribute("Name", p.Name), new XAttribute("Type", p.ParameterType.Name)));
                methodsNode.Add(mNode);
            }

            classNode.Add(methodsNode);

            classesNode.Add(classNode);
        }

        root.Add(classesNode);

        // Save into the app base directory for predictability (bin folder for the built app)
        var outPath = Path.Combine(AppContext.BaseDirectory, "AnimalsDiagram.xml");
        doc.Save(outPath);

        Console.WriteLine($"Generated XML at: {outPath}");
    }
}
