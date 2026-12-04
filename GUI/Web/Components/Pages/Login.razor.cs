using Microsoft.AspNetCore.Components;
using BUS;
using DTO;
using Web.Services;

namespace Web.Components.Pages;

public partial class Login
{
    [Inject] private NavigationManager Navigation { get; set; } = default!;
    private bool Admin=>new Uri(Navigation.Uri).AbsolutePath.StartsWith("/quan-tri",StringComparison.Ordinal);
}
