BO SOURCE C# WINDOWS FORMS - 3 BAI
=================================

1. YEU CAU MOI TRUONG
- Windows va Visual Studio co ho tro Windows Forms.
- Tat ca project da chuyen sang .NET Framework 4.8 de phu hop voi Visual Studio hien dai.
- Neu van bao thieu reference assemblies, mo Visual Studio Installer > Modify > Individual components,
  chon .NET Framework 4.8 targeting pack (va .NET Framework 4.8 SDK neu co), sau do cai dat.
- Hoac cai .NET Framework 4.8 Developer Pack tu trang Microsoft.
- Khong can cai them thu vien ben ngoai.

2. MO SOLUTION
- Giai nen file ZIP.
- Mo file QuanLyWinForms_3Bai.sln bang Visual Studio.
- Build > Build Solution.
- Ca 3 project la 3 chuong trinh rieng, khong chay dong thoi mac dinh.
- Muon chay bai nao: chuot phai vao project bai do > Set as StartUp Project > nhan F5.

3. CAC PROJECT
- QuanLyThietBi_Bai1: CRUD danh muc thiet bi, BindingList, BindingSource, DataGridView tu tao cot, ErrorProvider.
- QuanLyKho_Bai2: CRUD san pham, chon anh, nhap/xuat CSV, StatusStrip va xac nhan thoat.
- QuanLySieuThi_Bai3: MDI, quan ly san pham, quan ly nhap/xuat, bao cao async/await, Task.Run, ProgressBar va dong bo du lieu moi 2 giay bang Invoke.

4. LUU Y DU LIEU
- Bai 1 va Bai 3 dang luu du lieu trong bo nho khi chuong trinh chay. Dong chuong trinh se mat du lieu neu chua xuat CSV.
- Bai 2 co the xuat va nhap danh sach bang CSV.
- Anh san pham duoc luu bang duong dan file. Neu di chuyen/xoa file anh goc thi PictureBox khong hien thi duoc anh.
- Du lieu mau duoc tao san de de kiem tra giao dien; co the xoa hoac sua lai.

5. KIEM TRA BAI 3
- Mo menu Danh muc > Quan ly Sản phẩm de mo form con san pham.
- Mo menu Bao cao > Thong ke Doanh thu, bam Tải Báo Cáo Doanh Thu. ProgressBar o Form Cha se chay; trong luc do co the di chuyen form va mo form con khac.
- Form bao cao tu dong chay tien trinh dong bo moi 2 giay. Nhan Dung dong bo / Bat dau dong bo de dieu khien.

GHI CHU
- Tat ca giao dien duoc tao bang code trong cac file .cs, khong can file Designer.
- Source viet bang cu phap co ban, khong su dung LINQ hay thu vien ngoai.


GHI CHU BAN CAP NHAT
- Bai 2 va Bai 3 da sap xep lai giao dien bang TableLayoutPanel de tranh cac vung Dock bi che len nhau.
- DataGridView duoc dat vao hang rieng, co the thay danh sach ngay ben duoi khu vuc nhap lieu.
- Sau khi them moi, dong vua them se duoc chon va tu dong cuon den vi tri hien thi.
- Bai 3 da ap dung cung cach bo tri cho danh muc san pham, nhap/xuat va bang nhat ky dong bo.
