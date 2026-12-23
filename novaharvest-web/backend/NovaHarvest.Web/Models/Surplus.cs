namespace NovaHarvest.Web.Models;

public class Surplus
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public string Category { get; set; } = "";

    public string Producer { get; set; } = "";

    public string Town { get; set; } = "";

    public DateTime HarvestDate { get; set; }

    public int AvailableKg { get; set; }

    public int ReservedKg { get; set; }

    public decimal PricePerKg { get; set; }

    public string? Note { get; set; }

    // Kilos restantes
    public int RemainingKg => AvailableKg - ReservedKg;

    // Precio con un 30 % de descuento
    public decimal SurplusPrice => PricePerKg * 0.70m;

    // Cajas completas de 5 kg
    public int FullBoxes => RemainingKg / 5;

    // Kilos que sobran
    public int LooseKg => RemainingKg % 5;

    // Fecha límite de consumo
    public DateTime ConsumeBefore => HarvestDate.AddDays(7);

    // Días restantes
    public int DaysRemaining =>
        (ConsumeBefore.Date - DateTime.Today).Days;

    // Valor del excedente
    public decimal Value => RemainingKg * SurplusPrice;

    // Estado
    public string Status =>
        RemainingKg == 0 ? "Agotado" :
        RemainingKg < 50 ? "¡Últimos kilos!" :
        "Disponible";

    // Urgencia
    public bool IsUrgent =>
        RemainingKg > 0 && DaysRemaining <= 2;
}