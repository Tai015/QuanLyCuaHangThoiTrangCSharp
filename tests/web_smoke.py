"""End-to-end checks against a disposable SQL Server database (never the store DB).

Build first: dotnet build GUI/Web/Web.csproj --artifacts-path output/web-artifacts
Requirements: python -m pip install pyodbc playwright
Uses installed Google Chrome for browser checks and screenshots.
"""
from pathlib import Path
import concurrent.futures
import copy
import html
from html.parser import HTMLParser
import http.cookiejar
import json
import os
import re
import socket
import subprocess
import time
import urllib.error
import urllib.parse
import urllib.request
import uuid
import pyodbc

ROOT=Path(__file__).resolve().parents[1]
OUT=ROOT/'output/web-verification'
OUT.mkdir(parents=True,exist_ok=True)
DB='TaiFashion_WebTest_'+uuid.uuid4().hex[:8]
ODBC='DRIVER={ODBC Driver 18 for SQL Server};SERVER=.;Trusted_Connection=yes;TrustServerCertificate=yes;'
master=pyodbc.connect(ODBC+'DATABASE=master',autocommit=True)
db=None
server=None
log=None
checks=[]
created=False

def check(condition,name):
    assert condition,name
    checks.append(name)
    print('PASS:',name,flush=True)

class Inputs(HTMLParser):
    def __init__(self,text):
        super().__init__();self.values={};self.feed(text)
    def handle_starttag(self,tag,attrs):
        attrs=dict(attrs)
        if tag=='input' and attrs.get('name'):self.values[attrs['name']]=attrs.get('value','')

class Client:
    def __init__(self):
        self.jar=http.cookiejar.CookieJar()
        self.opener=urllib.request.build_opener(urllib.request.HTTPCookieProcessor(self.jar))
    def request(self,path,data=None):
        body=urllib.parse.urlencode(data).encode() if data is not None else None
        req=urllib.request.Request(BASE+path,data=body)
        try:
            with self.opener.open(req,timeout=25) as r:return r.status,r.url,html.unescape(r.read().decode('utf-8',errors='replace')),dict(r.headers)
        except urllib.error.HTTPError as r:return r.code,r.url,html.unescape(r.read().decode('utf-8',errors='replace')),dict(r.headers)
    def post(self,page,path,data):
        status,_,text,_=self.request(page)
        assert status==200,(page,status,text[:200])
        token=Inputs(text).values['__RequestVerificationToken']
        return self.request(path,dict(data,__RequestVerificationToken=token))
    def clone(self):
        client=Client()
        for cookie in self.jar:client.jar.set_cookie(copy.copy(cookie))
        return client

def scalar(sql,*params):return db.execute(sql,*params).fetchone()[0]
def register(client,user,phone):
    return client.post('/dang-ky','/tai-khoan/dang-ky',dict(TenDangNhap=user,MatKhau='TestOnly123!',XacNhan='TestOnly123!',HoTen='Khách thử '+user,SDT=phone))
def place(client,items):
    for variant,qty in items:
        status,url,text,_=client.post('/','/gio-hang/them',dict(MaBT=variant,SoLuong=qty))
        assert status==200 and 'error=' not in url,(url,text[:200])
    status,_,text,_=client.request('/gio-hang')
    fields=Inputs(text).values
    form=dict(DiaChiGiao='123 Nguyễn Trãi, Quận 5, TP.HCM',GhiChu='Đơn kiểm thử',Token=fields['Token'],__RequestVerificationToken=fields['__RequestVerificationToken'])
    status,url,text,_=client.request('/don-hang/dat',form)
    assert status==200 and '/don-hang?selected=D' in url,(url,text[:200])
    return urllib.parse.parse_qs(urllib.parse.urlparse(url).query)['selected'][0],form

