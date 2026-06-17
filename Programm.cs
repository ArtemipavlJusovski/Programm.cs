using System.Globalization;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// ----------------------------
// 1. ANDMEDE MUDEL
// ----------------------------
public class SparePart
{
    public string Sn { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
}

// ----------------------------
// 2. ANDMED MÄLUS
// ----------------------------
List<SparePart> parts = LoadCsv("LE.txt");

// ----------------------------
// 3. ENDPOINT
// ----------------------------
app.MapGet("/spare-parts", (string? name, string? sn, string? sort, int page = 1) =>
{
    IEnumerable<SparePart> query = parts;

    // --------------------
    // FILTREERIMINE
    // --------------------
    if (!string.IsNullOrWhiteSpace(name))
        query = query.Where(x => x.Name.Contains(name, StringComparison.OrdinalIgnoreCase));

    if (!string.IsNullOrWhiteSpace(sn))
        query = query.Where(x => x.Sn.Contains(sn));

    // --------------------
    // SORTIMINE
    // --------------------
    if (!string.IsNullOrWhiteSpace(sort))
    {
        bool desc = sort.StartsWith("-");
        string field = sort.Trim('-');

        query = field switch
        {
            "price" => desc ? query.OrderByDescending(x => x.Price) : query.OrderBy(x => x.Price),
            "name"  => desc ? query.OrderByDescending(x => x.Name) : query.OrderBy(x => x.Name),
            _ => query
        };
    }

    // --------------------
    // PAGINATION
    // --------------------
    int pageSize = 30;

    query = query
        .Skip((page - 1) * pageSize)
        .Take(pageSize);

    return Results.Json(query);
});

// ----------------------------
// 4. CSV LOADER
// ----------------------------
List<SparePart> LoadCsv(string path)
{
    var list = new List<SparePart>();

    foreach (var line in File.ReadLines(path).Skip(1))
    {
        var parts = line.Split(';'); // võib olla ka ',' sõltuvalt failist

        list.Add(new SparePart
        {
            Sn = parts[0],
            Name = parts[1],
            Price = decimal.Parse(parts[2], CultureInfo.InvariantCulture)
        });
    }

    return list;
}

app.Run();
