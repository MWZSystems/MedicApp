using System.Net;
using System.Text.RegularExpressions;

namespace MedicApp.Tests;

/// <summary>Diseño pedido por el usuario (2026-12-30): identidad rosa, sin botones que repitan el menú, un solo «Buscar» con «Limpiar» y tablas legibles.</summary>
public class ModernDesignTests
{
    private static readonly string App = FindApp();
    private static string Read(string path) => File.ReadAllText(Path.Combine(App, path));
    private static IEnumerable<(string Folder, string Name, string Text)> Views() =>
        Directory.EnumerateFiles(Path.Combine(App, "Views"), "*.cshtml", SearchOption.AllDirectories)
            .Select(x => (Path.GetFileName(Path.GetDirectoryName(x)!), Path.GetFileNameWithoutExtension(x), File.ReadAllText(x)));

    [Fact]
    public void La_plantilla_y_la_identidad_van_antes_de_lo_propio()
    {
        var layout = Read("Views/Shared/_Layout.cshtml");
        int At(string sheet) => layout.IndexOf("~/css/" + sheet, StringComparison.Ordinal);
        int[] order = [At("mwz-moderno.css"), At("identidad.css"), At("medicapp.css")];
        Assert.All(order, x => Assert.True(x > 0));
        Assert.Equal(order.Order(), order);
        Assert.Contains("PrimaryColor = \"#b5256f\"", layout);
        Assert.Contains("ActionColors = true", layout);
        Assert.Contains("MwzNavigation.Top", layout);
    }

    [Fact]
    public void Ningun_boton_repite_una_opcion_del_menu()
    {
        var menu = Regex.Matches(Read("Views/Shared/_Layout.cshtml"), "Option\\(\"\\w+\", \"(\\w+)\", \"(\\w+)\"").Select(x => x.Groups[2].Value + "/" + x.Groups[1].Value).Append("Home/Index").ToHashSet();
        Assert.True(menu.Count >= 12, "Opciones leídas del menú: " + menu.Count);
        var found = new List<string>();
        foreach (var view in Views())
        {
            foreach (Match link in Regex.Matches(view.Text, "<a\\b(?=[^>]*class=\"btn)([^>]*)>(.*?)</a>", RegexOptions.Singleline))
            {
                var tag = link.Groups[1].Value;
                string Part(string name, string other) => Regex.Match(tag, name + "=\"(\\w+)\"") is { Success: true } match ? match.Groups[1].Value : other;
                // Con un dato en la dirección abre algo concreto; «Volver», «Cancelar» y recargar la propia página no son atajos del menú.
                if (!tag.Contains("asp-action", StringComparison.Ordinal) || tag.Contains("asp-route-", StringComparison.Ordinal) || Regex.IsMatch(link.Groups[2].Value, "T\\[\"(BackHome|Cancel)\"\\]")) { continue; }
                var target = Part("asp-controller", view.Folder) + "/" + Part("asp-action", "");
                if (menu.Contains(target) && target != view.Folder + "/" + view.Name) { found.Add($"{view.Folder}/{view.Name}: {target}"); }
            }
        }
        Assert.True(found.Count == 0, "Botones que repiten el menú: " + string.Join(", ", found));
    }

    [Fact]
    public void Cada_boton_con_texto_lleva_icono()
    {
        var missing = Views().Where(x => x.Name != "_Pager").SelectMany(view => Regex.Matches(view.Text, "<(a|button)\\b(?=[^>]*class=\"btn[ \"])[^>]*>(.*?)</\\1>", RegexOptions.Singleline)
            .Where(x => !x.Groups[2].Value.Contains("<medic-icon", StringComparison.Ordinal)).Select(x => $"{view.Folder}/{view.Name}: {x.Groups[2].Value}")).ToList();
        Assert.True(missing.Count == 0, "Sin icono: " + string.Join(" | ", missing));
    }

    [Fact]
    public void Las_tablas_usan_el_marco_y_el_guion_comun()
    {
        var tables = Views().Sum(x => Regex.Count(x.Text, "<table\\b"));
        Assert.Equal(tables, Views().Sum(x => Regex.Count(x.Text, "<div class=\"table-responsive tabla-marco\"><table class=\"table table-hover tabla-ancha\">")));
        var script = Read("wwwroot/js/listas.js");
        foreach (var piece in new[] { "tabla-fija", "tabla-fichas", "dataset.columna", "\"role\", \"table\"", "medicapp-columnas:", "titles.join", "Escape", "event.defaultPrevented", ".inert" }) { Assert.Contains(piece, script); }
        Assert.Contains("~/js/listas.js", Read("Views/Shared/_Layout.cshtml"));
        // La pantalla completa tapa la barra (1020) y no los avisos (1035).
        Assert.InRange(int.Parse(Regex.Match(Read("wwwroot/css/medicapp.css"), "\\.lista-ampliada \\{[^}]*z-index: (\\d+)").Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture), 1021, 1034);
    }

