using System.Globalization;
using System.Security.Claims;
using System.Text.Json;
using BUS;
using DTO;
using Microsoft.AspNetCore.DataProtection;

namespace Web.Services;

public class ShopSession(IHttpContextAccessor accessor,IDataProtectionProvider protection)
{
    private const string CartCookie="TaiFashion.Cart";
    private readonly IDataProtector cartProtector=protection.CreateProtector("cart.v1");
    private readonly ITimeLimitedDataProtector checkoutProtector=protection.CreateProtector("checkout.v1").ToTimeLimitedDataProtector();
    public HttpContext Context=>accessor.HttpContext ?? throw new InvalidOperationException("Không có phiên truy cập.");
    public ClaimsPrincipal User=>Context.User;
    public string Id=>User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
    public bool IsCustomer=>User.IsInRole("KhachHang");
    public bool IsAdmin=>User.IsInRole("QuanLy");
    public List<CTDonDatDTO> ReadCart()
    {
        if(!Context.Request.Cookies.TryGetValue(CartCookie,out var value)) return [];
        try
        {
            var lines=JsonSerializer.Deserialize<List<CartCookieLine>>(cartProtector.Unprotect(value)) ?? [];
            return lines.Count<=30 ? lines.Select(x=>new CTDonDatDTO { MaBT=x.Id,SoLuong=x.Qty }).ToList() : [];
        }
        catch(System.Security.Cryptography.CryptographicException) { return []; }
        catch(JsonException) { return []; }
    }
    public void SaveCart(List<CTDonDatDTO> lines)
    {
        var clean=lines.Select(x=>new CartCookieLine(x.MaBT,x.SoLuong)).ToList();
        if(clean.Count==0) { ClearCart(); return; }
        Context.Response.Cookies.Append(CartCookie,cartProtector.Protect(JsonSerializer.Serialize(clean)),new CookieOptions
        { HttpOnly=true,SameSite=SameSiteMode.Lax,Secure=Context.Request.IsHttps,MaxAge=TimeSpan.FromDays(7),IsEssential=true,Path="/" });
    }
    public void ClearCart()=>Context.Response.Cookies.Delete(CartCookie,new CookieOptions { Path="/" });
    public List<CartLine> DetailedCart()
    {
        var products=new SanPhamWebBUS().LayDanhSach();
        return ReadCart().Select(line=>
        {
            var product=products.FirstOrDefault(x=>x.BienThe.Any(v=>v.MaBT==line.MaBT));
            var variant=product?.BienThe.FirstOrDefault(x=>x.MaBT==line.MaBT);
            return new CartLine(line.MaBT,product?.TenSP ?? "Sản phẩm ngừng bán",variant?.Size ?? "",variant?.MauSac ?? "",
                variant?.DonGiaBan ?? 0,line.SoLuong,variant?.SoLuongTon ?? 0,ImageUrl(product?.HinhAnh));
        }).ToList();
    }
    public string CheckoutToken()=>checkoutProtector.Protect(Id+":D"+Guid.NewGuid().ToString("N")[..9],TimeSpan.FromMinutes(30));
    public string ReadCheckoutToken(string token)
    {
        try
        {
            var parts=checkoutProtector.Unprotect(token).Split(':');
            if(parts.Length==2 && parts[0]==Id && parts[1].Length==10) return parts[1];
        }
        catch(System.Security.Cryptography.CryptographicException) { }
        throw new ArgumentException("Phiên đặt hàng đã hết hạn. Vui lòng tải lại giỏ hàng.");
    }
    public static string Money(decimal value)=>value.ToString("N0",CultureInfo.GetCultureInfo("vi-VN"))+" ₫";
    public static string Status(string value)=>value switch { "ChoXacNhan"=>"Chờ xác nhận","DaXacNhan"=>"Đã xác nhận","TuChoi"=>"Đã từ chối","DaHuy"=>"Đã hủy",_=>value };
    public static string ImageUrl(string? path)=>string.IsNullOrWhiteSpace(path)?"/placeholder.svg":"/anh/"+Uri.EscapeDataString(Path.GetFileName(path.Replace('\\','/')));
}

public record CartCookieLine(string Id,int Qty);

public record CartLine(string MaBT,string TenSP,string Size,string MauSac,decimal DonGia,int SoLuong,int Ton,string HinhAnh)
{
    public decimal ThanhTien=>DonGia*SoLuong;
}
