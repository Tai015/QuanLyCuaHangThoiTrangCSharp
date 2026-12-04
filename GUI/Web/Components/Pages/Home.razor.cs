using Microsoft.AspNetCore.Components;
using BUS;
using DTO;
using Web.Services;

namespace Web.Components.Pages;

public partial class Home
{
    [Inject] private ShopSession Session { get; set; } = default!;
    [SupplyParameterFromQuery(Name = "q")] public string? Query { get; set; }
    [SupplyParameterFromQuery(Name = "loai")] public string? Category { get; set; }
    private List<SanPhamWebDTO> products = [];
    private List<string> categories = [];
    private string? error;

    protected override void OnParametersSet()
    {
        error = null;
        try
        {
            var all = new SanPhamWebBUS().LayDanhSach();
            categories = all.Select(x => x.TenLoai).Distinct().Order().ToList();
            products = all.Where(x => (string.IsNullOrWhiteSpace(Query) ||
                x.TenSP.Contains(Query.Trim(), StringComparison.OrdinalIgnoreCase) ||
                (x.ThuongHieu?.Contains(Query.Trim(), StringComparison.OrdinalIgnoreCase) ?? false)) &&
                (string.IsNullOrWhiteSpace(Category) || x.TenLoai == Category)).ToList();
        }
        catch { products = []; error = "Chưa tải được sản phẩm. Vui lòng thử lại sau."; }
    }
}