    [Fact]
    public void Una_cita_sin_acciones_no_muestra_el_formulario()
    {
        // La lista siempre trae la opción vacía: sin otra, no hay nada que guardar.
        Assert.Contains("detailForm.hidden = action.options.length < 2;", Read("wwwroot/js/calendar.js"));
    }

    private static string FindApp()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            var app = Path.Combine(dir.FullName, "MedicApp");
            if (Directory.Exists(Path.Combine(app, "Views"))) { return app; }
        }
        throw new DirectoryNotFoundException("No se encontró MedicApp/Views.");
    }
}

public partial class HttpTests
{
    [Fact]
    public async Task Lists_SearchAndClearTogether_AndClearDropsEveryFilter()
    {
        await using var factory = Factory(); using var client = Client(factory);
        await LoginAsync(client, "doctor");
        async Task<string> Clear(string url)
        {
            var html = WebUtility.HtmlDecode(await client.GetStringAsync(url));
            var match = Regex.Match(html, "Buscar</button>\\s*<a href=\"([^\"]*)\" class=\"[^\"]*btn-secondary[^\"]*\">.*?Limpiar</a>", RegexOptions.Singleline);
            Assert.True(match.Success, url);
            return match.Groups[1].Value;
        }
        Assert.Equal("/Inventory?tamano=50", await Clear("/Inventory?buscar=x&active=all&stock=low&expiry=soon&pagina=2&tamano=50"));
        Assert.Equal("/Leaves", await Clear("/Leaves?buscar=x&state=2&from=2026-12-01&to=2026-12-31"));
        Assert.Equal("/Appointments/List", await Clear("/Appointments/List"));
        // Cada lista del expediente limpia lo suyo y conserva a la persona y a la otra lista.
        var person = fixture.EmployeeId.ToString(System.Globalization.CultureInfo.InvariantCulture);
        Assert.Equal($"/ClinicalRecords?personId={person}&filesbuscar=b", await Clear($"/ClinicalRecords?personId={person}&visitsbuscar=a&visitsfrom=2026-12-01&filesbuscar=b"));
        // Las fechas y la búsqueda viajan en el mismo formulario, con el periodo que se consulta.
        var leaves = WebUtility.HtmlDecode(await client.GetStringAsync("/Leaves?from=2026-12-01"));
        Assert.Matches("name=\"from\" value=\"2026-12-01\"", leaves);
        Assert.Matches("name=\"to\" value=\"2027-01-30\"", leaves);
        Assert.DoesNotContain("type=\"hidden\" name=\"from\"", leaves);
    }

    [Fact]
    public async Task RejectedCapture_KeepsSearchAndClearOnTheRecord()
    {
        await using var factory = Factory(); using var client = Client(factory);
        await LoginAsync(client, "doctor");
        await using var db = fixture.Medical();
        var item = new MedicApp.Models.Entities.StockItem { Code = "SHOWAT-1", Name = "Insumo ficticio", Unit = "pieza", UpdatedById = "doctor" };
        db.StockItems.Add(item); await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        var id = item.Id.ToString(System.Globalization.CultureInfo.InvariantCulture);
        var token = Regex.Match(await client.GetStringAsync("/Inventory/Item/" + id), "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)").Groups[1].Value;
        using var response = await client.PostAsync("/Inventory/Move", new FormUrlEncodedContent(new Dictionary<string, string> { ["StockItemId"] = id, ["Quantity"] = "1", ["Kind"] = "0", ["Reason"] = "", ["__RequestVerificationToken"] = token }));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.Contains($"action=\"/Inventory/Item/{id}\" class=\"lista-filtros\"", html);
        Assert.Contains($"<a href=\"/Inventory/Item/{id}\"", html);
    }

    [Fact]
    public async Task EveryPage_NamesItselfInTheBrowserTab()
    {
        await using var factory = Factory(); using var client = Client(factory);
        Assert.Contains("<title>Iniciar sesión - MedicApp</title>", WebUtility.HtmlDecode(await client.GetStringAsync("/Account/Login")));
        await LoginAsync(client, "doctor");
        Assert.Contains("<title>Inventario médico - MedicApp</title>", WebUtility.HtmlDecode(await client.GetStringAsync("/Inventory")));
    }

    [Fact]
    public async Task Menu_MarksTheOpenPage()
    {
        await using var factory = Factory(); using var client = Client(factory);
        await LoginAsync(client, "doctor");
        foreach (var page in new[] { "/Leaves", "/Leaves/Calendar", "/Inventory", "/Admin/Audit" })
        {
            var current = Regex.Matches(await client.GetStringAsync(page), "<a class=\"dropdown-item\" href=\"([^\"]+)\"[^>]*aria-current=\"page\"");
            Assert.Equal(page, Assert.Single(current).Groups[1].Value);
        }
    }
}
