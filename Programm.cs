using System.Globalization;
using System.Text;
using Microsoft.VisualBasic.FileIO;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
string path = Environment.GetEnvironmentVariable("SPARE_PARTS_FILE") ?? "LE.txt";
var encoding = Encoding.GetEncoding(1257);
var parts = LoadData(path, encoding);
Console.WriteLine($"Mällu loetud {parts.Count} varuosa.");

app.MapGet("/spare-parts", (string? name, string? sn, string? sort, int page = 1) =>
{
    const int pageSize = 30;
    if (page < 1 || page > int.MaxValue / pageSize)
        return Results.BadRequest(new { error = "page peab olema positiivne täisarv" });
    if (sort is not (null or "" or "price" or "-price" or "name" or "-name"))
        return Results.BadRequest(new { error = "Tundmatu sortimisväli" });
    IEnumerable<SparePart> query = parts;
    if (!string.IsNullOrWhiteSpace(name))
        query = query.Where(x => x.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
    if (!string.IsNullOrWhiteSpace(sn))
        query = query.Where(x => x.Sn.Contains(sn, StringComparison.OrdinalIgnoreCase));
    query = sort switch
    {
        "price" => query.OrderBy(x => x.Price),
        "-price" => query.OrderByDescending(x => x.Price),
        "name" => query.OrderBy(x => x.Name, StringComparer.OrdinalIgnoreCase),
        "-name" => query.OrderByDescending(x => x.Name, StringComparer.OrdinalIgnoreCase),
        _ => query
    };
    return Results.Json(query.Skip((page - 1) * pageSize).Take(pageSize).ToArray());
});
app.Run();

static List<SparePart> LoadData(string path, Encoding encoding)
{
    // Õpetaja LE.txt: jutumärkidega väljad, TAB, ilma päiseta.
    // 1. veerg: kood, 2. veerg: nimi, 11. veerg: hind (eeldus, vt README).
    var result = new List<SparePart>();
    using var parser = new TextFieldParser(path, encoding, true)
    {
        TextFieldType = FieldType.Delimited,
        HasFieldsEnclosedInQuotes = true,
        TrimWhiteSpace = false
    };
    parser.SetDelimiters("\t");
    var culture = CultureInfo.GetCultureInfo("et-EE");
    int errors = 0;
    while (!parser.EndOfData)
    {
        string[]? fields;
        try { fields = parser.ReadFields(); }
        catch (MalformedLineException) { errors++; continue; }
        if (fields is null || fields.Length < 11 ||
            !decimal.TryParse(fields[10].Trim(), NumberStyles.Number, culture, out var price))
        {
            errors++;
            continue;
        }
        result.Add(new SparePart(fields[0].Trim(), fields[1].Trim(), price));
    }
    if (errors > 0) Console.Error.WriteLine($"Vigaseid ridu: {errors}");
    if (result.Count == 0) throw new InvalidDataException("LE.txt ei sisalda loetavaid varuosi.");
    return result;
}

record SparePart(string Sn, string Name, decimal Price);
