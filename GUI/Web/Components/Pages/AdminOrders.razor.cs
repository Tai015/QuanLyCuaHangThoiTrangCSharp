using Microsoft.AspNetCore.Components;
using BUS;
using DTO;
using Web.Services;

namespace Web.Components.Pages;

public partial class AdminOrders
{
    [SupplyParameterFromQuery(Name = "selected")] public string? MaDon { get; set; }
}
