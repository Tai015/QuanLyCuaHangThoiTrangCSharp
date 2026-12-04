using System.Security.Claims;
using BUS;
using DTO;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Web.Services;

public static class ShopEndpoints
{
    public static void MapShopEndpoints(this WebApplication app)
    {
        Post(app,"/tai-khoan/dang-ky","/dang-ky",async (ctx,f,s)=>
        {
            var tk=new TaiKhoanKhachHangBUS().DangKy(f["TenDangNhap"].ToString(),f["MatKhau"].ToString(),f["XacNhan"].ToString(),
                f["HoTen"].ToString(),f["SDT"].ToString(),f["Email"].ToString(),f["DiaChi"].ToString());
            await SignIn(ctx,tk.MaKH,tk.HoTen,"KhachHang");
            return Results.LocalRedirect("/?ok="+Uri.EscapeDataString("Đăng ký thành công. Chào mừng bạn đến TaiFashion!"));
        }).RequireRateLimiting("login");
        Post(app,"/tai-khoan/dang-nhap","/dang-nhap",async(ctx,f,s)=>
        {
            var tk=new TaiKhoanKhachHangBUS().DangNhap(f["TenDangNhap"].ToString(),f["MatKhau"].ToString());
            if(tk is null) throw new ArgumentException("Tên đăng nhập hoặc mật khẩu chưa đúng.");
            await SignIn(ctx,tk.MaKH,tk.HoTen,"KhachHang");
            return Results.LocalRedirect(s.ReadCart().Count>0?"/gio-hang":"/don-hang");
        }).RequireRateLimiting("login");
        Post(app,"/tai-khoan/quan-tri","/quan-tri/dang-nhap",async(ctx,f,s)=>
        {
            string ten=f["TenDangNhap"].ToString(),pass=f["MatKhau"].ToString();
            if(ten.Length>50 || pass.Length>128) throw new ArgumentException("Thông tin đăng nhập không hợp lệ.");
            var nv=new NhanVienBUS().DangNhap(ten,pass);
            if(nv is null || nv.VaiTro!="QuanLy") throw new ArgumentException("Thông tin đăng nhập không đúng hoặc tài khoản không có quyền quản lý.");
            s.ClearCart();
            await SignIn(ctx,nv.MaNV,nv.HoTen,"QuanLy");
            return Results.LocalRedirect("/quan-tri/don-hang");
        }).RequireRateLimiting("login");
        Post(app,"/tai-khoan/dang-xuat","/dang-nhap",async(ctx,f,s)=>
        {
            s.ClearCart(); await ctx.SignOutAsync(); return Results.LocalRedirect("/");
        }).RequireAuthorization();
        Post(app,"/gio-hang/them","/gio-hang",(ctx,f,s)=>
        {
            if(s.IsAdmin) throw new ArgumentException("Vui lòng đăng nhập tài khoản khách hàng để mua sắm.");
            string ma=f["MaBT"].ToString(); int sl=Quantity(f["SoLuong"].ToString());
            var bt=new SanPhamWebBUS().LayDanhSach().SelectMany(x=>x.BienThe).FirstOrDefault(x=>x.MaBT==ma);
            if(bt is null) throw new ArgumentException("Biến thể không tồn tại.");
            var cart=s.ReadCart(); var line=cart.FirstOrDefault(x=>x.MaBT==ma);
            int total=sl+(line?.SoLuong ?? 0);
            if(total>99 || total>bt.SoLuongTon) throw new ArgumentException("Số lượng vượt quá tồn kho hoặc giới hạn 99 sản phẩm.");
            if(line is null)
            {
                if(cart.Count>=30) throw new ArgumentException("Giỏ hàng tối đa 30 biến thể.");
                cart.Add(new CTDonDatDTO { MaBT=ma,SoLuong=sl });
            }
            else line.SoLuong=total;
            s.SaveCart(cart); return Task.FromResult<IResult>(Results.LocalRedirect("/gio-hang?ok="+Uri.EscapeDataString("Đã thêm sản phẩm vào giỏ hàng.")));
        });
        Post(app,"/gio-hang/cap-nhat","/gio-hang",(ctx,f,s)=>
        {
            var cart=s.ReadCart(); var line=cart.FirstOrDefault(x=>x.MaBT==f["MaBT"].ToString());
            if(line is not null)
            {
                if(f["Xoa"]=="1") cart.Remove(line);
                else
                {
                    int sl=Quantity(f["SoLuong"].ToString());
                    var bt=new SanPhamWebBUS().LayDanhSach().SelectMany(x=>x.BienThe).FirstOrDefault(x=>x.MaBT==line.MaBT);
                    if(bt is null || sl>bt.SoLuongTon) throw new ArgumentException("Sản phẩm không đủ tồn kho.");
                    line.SoLuong=sl;
                }
            }
            s.SaveCart(cart); return Task.FromResult<IResult>(Results.LocalRedirect("/gio-hang"));
        });
        Post(app,"/don-hang/dat","/gio-hang",(ctx,f,s)=>
        {
            var ma=s.ReadCheckoutToken(f["Token"].ToString());
            var bus=new DonDatHangBUS();
            if(bus.ChiTietCuaKhach(ma,s.Id) is null)
                bus.DatHang(s.Id,f["DiaChiGiao"].ToString(),f["GhiChu"].ToString(),s.ReadCart(),ma);
            s.ClearCart();
            return Task.FromResult<IResult>(Results.LocalRedirect("/don-hang?selected="+ma+"&ok="+Uri.EscapeDataString("Đặt hàng thành công. Cửa hàng sẽ xác nhận đơn của bạn.")));
        }).RequireAuthorization(p=>p.RequireRole("KhachHang"));
        Post(app,"/don-hang/huy","/don-hang",(ctx,f,s)=>
        {
            new DonDatHangBUS().Huy(f["MaDDH"].ToString(),s.Id);
            return Task.FromResult<IResult>(Results.LocalRedirect("/don-hang?ok="+Uri.EscapeDataString("Đã hủy đơn hàng.")));
        }).RequireAuthorization(p=>p.RequireRole("KhachHang"));
        Post(app,"/quan-tri/don-hang/xu-ly","/quan-tri/don-hang",(ctx,f,s)=>
        {
            string ma=f["MaDDH"].ToString(); string action=f["ThaoTac"].ToString();
            if(action is not ("duyet" or "tu-choi")) throw new ArgumentException("Thao tác không hợp lệ.");
            new DonDatHangBUS().XuLy(ma,s.Id,action=="duyet",f["LyDo"].ToString());
            return Task.FromResult<IResult>(Results.LocalRedirect("/quan-tri/don-hang?selected="+Uri.EscapeDataString(ma)+"&ok="+Uri.EscapeDataString(action=="duyet"?"Đã xác nhận đơn, tạo hóa đơn và cập nhật tồn kho.":"Đã từ chối đơn hàng.")));
        }).RequireAuthorization(p=>p.RequireRole("QuanLy"));
        app.MapGet("/anh/{file}",(string file,IWebHostEnvironment env)=>
        {
            if(file!=Path.GetFileName(file) || !new[]{".jpg",".jpeg",".png",".webp"}.Contains(Path.GetExtension(file).ToLowerInvariant())) return Results.NotFound();
            string path=Path.GetFullPath(Path.Combine(env.ContentRootPath,"../../image",file));
            if(!File.Exists(path)) path=Path.Combine(env.WebRootPath,"products",file);
            if(!File.Exists(path)) return Results.Redirect("/placeholder.svg");
            string type=Path.GetExtension(file).ToLowerInvariant() switch { ".png"=>"image/png",".webp"=>"image/webp",_=>"image/jpeg" };
            return Results.File(path,type);
        });
    }
    private static RouteHandlerBuilder Post(WebApplication app,string path,string fallback,
        Func<HttpContext,IFormCollection,ShopSession,Task<IResult>> action)=>app.MapPost(path,async(HttpContext ctx,ShopSession session,IAntiforgery anti,ILoggerFactory logs)=>
    {
        try { await anti.ValidateRequestAsync(ctx); return await action(ctx,await ctx.Request.ReadFormAsync(),session); }
        catch(AntiforgeryValidationException) { return Results.BadRequest("Phiên biểu mẫu hết hạn. Vui lòng quay lại và tải lại trang."); }
        catch(ArgumentException ex) { return Results.LocalRedirect(fallback+"?error="+Uri.EscapeDataString(ex.Message)); }
        catch(UnauthorizedAccessException) { return Results.Forbid(); }
        catch(Exception ex)
        {
            logs.CreateLogger("TaiFashion").LogError(ex,"Không thực hiện được thao tác {Path}",path);
            return Results.LocalRedirect(fallback+"?error="+Uri.EscapeDataString("Chưa thể xử lý yêu cầu. Vui lòng thử lại hoặc liên hệ cửa hàng."));
        }
    });
    private static int Quantity(string value)=>int.TryParse(value,out int n) && n is >=1 and <=99?n:throw new ArgumentException("Số lượng cần từ 1 đến 99.");
    private static Task SignIn(HttpContext ctx,string id,string name,string role)=>ctx.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
        new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier,id),new Claim(ClaimTypes.Name,name),new Claim(ClaimTypes.Role,role)],CookieAuthenticationDefaults.AuthenticationScheme)),
        new AuthenticationProperties { IsPersistent=false });
}
