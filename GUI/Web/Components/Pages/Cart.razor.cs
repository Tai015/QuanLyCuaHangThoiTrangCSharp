using Microsoft.AspNetCore.Components;
using BUS;
using DTO;
using Web.Services;

namespace Web.Components.Pages;

public partial class Cart
{
    [Inject] private ShopSession Session { get; set; } = default!;
    private List<CartLine> lines = [];
    private string token = "";
    private string? error;

    protected override void OnInitialized()
    {
        try
        {
            lines = Session.DetailedCart();
            if (Session.IsCustomer) token = Session.CheckoutToken();
        }
        catch { error = "Chưa tải được giỏ hàng. Vui lòng thử lại sau."; }
    }
}
