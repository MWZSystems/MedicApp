using MWZSystem.Ui;

namespace MedicApp.Tests;

/// <summary>
/// Colores por acción de MWZSystem.Ui (desde 1.7.0, criterio de Trainify). Las pantallas renderizadas se revisan en
/// HttpTests.Pages_FollowTheActionColors, que usa LocalDB; aquí, lo que no necesita base de datos.
/// </summary>
public class ActionColorTests
{
    private static readonly string AppFolder = FindAppFolder();

    [Fact]
    public void Usa_MWZSystem_Ui_1_15_1()
    {
        Assert.Equal(new Version(1, 15, 1, 0), typeof(MwzShell).Assembly.GetName().Version);
    }

    [Fact]
    public void Plantilla_y_vistas_activan_los_colores()
    {
        Assert.Contains("@addTagHelper *, MWZSystem.Ui", File.ReadAllText(Path.Combine(AppFolder, "Views", "_ViewImports.cshtml")));
        Assert.Contains("ActionColors = true", File.ReadAllText(Path.Combine(AppFolder, "Views", "Shared", "_Layout.cshtml")));
    }

    [Fact]
    public void Un_eliminar_o_desactivar_sale_en_rojo_y_aceptar_nunca()
    {
        Assert.Equal("btn btn-danger", MwzActionColors.Apply("btn btn-outline-secondary", "Eliminar"));
        Assert.Equal("btn btn-danger", MwzActionColors.Apply("btn btn-outline-danger", "Desactivar"));
        Assert.Equal("btn btn-primary", MwzActionColors.Apply("btn btn-danger", "Aceptar"));
        Assert.Equal("btn btn-success", MwzActionColors.Apply("btn btn-primary", "Aprobar"));
    }

    [Fact]
    public void Ningun_estilo_ni_vista_conserva_el_turquesa_anterior()
    {
        foreach (var file in new[] { "css/medicapp.css", "css/calendar.css", "branding/medicapp.svg" })
        {
            Assert.DoesNotMatch("(?i)#(117d8b|173f49|e7f3f4|f4f8f9|bed1d6)", File.ReadAllText(Path.Combine(AppFolder, "wwwroot", file)));
        }
    }

    [Theory]
    // Rosa de la identidad: blanco encima, y su oscuro (20 % de negro) sobre el tono (13 % sobre blanco) y el tono fuerte (22 %).
    [InlineData("#ffffff", "#b5256f")]
    [InlineData("#911e59", "#f5e3ec")]
    [InlineData("#911e59", "#efcfdf")]
    // Texto de ayuda y estados.
    [InlineData("#5c6670", "#ffffff")]
    [InlineData("#14532d", "#d5f0dc")]
    [InlineData("#8a1a10", "#fbd9d9")]
    [InlineData("#5c3700", "#ffe9b8")]
    // Texto de la paleta común sobre cada color de botón.
    [InlineData("#ffffff", "#0d6efd")]
    [InlineData("#ffffff", "#198754")]
    [InlineData("#212529", "#0dcaf0")]
    [InlineData("#212529", "#ffc107")]
    [InlineData("#ffffff", "#dc3545")]
    [InlineData("#ffffff", "#6c757d")]
    public void Los_colores_cumplen_contraste_AA(string text, string background)
    {
        Assert.True(MwzActionColors.Contrast(text, background) >= 4.5, $"{text} sobre {background}: {MwzActionColors.Contrast(text, background):0.00}");
    }

    [Fact]
    public void El_borde_de_los_campos_alcanza_tres_a_uno()
    {
        Assert.Contains("border-color: #737d87", File.ReadAllText(Path.Combine(AppFolder, "wwwroot", "css", "medicapp.css")));
        Assert.True(MwzActionColors.Contrast("#737d87", "#ffffff") >= 3);
    }

    private static string FindAppFolder()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            var views = Path.Combine(dir.FullName, "MedicApp", "Views");
            if (Directory.Exists(views))
            {
                return Path.GetDirectoryName(views)!;
            }
        }

        throw new DirectoryNotFoundException("No se encontró MedicApp/Views.");
    }
}
