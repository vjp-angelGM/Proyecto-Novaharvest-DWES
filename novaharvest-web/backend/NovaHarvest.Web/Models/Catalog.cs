using System.Globalization;

namespace NovaHarvest.Web.Models;

public static class Catalog
{
    public static readonly string[] Categories =
    [
        "Frutos secos",
        "Fruta",
        "Hortalizas"
    ];

    public static readonly string[] Towns =
    [
        "Cabezuela del Valle",
        "Piornal",
        "Navaconcejo",
        "Jerte",
        "Tornavacas",
        "Valdastillas"
    ];

    public static List<Surplus> Surpluses { get; } =
    [
        new Surplus
        {
            Id = 1,
            Name = "Cereza Picota",
            Category = "Fruta",
            Producer = "Huerta Los Castaños",
            Town = "Cabezuela del Valle",
            HarvestDate = DateTime.Today.AddDays(-2),
            AvailableKg = 343,
            ReservedKg = 120,
            PricePerKg = 3.20m,
            Note = "<b>Recoger antes de las 14:00</b>"
        },

        new Surplus
        {
            Id = 2,
            Name = "Castaña",
            Category = "Frutos secos",
            Producer = "Finca El Robledo",
            Town = "Piornal",
            HarvestDate = DateTime.Today.AddDays(-6),
            AvailableKg = 180,
            ReservedKg = 150,
            PricePerKg = 2.80m
        },

        new Surplus
        {
            Id = 3,
            Name = "Higo",
            Category = "Fruta",
            Producer = "Casa Tomasa",
            Town = "Navaconcejo",
            HarvestDate = DateTime.Today.AddDays(-1),
            AvailableKg = 60,
            ReservedKg = 60,
            PricePerKg = 4.50m,
            Note = "Muy maduros: ideales para mermelada"
        },

        new Surplus
        {
            Id = 4,
            Name = "Ciruela Claudia",
            Category = "Fruta",
            Producer = "Huerta Los Castaños",
            Town = "Cabezuela del Valle",
            HarvestDate = DateTime.Today.AddDays(-5),
            AvailableKg = 95,
            ReservedKg = 20,
            PricePerKg = 1.90m
        },

        new Surplus
        {
            Id = 5,
            Name = "Pimiento",
            Category = "Hortalizas",
            Producer = "Hermanos Sánchez",
            Town = "Jerte",
            HarvestDate = DateTime.Today.AddDays(-3),
            AvailableKg = 120,
            ReservedKg = 0,
            PricePerKg = 1.40m,
            Note = "Calibre pequeño"
        },

        new Surplus
        {
            Id = 6,
            Name = "Nuez",
            Category = "Frutos secos",
            Producer = "Finca El Robledo",
            Town = "Tornavacas",
            HarvestDate = DateTime.Today,
            AvailableKg = 45,
            ReservedKg = 5,
            PricePerKg = 6.00m
        }
    ];

    /// <summary>
    /// Cuenta los excedentes del catálogo.
    /// </summary>
    public static int CountSurpluses()
        => Surpluses.Count;

    /// <summary>
    /// Busca un excedente por su identificador.
    /// </summary>
    public static Surplus? FindById(int id)
        => Surpluses.FirstOrDefault(s => s.Id == id);

    /// <summary>
    /// Calcula el valor total del catálogo.
    /// </summary>
    public static decimal TotalValue()
        => Surpluses.Sum(s => s.RemainingKg * s.SurplusPrice);

    /// <summary>
    /// Cuenta los excedentes según su estado.
    /// </summary>
    public static int CountByStatus(string status)
        => Surpluses.Count(s => s.Status == status);

    /// <summary>
    /// Busca excedentes aplicando los filtros indicados.
    /// </summary>
    public static List<Surplus> Search(
        string? search,
        string? category,
        string? town,
        bool hideSoldOut)
    {
        return Surpluses
            .Where(s =>
                string.IsNullOrWhiteSpace(search)
                || CultureInfo.CurrentCulture.CompareInfo.IndexOf(
                    s.Name,
                    search,
                    CompareOptions.IgnoreCase |
                    CompareOptions.IgnoreNonSpace) >= 0)

            .Where(s =>
                string.IsNullOrEmpty(category)
                || s.Category == category)

            .Where(s =>
                string.IsNullOrEmpty(town)
                || s.Town == town)

            .Where(s =>
                !hideSoldOut || s.RemainingKg > 0)

            .ToList();
    }

    /// <summary>
    /// Comprueba si un productor ya tiene publicado un producto.
    /// </summary>
    public static bool Exists(string name, string producer)
    {
        return Surpluses.Any(s =>
            s.Name.Equals(
                name,
                StringComparison.CurrentCultureIgnoreCase)
            && s.Producer.Equals(
                producer,
                StringComparison.CurrentCultureIgnoreCase));
    }

    /// <summary>
    /// Añade un excedente al catálogo.
    /// </summary>
    public static Surplus Add(
        string name,
        string category,
        string producer,
        string town,
        DateTime harvestDate,
        int availableKg,
        decimal pricePerKg,
        string? note)
    {
        int id = Surpluses.Count == 0
            ? 1
            : Surpluses.Max(s => s.Id) + 1;

        Surplus surplus = new Surplus
        {
            Id = id,
            Name = name,
            Category = category,
            Producer = producer,
            Town = town,
            HarvestDate = harvestDate,
            AvailableKg = availableKg,
            ReservedKg = 0,
            PricePerKg = pricePerKg,
            Note = note
        };

        Surpluses.Add(surplus);

        return surplus;
    }
}