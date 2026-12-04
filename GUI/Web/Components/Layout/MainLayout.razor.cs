using Microsoft.AspNetCore.Components;
using BUS;
using DTO;
using Web.Services;

namespace Web.Components.Layout;

public partial class MainLayout
{
    [Inject] private ShopSession Session { get; set; } = default!;
}
