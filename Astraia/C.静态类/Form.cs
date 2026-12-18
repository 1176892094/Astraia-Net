// *********************************************************************************
// # Project: Astraia
// # Unity: 6000.3.5f1
// # Author: 云谷千羽
// # Version: 1.0.0
// # History: 2026-08-14 20:08:13
// # Recently: 2026-09-06 15:30:40
// # Copyright: 2024, 云谷千羽
// # Description: This is an automatically generated comment.
// *********************************************************************************

namespace Astraia;

internal static class Form
{
    public static void LoadDataTable(string path, List<(string, string[,])> items)
    {
        var temp = Path.Combine(Path.GetTempPath(), Path.GetFileName(path));
        File.Copy(path, temp, true);
        try
        {
            using var archive = ZipFile.OpenRead(temp);
            var sheetNames = ReadSheetNames(archive);
            var sharedStrings = ReadSharedStrings(archive);

            for (var i = 0; i < sheetNames.Count; i++)
            {
                using var stream = archive.GetEntry("xl/worksheets/sheet{0}.xml".Format(i + 1))!.Open();
                items.Add(ReadSheet(stream, sheetNames[i], sharedStrings));
            }
        }
        finally
        {
            File.Delete(temp);
        }
    }

    private static List<string> ReadSheetNames(ZipArchive archive)
    {
        var result = new List<string>();
        using var stream = archive.GetEntry("xl/workbook.xml")!.Open();
        using var reader = XmlReader.Create(stream);
        while (reader.Read())
        {
            if (reader.NodeType == XmlNodeType.Element && reader.Name == "sheet")
            {
                result.Add(reader.GetAttribute("name"));
            }
        }

        return result;
    }

    private static List<string> ReadSharedStrings(ZipArchive archive)
    {
        var result = new List<string>(1024);
        using var stream = archive.GetEntry("xl/sharedStrings.xml")!.Open();
        using var reader = XmlReader.Create(stream);
        while (reader.Read())
        {
            if (reader.NodeType == XmlNodeType.Element && reader.Name == "si")
            {
                var builder = new StringBuilder();

                using var subtree = reader.ReadSubtree();
                while (subtree.Read())
                {
                    if (subtree.NodeType == XmlNodeType.Element && subtree.Name == "t")
                    {
                        builder.Append(subtree.ReadElementContentAsString());
                    }
                }

                result.Add(builder.ToString());
            }
        }

        return result;
    }

    private static (string, string[,]) ReadSheet(Stream stream, string sheetName, List<string> sharedStrings)
    {
        var maxY = 0;
        var maxX = 0;
        string[,] sheetData = null;
        using (var reader = XmlReader.Create(stream))
        {
            while (reader.Read())
            {
                if (reader.NodeType == XmlNodeType.Element)
                {
                    if (reader.Name == "dimension" && sheetData == null)
                    {
                        var dimension = reader.GetAttribute("ref");
                        if (!string.IsNullOrEmpty(dimension))
                        {
                            var index = dimension.IndexOf(':');
                            var count = index == -1 ? dimension : dimension.Substring(index + 1);
                            maxX = GetXIndex(count) + 1;
                            maxY = GetYIndex(count);
                        }

                        sheetData = new string[maxX, maxY];
                    }

                    if (reader.Name == "c")
                    {
                        var r = reader.GetAttribute("r");
                        var t = reader.GetAttribute("t");
                        var x = GetXIndex(r);
                        var y = GetYIndex(r) - 1;

                        var value = string.Empty;
                        if (!reader.IsEmptyElement)
                        {
                            using var subtree = reader.ReadSubtree();
                            while (subtree.Read())
                            {
                                if (subtree.NodeType == XmlNodeType.Element && subtree.Name == "v")
                                {
                                    value = subtree.ReadElementContentAsString();
                                    break;
                                }
                            }
                        }

                        if (t == "s" && int.TryParse(value, out var index))
                        {
                            value = sharedStrings[index];
                        }

                        if (sheetData != null)
                        {
                            sheetData[x, y] = value;
                        }
                    }
                }
            }
        }

        return (sheetName, sheetData);
    }

    private static int GetXIndex(string reason)
    {
        var x = 0;
        foreach (var c in reason)
        {
            if (char.IsLetter(c))
            {
                x = x * 26 + (c - 'A') + 1;
            }
        }

        return x - 1;
    }

    private static int GetYIndex(string reason)
    {
        var y = 0;
        foreach (var c in reason)
        {
            if (char.IsDigit(c))
            {
                y = y * 10 + c - '0';
            }
        }

        return y;
    }

    public static object Convert(string reason, Type item)
    {
        if (item == typeof(string))
        {
            return reason;
        }

        if (string.IsNullOrEmpty(reason))
        {
            if (item.IsValueType)
            {
                return Activator.CreateInstance(item);
            }

            return string.Empty;
        }

        if (item.IsEnum)
        {
            return Enum.Parse(item, reason, true);
        }

        if (item.IsPrimitive)
        {
            return System.Convert.ChangeType(reason, item);
        }

        if (item.IsArray)
        {
            var splits = reason.Split(';');
            var source = item.GetElementType()!;
            var result = Array.CreateInstance(source, splits.Length);
            for (var i = 0; i < splits.Length; i++)
            {
                result.SetValue(Convert(splits[i], source), i);
            }

            return result;
        }
        else
        {
            var splits = reason.Split(',');
            var fields = item.GetFields(Find.Instance);
            var result = Activator.CreateInstance(item);
            for (var i = 0; i < splits.Length; i++)
            {
                fields[i].SetValue(result, Convert(splits[i], fields[i].FieldType));
            }

            return result;
        }
    }
}