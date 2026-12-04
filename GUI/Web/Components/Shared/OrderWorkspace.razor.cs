using BUS;
using DTO;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.WebUtilities;
using Web.Services;

namespace Web.Components.Shared;

public partial class OrderWorkspace
{
    [Inject] private ShopSession Session { get; set; } = default!;
    [Parameter] public bool Admin { get; set; }
    [Parameter] public string? OrderId { get; set; }
    [SupplyParameterFromQuery(Name = "q")] public string? Search { get; set; }
    [SupplyParameterFromQuery(Name = "status")] public string? Filter { get; set; }

    private static readonly string[] Statuses = ["ChoXacNhan", "DaXacNhan", "TuChoi", "DaHuy"];
    private string BasePath => Admin ? "/quan-tri/don-hang" : "/don-hang";
    private List<DonDatHangDTO> orders = [];
    private List<DonDatHangDTO> visibleOrders = [];
    private DonDatHangDTO? order;
    private string? error;
    private string? selectionError;

    private string SelectionUrl(string maDon) => QueryHelpers.AddQueryString(BasePath,
        new Dictionary<string, string?> { ["selected"] = maDon, ["q"] = Search, ["status"] = Filter }) + "#main-subform";

    protected override void OnParametersSet()
    {
        orders = []; visibleOrders = []; order = null; error = null; selectionError = null;
        if (Admin ? !Session.IsAdmin : !Session.IsCustomer)
        {
            error = "Bạn không có quyền xem dữ liệu này.";
            return;
        }
        try
        {
            var bus = new DonDatHangBUS();
            orders = Admin ? bus.LayChoQuanLy(Session.Id) : bus.LayCuaKhach(Session.Id);
            visibleOrders = orders.Where(x => (string.IsNullOrEmpty(Filter) || x.TrangThai == Filter) &&
                (string.IsNullOrWhiteSpace(Search) || x.MaDDH.Contains(Search.Trim(), StringComparison.OrdinalIgnoreCase) ||
                (Admin && (x.TenKhachHang.Contains(Search.Trim(), StringComparison.OrdinalIgnoreCase) || x.SDT.Contains(Search.Trim()))))).ToList();
            // Only select from the visible, authorized parent rows; never load an arbitrary query ID.
            var selected = string.IsNullOrEmpty(OrderId) ? visibleOrders.FirstOrDefault() : visibleOrders.FirstOrDefault(x => x.MaDDH == OrderId);
            if (selected is null)
            {
                if (!string.IsNullOrEmpty(OrderId)) selectionError = "Không tìm thấy đơn hàng trong danh sách đang hiển thị.";
                return;
            }
            order = Admin ? bus.ChiTietChoQuanLy(selected.MaDDH, Session.Id) : bus.ChiTietCuaKhach(selected.MaDDH, Session.Id);
        }
        catch (UnauthorizedAccessException) { error = "Bạn không có quyền xem dữ liệu này."; }
        catch { error = "Chưa tải được đơn hàng. Vui lòng thử lại sau."; }
    }
}