try:
    data_dir=os.environ.get('TAIFASHION_TEST_DATA_DIR')
    if data_dir:
        directory=Path(data_dir).resolve()
        directory.mkdir(parents=True,exist_ok=True)
        mdf=str(directory/(DB+'.mdf')).replace("'","''")
        ldf=str(directory/(DB+'_log.ldf')).replace("'","''")
        master.execute(f"CREATE DATABASE [{DB}] ON PRIMARY (NAME=N'{DB}', FILENAME=N'{mdf}', SIZE=8MB, FILEGROWTH=8MB) LOG ON (NAME=N'{DB}_log', FILENAME=N'{ldf}', SIZE=8MB, FILEGROWTH=8MB)")
    else:
        master.execute('CREATE DATABASE ['+DB+']')
    created=True
    db=pyodbc.connect(ODBC+'DATABASE='+DB,autocommit=True)
    raw=(ROOT/'script/script.sql').read_bytes()
    schema=raw.decode('utf-16' if raw.startswith(b'\xff\xfe') else 'utf-8-sig')
    for batch in re.split(r'^GO\s*$',schema,flags=re.M):
        batch=batch.strip()
        if batch.startswith(('CREATE TABLE ','ALTER TABLE ')):db.execute(batch)
    db.execute("""INSERT INTO LoaiSanPham VALUES('LTEST',N'Thiết kế thử');
        INSERT INTO SanPham VALUES('STEST1',N'Áo sơ mi thử','LTEST',N'TaiFashion',N'image/SP001_ao-so-mi-caro-xanh-den.jpg');
        INSERT INTO SanPham VALUES('STEST2',N'Váy mùa hè thử','LTEST',N'TaiFashion',N'image/SP007_vay-nu-mua-he.jpg');
        INSERT INTO BienTheSanPham VALUES('BTEST1','STEST1','M',N'Xanh',60000,100000,10);
        INSERT INTO BienTheSanPham VALUES('BTEST2','STEST2','L',N'Trắng',90000,200000,10);
        INSERT INTO NhanVien(MaNV,HoTen,GioiTinh,TenDangNhap,MatKhau,VaiTro) VALUES('NTEST',N'Quản lý thử',N'Nam','admin_test','TestOnly123!','QuanLy');
        INSERT INTO NhanVien(MaNV,HoTen,GioiTinh,TenDangNhap,MatKhau,VaiTro) VALUES('NSTAFF',N'Nhân viên thử',N'Nam','staff_test','TestOnly123!','NhanVien');""")
    with socket.socket() as s:s.bind(('127.0.0.1',0));port=s.getsockname()[1]
    BASE=f'http://127.0.0.1:{port}'
    env=os.environ.copy()
    env['ASPNETCORE_ENVIRONMENT']='Development'
    env['TAIFASHION_CONNECTION_STRING']=f'Server=.;Database={DB};Integrated Security=True;TrustServerCertificate=True'
    log=(OUT/'server.log').open('w',encoding='utf-8')
    dll=ROOT/'output/web-artifacts/bin/Web/debug/Web.dll'
    server=subprocess.Popen(['dotnet',str(dll),'--urls',BASE,'--contentRoot',str(ROOT/'GUI/Web')],cwd=ROOT/'GUI/Web',env=env,stdout=log,stderr=subprocess.STDOUT,creationflags=subprocess.CREATE_NO_WINDOW)
    anon=Client()
    for _ in range(100):
        try:
            if anon.request('/')[0]==200:break
        except OSError:pass
        if server.poll() is not None:raise RuntimeError((OUT/'server.log').read_text())
        time.sleep(.1)
    else:raise RuntimeError('Server did not start: '+(OUT/'server.log').read_text())
    check('Áo sơ mi thử' in anon.request('/')[2],'Catalog loads variants and current database prices')
    check(anon.request('/tai-khoan/dang-ky',dict(TenDangNhap='bad'))[0]==400,'POST without antiforgery token is rejected')
    check('/dang-nhap' in anon.request('/don-hang')[1],'Anonymous customer orders require login')
    customer=Client()
    result=register(customer,'customer_one','0912340001')
    check('error=' not in result[1] and scalar('SELECT COUNT(*) FROM TaiKhoanKhachHang')==1,'Customer registration creates account and profile')
    stored=scalar("SELECT MatKhau FROM TaiKhoanKhachHang WHERE TenDangNhap='customer_one'")
    check(len(stored)<=64 and stored.startswith('P1$') and stored!='TestOnly123!','Salted password hash fits existing varchar(64)')
    second=Client()
    duplicate=register(second,'customer_one','0912340002')
    check('error=' in duplicate[1] and scalar('SELECT COUNT(*) FROM KhachHang')==1,'Duplicate username rolls back the new customer profile')
    duplicate=register(second,'new_name','0912340001')
    check('error=' in duplicate[1] and scalar('SELECT COUNT(*) FROM TaiKhoanKhachHang')==1,'Duplicate phone cannot claim an existing customer')
    register(second,'customer_two','0912340002')
    check('/khong-co-quyen' in customer.request('/quan-tri/don-hang')[1],'Customer cannot access admin order list')
    check('/khong-co-quyen' in customer.post('/don-hang','/quan-tri/don-hang/xu-ly',dict(MaDDH='MISSING',ThaoTac='duyet'))[1],'Customer cannot POST admin approval')
    wrong=Client()
    check('error=' in wrong.post('/dang-nhap','/tai-khoan/dang-nhap',dict(TenDangNhap='customer_one',MatKhau='wrong'))[1],'Wrong password is rejected')
    check('/don-hang' in wrong.post('/dang-nhap','/tai-khoan/dang-nhap',dict(TenDangNhap='customer_one',MatKhau='TestOnly123!'))[1],'Customer can sign in after registration')
    # Tampered price/discount/owner fields are ignored; checkout resolves identity and prices on the server.
    customer.post('/','/gio-hang/them',dict(MaBT='BTEST1',SoLuong=2,DonGia=1))
    page=customer.request('/gio-hang')[2]; fields=Inputs(page).values
    submitted=dict(DiaChiGiao='123 Nguyễn Trãi, TP.HCM',Token=fields['Token'],__RequestVerificationToken=fields['__RequestVerificationToken'],PhanTramGiam=100,MaKH='OTHER',TongTien=1)
    result=customer.request('/don-hang/dat',submitted)
    order=urllib.parse.parse_qs(urllib.parse.urlparse(result[1]).query)['selected'][0]
    check(order.startswith('D') and scalar('SELECT ThanhTien FROM DonDatHang WHERE MaDDH=?',order)==200000,'Checkout ignores forged price, discount, total and customer ID')
    check(scalar("SELECT SoLuongTon FROM BienTheSanPham WHERE MaBT='BTEST1'")==10,'Pending order does not decrement inventory')
    customer.request('/don-hang/dat',submitted)
    check(scalar('SELECT COUNT(*) FROM DonDatHang')==1,'Double checkout submission creates only one order')
    check('Không tìm thấy đơn hàng' in second.request('/don-hang?selected='+order)[2],'Customer cannot view another customer order')
    second.post('/don-hang','/don-hang/huy',dict(MaDDH=order))
    check(scalar('SELECT TrangThai FROM DonDatHang WHERE MaDDH=?',order)=='ChoXacNhan','Customer cannot cancel another customer order')
    admin=Client()
    staff=admin.post('/quan-tri/dang-nhap','/tai-khoan/quan-tri',dict(TenDangNhap='staff_test',MatKhau='TestOnly123!'))
    check('error=' in staff[1],'Ordinary employee cannot sign in as administrator')
    admin.post('/quan-tri/dang-nhap','/tai-khoan/quan-tri',dict(TenDangNhap='admin_test',MatKhau='TestOnly123!'))
    check(order in admin.request('/quan-tri/don-hang')[2],'Admin sees customer orders and details')
    approve_page=admin.request('/quan-tri/don-hang?selected='+order)[2]
    approve=dict(MaDDH=order,ThaoTac='duyet',__RequestVerificationToken=Inputs(approve_page).values['__RequestVerificationToken'])
    clients=[admin.clone(),admin.clone()]
    with concurrent.futures.ThreadPoolExecutor(max_workers=2) as pool:
        list(pool.map(lambda c:c.request('/quan-tri/don-hang/xu-ly',approve),clients))
    check(scalar('SELECT COUNT(*) FROM HoaDon')==1 and scalar('SELECT COUNT(*) FROM CTHD')==1 and scalar("SELECT SoLuongTon FROM BienTheSanPham WHERE MaBT='BTEST1'")==8,'Concurrent approval creates one invoice and decrements stock once')
    check(scalar('SELECT TrangThai FROM DonDatHang WHERE MaDDH=?',order)=='DaXacNhan' and scalar('SELECT MaHD FROM DonDatHang WHERE MaDDH=?',order) is not None,'Approved order links back to desktop invoice')
    shortage,_=place(customer,[('BTEST1',1),('BTEST2',2)])
    db.execute("UPDATE BienTheSanPham SET SoLuongTon=0 WHERE MaBT='BTEST2'")
    failed=admin.post('/quan-tri/don-hang?selected='+shortage,'/quan-tri/don-hang/xu-ly',dict(MaDDH=shortage,ThaoTac='duyet'))
    check('error=' in failed[1] and scalar('SELECT COUNT(*) FROM HoaDon')==1 and scalar("SELECT SoLuongTon FROM BienTheSanPham WHERE MaBT='BTEST1'")==8 and scalar('SELECT TrangThai FROM DonDatHang WHERE MaDDH=?',shortage)=='ChoXacNhan','Insufficient stock rolls back invoice, all earlier stock updates and order status')
    admin.post('/quan-tri/don-hang?selected='+shortage,'/quan-tri/don-hang/xu-ly',dict(MaDDH=shortage,ThaoTac='tu-choi',LyDo='Hết hàng, vui lòng chọn sản phẩm khác.'))
    check(scalar('SELECT TrangThai FROM DonDatHang WHERE MaDDH=?',shortage)=='TuChoi' and 'Hết hàng' in customer.request('/don-hang?selected='+shortage)[2],'Rejection reason is shown to customer without stock movement')
    canceled,_=place(customer,[('BTEST1',1)])
    customer.post('/don-hang?selected='+canceled,'/don-hang/huy',dict(MaDDH=canceled))
    check(scalar('SELECT TrangThai FROM DonDatHang WHERE MaDDH=?',canceled)=='DaHuy' and scalar("SELECT SoLuongTon FROM BienTheSanPham WHERE MaBT='BTEST1'")==8,'Customer cancellation of pending order leaves inventory unchanged')
    check(canceled not in admin.request('/quan-tri/don-hang?status=DaXacNhan')[2],'Admin status filter excludes canceled orders')
    check(anon.request('/anh/SP001_ao-so-mi-caro-xanh-den.jpg')[0]==200,'Product photos are served')
    from playwright.sync_api import sync_playwright, expect
    with sync_playwright() as p:
        browser=p.chromium.launch(channel='chrome',headless=True)
        context=browser.new_context(viewport={'width':1440,'height':1000})
        page=context.new_page();page.goto(BASE);page.wait_for_timeout(500)
        page.screenshot(path=str(OUT/'home-desktop.png'),full_page=True)
        check(page.locator('.product-card').count()==2,'Browser renders product cards')
        page.get_by_role('link',name='Đăng ký',exact=True).click()
        page.screenshot(path=str(OUT/'register-desktop.png'),full_page=True)
        page.locator('#fullname').fill('Khách đăng ký trình duyệt')
        page.locator('#phone').fill('0912340003')
        page.locator('#new-user').fill('browser_customer')
        page.locator('#new-pass').fill('TestOnly123!')
        page.locator('#confirm').fill('TestOnly123!')
        page.get_by_role('button',name='Tạo tài khoản',exact=True).click()
        page.wait_for_url('**/?ok=*')
        check(scalar("SELECT COUNT(*) FROM TaiKhoanKhachHang WHERE TenDangNhap='browser_customer'")==1,'Browser registration validates and submits successfully')
        page.get_by_role('button',name='Thêm vào giỏ').first.click()
        page.wait_for_url('**/gio-hang*')
        page.locator('#address').fill('456 Nguyễn Trãi, Quận 5, TP.HCM')
        page.screenshot(path=str(OUT/'cart-customer.png'),full_page=True)
        page.get_by_role('button',name='Đặt hàng',exact=True).click()
        page.wait_for_url('**/don-hang?selected=D*')
        browser_order=urllib.parse.parse_qs(urllib.parse.urlparse(page.url).query)['selected'][0]
        check(scalar('SELECT TrangThai FROM DonDatHang WHERE MaDDH=?',browser_order)=='ChoXacNhan','Browser cart and checkout create pending order')
        page.get_by_text('Hủy đơn hàng này',exact=True).click()
        page.get_by_role('button',name='Xác nhận hủy đơn',exact=True).click()
        page.wait_for_url('**/don-hang?ok=*')
        check(scalar('SELECT TrangThai FROM DonDatHang WHERE MaDDH=?',browser_order)=='DaHuy','Browser customer can cancel own pending order')
        page.get_by_role('button',name='Đăng xuất',exact=True).click()
        page.goto(BASE+'/dang-nhap')
        page.locator('#username').fill('customer_one');page.locator('#password').fill('TestOnly123!')
        page.get_by_role('button',name='Đăng nhập',exact=True).click();page.wait_for_url('**/don-hang')
        check(page.locator('h1').inner_text()=='Đơn của tôi','Browser customer login and navigation work')
        page.screenshot(path=str(OUT/'orders-customer.png'),full_page=True)
        check(page.locator('.customer-orders').count()==1 and page.locator('.customer-order-card').count()>=1,'Customer orders render as clean order cards')
        page.get_by_role('button',name='Đăng xuất',exact=True).click()
        page.goto(BASE+'/quan-tri/dang-nhap');page.locator('#username').fill('admin_test');page.locator('#password').fill('TestOnly123!')
        page.get_by_role('button',name='Đăng nhập',exact=True).click();page.wait_for_url('**/quan-tri/don-hang')
        page.screenshot(path=str(OUT/'orders-admin.png'),full_page=True)
        page.goto(BASE+'/quan-tri/don-hang?selected='+order)
        page.screenshot(path=str(OUT/'orders-main-sub-admin.png'),full_page=True)
        check(page.locator('.order-main').count()==1 and page.locator('.order-sub').count()==1,'Admin main and subform are visible on the same page')
        main_height=page.locator('.order-main').bounding_box()['height']
        sub_height=page.locator('.order-sub').bounding_box()['height']
        check(abs(main_height/sub_height-2)<.02,'Desktop main/subform heights follow the 2/3 and 1/3 ratio')
        check(page.locator('a[href^="/quan-tri/don-hang/"]').count()==0,'Order selection does not open a separate detail route')
        select=page.locator('.order-select').filter(has_text=canceled)
        select.focus()
        page.keyboard.press('Enter')
        page.wait_for_url('**selected='+canceled+'*')
        expect(page.locator('#order-subform')).to_have_attribute('data-selected-order',canceled)
        check(page.locator('#order-subform').get_attribute('data-selected-order')==canceled,'Keyboard selection updates subform to the selected parent')
        check(page.locator('.order-main tbody tr').count()>=3,'Selecting an order preserves the parent list')
        page.locator('#status').select_option('DaXacNhan')
        page.get_by_role('button',name='Lọc đơn hàng',exact=True).click()
        page.wait_for_url('**status=DaXacNhan*')
        expect(page.locator('#order-subform')).to_have_attribute('data-selected-order',order)
        check(page.locator('#order-subform').get_attribute('data-selected-order')==order,'Filtering picks a visible parent and refreshes subform')
        page.goto(BASE+'/quan-tri/don-hang?status=ChoXacNhan')
        check(not page.locator('#order-subform').get_attribute('data-selected-order'),'Empty parent filter clears subform')
        page.goto(BASE+'/quan-tri/don-hang?selected='+order)
        pending,_=place(customer,[('BTEST1',1)])
        page.goto(BASE+'/quan-tri/don-hang?selected='+pending)
        page.locator('.order-workspace').screenshot(path=str(OUT/'workspace-admin.png'))
        page.get_by_role('button',name='Xác nhận & tạo hóa đơn',exact=True).click()
        page.wait_for_url('**selected='+pending+'&ok=*')
        expect(page.locator('#order-subform .status')).to_have_text('Đã xác nhận')
        check(scalar('SELECT TrangThai FROM DonDatHang WHERE MaDDH=?',pending)=='DaXacNhan','Admin approval button processes selected subform order')
        check(page.locator('.order-main').is_visible() and page.locator('#order-subform').get_attribute('data-selected-order')==pending,'Approval returns to same parent list and selected subform')
        page.locator('.order-workspace').screenshot(path=str(OUT/'workspace-approved-admin.png'))
        mobile=browser.new_context(viewport={'width':375,'height':812},is_mobile=True)
        mob=mobile.new_page()
        for path,name in [('/','home'),('/dang-ky','register'),('/gio-hang','cart')]:
            mob.goto(BASE+path)
            check(mob.evaluate('document.documentElement.scrollWidth <= window.innerWidth'),f'Mobile {name} has no horizontal page overflow')
            mob.screenshot(path=str(OUT/(name+'-mobile.png')),full_page=True)
        mob.goto(BASE+'/dang-nhap');mob.locator('#username').fill('customer_one');mob.locator('#password').fill('TestOnly123!')
        mob.get_by_role('button',name='Đăng nhập',exact=True).click();mob.wait_for_url('**/don-hang')
        mob.goto(BASE+'/');mob.get_by_role('button',name='Thêm vào giỏ').first.click();mob.wait_for_url('**/gio-hang*')
        check(mob.evaluate('document.documentElement.scrollWidth <= window.innerWidth'),'Mobile populated checkout has no horizontal page overflow')
        mob.screenshot(path=str(OUT/'cart-populated-mobile.png'),full_page=True)
        mob.goto(BASE+'/don-hang')
        check(mob.evaluate('document.documentElement.scrollWidth <= window.innerWidth'),'Mobile main/subform has no horizontal page overflow')
        mob.screenshot(path=str(OUT/'orders-main-sub-mobile.png'),full_page=True)
        mobile.close();context.close();browser.close()
    customer.post('/don-hang','/tai-khoan/dang-xuat',{})
    check('/dang-nhap' in customer.request('/don-hang')[1],'Logout revokes browser session')
    summary={'passed':len(checks),'checks':checks,'database':'disposable test database','store_data_modified':False,'screenshots':len(list(OUT.glob('*.png')))}
    (OUT/'summary.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2),encoding='utf-8')
    print(json.dumps({'passed':len(checks),'screenshots':summary['screenshots']},indent=2))
finally:
    if server is not None:
        server.terminate()
        try:server.wait(timeout=10)
        except subprocess.TimeoutExpired:server.kill();server.wait()
    if log is not None:log.close()
    if db is not None:db.close()
    # Only this invocation's generated database is ever dropped.
    assert re.fullmatch(r'TaiFashion_WebTest_[0-9a-f]{8}',DB)
    if created:
        master.execute('ALTER DATABASE ['+DB+'] SET SINGLE_USER WITH ROLLBACK IMMEDIATE')
        master.execute('DROP DATABASE ['+DB+']')
    master.close()
