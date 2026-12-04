using Microsoft.AspNetCore.Components;
using BUS;
using DTO;
using Web.Services;

namespace Web.Components.Shared;

public partial class Notice
{
    [SupplyParameterFromQuery(Name = "error")] public string? Error { get; set; }
    [SupplyParameterFromQuery(Name = "ok")] public string? Ok { get; set; }
}
