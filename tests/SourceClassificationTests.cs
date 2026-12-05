using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

// Arguments: picker DLL, game assembly, game Managed directory, fixture data directory, real game data directory.
internal static class SourceClassificationTests
{
    private static void Check(bool success, string message)
    {
        if (!success) throw new InvalidOperationException(message);
        Console.WriteLine("PASS " + message);
    }

    public static void Main(string[] args)
    {
        AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs e)
        {
            string name = new AssemblyName(e.Name).Name;
            if (name == "Assembly-CSharp") return Assembly.LoadFrom(args[1]);
            foreach (string directory in new[] { Path.GetDirectoryName(args[1]), args[2] })
            {
                string path = Path.Combine(directory, name + ".dll");
                if (File.Exists(path)) return Assembly.LoadFrom(path);
            }
            return null;
        };
        Assembly game = Assembly.LoadFrom(args[1]);
        Assembly picker = Assembly.LoadFrom(args[0]);
        Type catalog = picker.GetType("AbnormalityCatalog", true);
        MethodInfo read = catalog.GetMethod("ReadModSources", BindingFlags.Static | BindingFlags.NonPublic);
        MethodInfo add = catalog.GetMethod("AddEntry", BindingFlags.Static | BindingFlags.NonPublic);

        string data = args[3];
        WriteList(Path.Combine(data, @"Managed\BaseMod\BaseList.txt"), 100001);
        WriteList(Path.Combine(data, @"BaseMods\Imported\Creature\CreatureList\definitions.TXT"), 100001, 11240715);
        WriteList(Path.Combine(data, @"BaseMods\Another\Creature\CreatureList\extra.xml"), 156725);
        var sources = (Dictionary<long, string>)read.Invoke(null, new object[] { data, null });
        Check(sources.Count == 2 && sources[11240715] == "Imported" && sources[156725] == "Another",
            "relocated data directory, empty loader directory list, TXT and XML definitions");
        Check(!sources.ContainsKey(100001), "native number protected from a third-party collision");

        string external = Path.Combine(data, "ExternalMod");
        WriteList(Path.Combine(external, @"Creature\CreatureList\extra.xml"), 223344);
        sources = (Dictionary<long, string>)read.Invoke(null, new object[] { data, new[] { new DirectoryInfo(external) } });
        Check(sources.ContainsKey(11240715) && sources[223344] == "ExternalMod", "partial loader list and installed directories are combined");

        var realSources = (Dictionary<long, string>)read.Invoke(null, new object[] { args[4], null });
        Console.WriteLine("Installed Mod definition IDs discovered: " + realSources.Count);
        Type infoType = game.GetType("CreatureTypeInfo", true);
        Type entryType = picker.GetType("AbnormalityEntry", true);
        IList rows = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(entryType));
        object seen = Activator.CreateInstance(typeof(Dictionary<,>).MakeGenericType(infoType, entryType));
        object original = NewInfo(infoType, 100001);
        object imported = NewInfo(infoType, 100001);
        object numericMod = NewInfo(infoType, 11240715);
        add.Invoke(null, new object[] { rows, seen, sources, original, null, null });
        add.Invoke(null, new object[] { rows, seen, sources, imported, null, null });
        add.Invoke(null, new object[] { rows, seen, sources, numericMod, null, null });
        FieldInfo resolver = catalog.GetField("InitWithPackageId", BindingFlags.Static | BindingFlags.NonPublic);
        MethodInfo init = (MethodInfo)resolver.GetValue(null);
        object packageId = init == null ? new object() : Activator.CreateInstance(init.GetParameters()[0].ParameterType, new object[] { "pkg", 100001L });
        add.Invoke(null, new object[] { rows, seen, sources, imported, packageId, "pkg" });
        add.Invoke(null, new object[] { rows, seen, sources, imported, null, null });
        Check(rows.Count == 3 && !(bool)entryType.GetField("IsMod").GetValue(rows[0]), "distinct native entry survives the shared numeric ID");
        Check((string)entryType.GetField("Source").GetValue(rows[1]) == "pkg"
            && (bool)entryType.GetField("IsMod").GetValue(rows[1])
            && ReferenceEquals(entryType.GetField("PackageId").GetValue(rows[1]), packageId),
            "duplicate upgraded to its qualified source and selection ID");
        Check((bool)entryType.GetField("IsMod").GetValue(rows[2])
            && (string)entryType.GetField("Source").GetValue(rows[2]) == "Imported", "numeric-only mod remains selectable from its own category");
        Console.WriteLine("Package-qualified selection API detected: " + (init != null));
    }

    private static object NewInfo(Type infoType, long id)
    {
        object info = System.Runtime.Serialization.FormatterServices.GetUninitializedObject(infoType);
        infoType.GetField("id").SetValue(info, id);
        FieldInfo field = infoType.GetField("dataTable");
        object table = Activator.CreateInstance(field.FieldType);
        field.SetValue(info, table);
        IDictionary lists = (IDictionary)table.GetType().GetField("dictionary").GetValue(table);
        foreach (string key in new[] { "codeNo", "name", "riskLevel" })
        {
            lists.Add(key, Activator.CreateInstance(infoType.GetNestedType("CreatureDataList")));
        }
        return info;
    }

    private static void WriteList(string path, params long[] ids)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        using (var file = new StreamWriter(path))
        {
            file.WriteLine("<creature_list>");
            foreach (long id in ids) file.WriteLine("<creature id=\"{0}\"/>", id);
            file.WriteLine("</creature_list>");
        }
    }
}
