using Microsoft.AspNetCore.Mvc.RazorPages;
using NovaHarvest.Web.Models;

namespace NovaHarvest.Web.Pages;

public class CatalogModel : PageModel
{
    public string? Search {get; private set; }
    public string? Category{get; private set;}
    public string? Town{get; private set;}
    public bool hideSoldOut{get; private set;}
    public List<Surplus> Surpluses { get; private set; } = [];

    public decimal TotalValue { get; private set; }
     public Dictionary<string, int> KgByCategory { get; private set; } = [];

    public void OnGet(
        string? search,
        string? category,
        string? town,
        bool hideSoldOut)
    {
        Search = search;
        Category = category;
        Town = town;
        hideSoldOut = hideSoldOut;

        Surpluses = Catalog.Search(
            search,
            category,
            town,
            hideSoldOut
        );

        TotalValue = Surpluses.Sum(
            s => s.RemainingKg * s.SurplusPrice
        );

        KgByCategory = Surpluses
            .GroupBy(s => s.Category)
            .ToDictionary(
                g => g.Key,
                g => g.Sum(s => s.RemainingKg)
            );
    }
}
