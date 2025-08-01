using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using Business;
using Dto;
using DataAcess;
namespace QuanLyBanHang_New
{
    public partial class frMain : DevComponents.DotNetBar.Office2007RibbonForm
    {
        public static frBanhang frBanhang = null;
        public static frDanhSachDanhMuc frDsDanhMuc = null;
        public static mnNhomHang frDanhSachMatHang = null;
        public static frDanhSachKho frDachSachKho = null;
        public static frQLHoaDonBanHang frHoaDonBanHang = null;
        public static frDanhSachKhachHang frDanhSachKhachHang = null;
        public static frDanhSachNhaCungCap frDanhSachNhaCungCap = null;
        public static frMuaHang frMuaHang = null;
        public static frQLHoaDonMuaHang frQLHoaDonMuaHang = null;
        public static frDanhSachPhieuThu frDanhDachPhieuThu = null;
        public static frDanhSachPhieuChi frDanhSachPhieuChi = null;
        public static frDanhSachCongNo frDanhSachCongNo = null;
        public static frDanhSachTonKho frDanhSachTonKho = null;
        public static frHangKhachTra frHangKhachTra = null;
        public static frQLHoaDonHangKhachTra frQLHoaDonHangKhachTra = null;
        public static frDanhSachChiHangKhachTraLai frDanhSachChiHangKhachTraLai = null;
        public static frDanhSachDuNoDauKy frDanhSachDuNoDauKy = null;
        public static frDanhSachTonKhoDauKy frDanhSachTonKhoDauKy = null;
        public static frBaoCaoTongHop frBaoCaoTongHop = null;
        public static frDanhSachCongNoNCC frDanhSachConNoNCC = null;
        public static frDanhSachDuNoDauKyBenMua frDanhSachDuNoDauKyBenMua = null;
        public static frDanhSachUser frDanhSachUser = null;
        public static frDanhSachChiNoiBo frDanhSachChiNoiBo = null;
        public static frBaoCaoQuyTienMat frBaoCaoQuyTienMat = null;
        public static frQLHoaDonBanHangDaXoa frQLHoaDonBanHangDaXoa = null;
        public static frDanhSachLogHeThong frDanhSachLogHeThong = null;
        public static frChamSocKhachHang frChamSocKhachHang = null;
        public static frHangTraNhaCungCap frHangTraNhaCungCap = null;
        public static frQLHangTraNhaCungCap frQLHangTraNhaCungCap = null;
        public static frDanhDachPhieuNhanTienNCC frDanhDachPhieuNhanTienNCC = null;
        public static frDanhSachThuNoiBo frDanhSachThuNoiBo = null;
        public static frBaoCaoNhapXuatTon frBaoCaoNhapXuatTon = null;
        public static frDanhSachGiaVon frDanhSachGiaVon = null;
        public frMain()
        {
            InitializeComponent();

        }

        private void TabMain_TabItemClose(object sender, TabStripActionEventArgs e)
        {
            TabItem tab = TabMain.SelectedTab;
            TabMain.Tabs.Remove(tab);
            foreach (Control c in tab.AttachedControl.Controls)
            {
                c.Dispose();
            }
            if (tab.AttachedControl.Controls.Count == 0)
            {
                panel1.Visible = true;
            }
        }

        private void btnDanhmucchung_Click(object sender, EventArgs e)
        {

            if (frDsDanhMuc == null || frDsDanhMuc.IsDisposed)
            {
                frDsDanhMuc = new frDanhSachDanhMuc();
                frDsDanhMuc.TopLevel = false;
                frDsDanhMuc.Dock = DockStyle.Fill;
                frDsDanhMuc.FormBorderStyle = FormBorderStyle.None;
                TabItem tab = TabMain.CreateTab(frDsDanhMuc.Text);
                tab.AttachedControl.Controls.Add(frDsDanhMuc);
                TabMain.SelectedTabIndex = TabMain.Tabs.Count - 1;
                frDsDanhMuc.Show();
            }
            else
            {
                frDsDanhMuc.Activate();
                for (int i = 0; i < TabMain.Tabs.Count; i++)
                {
                    if (TabMain.Tabs[i].Text == frDsDanhMuc.Text)
                    {
                        TabMain.SelectedTabIndex = i;
                        return;
                    }
                }
            }
        }
        private void btnMatHang_Click(object sender, EventArgs e)
        {
            if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Nhập mã sản phẩm") != true && Config._UserInfo.Permission.Contains("Quản lý sản phẩm")!=true)
            {
                MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                return;
            }
            if (frDanhSachMatHang == null || frDanhSachMatHang.IsDisposed)
            {
                frDanhSachMatHang = new mnNhomHang();
                frDanhSachMatHang.TopLevel = false;
                frDanhSachMatHang.Dock = DockStyle.Fill;
                frDanhSachMatHang.FormBorderStyle = FormBorderStyle.None;
                TabItem tab = TabMain.CreateTab(frDanhSachMatHang.Text);
                tab.AttachedControl.Controls.Add(frDanhSachMatHang);
                TabMain.SelectedTabIndex = TabMain.Tabs.Count - 1;
                frDanhSachMatHang.Show();
            }
            else
            {
                frDanhSachMatHang.Activate();
                for (int i = 0; i < TabMain.Tabs.Count; i++)
                {

                    if (TabMain.Tabs[i].Text == frDanhSachMatHang.Text)
                    {
                        TabMain.SelectedTabIndex = i;
                        return;
                    }
                }
            }

        }

        private void btnBanHang_Click(object sender, EventArgs e)
        {
            if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Xuất kho") != true)
            {
                MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                return;
            }
            frBanhang fr = new frBanhang();
            fr.StartPosition = FormStartPosition.CenterScreen;
            fr.Show();

        }

        private void btnKhoHang_Click(object sender, EventArgs e)
        {
            if (frDachSachKho == null || frDachSachKho.IsDisposed)
            {
                frDachSachKho = new frDanhSachKho();
                frDachSachKho.TopLevel = false;
                frDachSachKho.Dock = DockStyle.Fill;
                frDachSachKho.FormBorderStyle = FormBorderStyle.None;
                TabItem tab = TabMain.CreateTab(frDachSachKho.Text);
                tab.AttachedControl.Controls.Add(frDachSachKho);
                TabMain.SelectedTabIndex = TabMain.Tabs.Count - 1;
                frDachSachKho.Show();
            }
            else
            {
                frDachSachKho.Activate();
                for (int i = 0; i < TabMain.Tabs.Count; i++)
                {

                    if (TabMain.Tabs[i].Text == frDachSachKho.Text)
                    {
                        TabMain.SelectedTabIndex = i;
                        return;
                    }
                }
            }


        }

        private void btnThongTinCty_Click(object sender, EventArgs e)
        {
            frThongTinCongTy fr = new frThongTinCongTy();
            fr.StartPosition = FormStartPosition.CenterScreen;
            fr.ShowDialog();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btndoimatkhau_Click(object sender, EventArgs e)
        {
            frChangedPassword fr = new frChangedPassword();
            fr.StartPosition = FormStartPosition.CenterScreen;
            fr.ShowDialog();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            frLogin fr = new frLogin();
            fr.StartPosition = FormStartPosition.CenterScreen;
            fr.ShowDialog();
        }

        private void btnQLHoaDonBangHang_Click(object sender, EventArgs e)
        {
            if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Xuất kho") != true && Config._UserInfo.Permission.Contains("Xem hóa đơn") != true)
            {
                MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                return;
            }
            if (frHoaDonBanHang == null || frHoaDonBanHang.IsDisposed)
            {
                frHoaDonBanHang = new frQLHoaDonBanHang();
                frHoaDonBanHang.TopLevel = false;
                frHoaDonBanHang.Dock = DockStyle.Fill;
                frHoaDonBanHang.FormBorderStyle = FormBorderStyle.None;
                TabItem tab = TabMain.CreateTab(frHoaDonBanHang.Text);
                tab.AttachedControl.Controls.Add(frHoaDonBanHang);
                TabMain.SelectedTabIndex = TabMain.Tabs.Count - 1;
                frHoaDonBanHang.Show();
            }
            else
            {
                frHoaDonBanHang.Activate();
                for (int i = 0; i < TabMain.Tabs.Count; i++)
                {

                    if (TabMain.Tabs[i].Text == frHoaDonBanHang.Text)
                    {
                        TabMain.SelectedTabIndex = i;
                        return;
                    }
                }
            }
        }
        private void btnLogout_Click(object sender, EventArgs e)
        {
            Config._UserInfo = null;
        }

        private void btnDanhSachKhachHang_Click(object sender, EventArgs e)
        {
            if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Quản lý khách hàng") != true)
            {
                MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                return;
            }
            if (frDanhSachKhachHang == null || frDanhSachKhachHang.IsDisposed)
            {
                frDanhSachKhachHang = new frDanhSachKhachHang();
                frDanhSachKhachHang.TopLevel = false;
                frDanhSachKhachHang.Dock = DockStyle.Fill;
                frDanhSachKhachHang.FormBorderStyle = FormBorderStyle.None;
                TabItem tab = TabMain.CreateTab(frDanhSachKhachHang.Text);
                tab.AttachedControl.Controls.Add(frDanhSachKhachHang);
                TabMain.SelectedTabIndex = TabMain.Tabs.Count - 1;
                frDanhSachKhachHang.Show();
            }
            else
            {
                frDanhSachKhachHang.Activate();
                for (int i = 0; i < TabMain.Tabs.Count; i++)
                {

                    if (TabMain.Tabs[i].Text == frDanhSachKhachHang.Text)
                    {
                        TabMain.SelectedTabIndex = i;
                        return;
                    }
                }
            }

        }

        private void btnDanhSachNhaCungCap_Click(object sender, EventArgs e)
        {
            if (frDanhSachNhaCungCap == null || frDanhSachNhaCungCap.IsDisposed)
            {
                frDanhSachNhaCungCap = new frDanhSachNhaCungCap();
                frDanhSachNhaCungCap.TopLevel = false;
                frDanhSachNhaCungCap.Dock = DockStyle.Fill;
                frDanhSachNhaCungCap.FormBorderStyle = FormBorderStyle.None;
                TabItem tab = TabMain.CreateTab(frDanhSachNhaCungCap.Text);
                tab.AttachedControl.Controls.Add(frDanhSachNhaCungCap);
                TabMain.SelectedTabIndex = TabMain.Tabs.Count - 1;
                frDanhSachNhaCungCap.Show();
            }
            else
            {
                frDanhSachNhaCungCap.Activate();
                for (int i = 0; i < TabMain.Tabs.Count; i++)
                {

                    if (TabMain.Tabs[i].Text == frDanhSachNhaCungCap.Text)
                    {
                        TabMain.SelectedTabIndex = i;
                        return;
                    }
                }
            }


        }

        private void btnMuaHang_Click(object sender, EventArgs e)
        {
            if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Nhập kho") != true)
            {
                MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                return;
            }
            frMuaHang fr = new frMuaHang();
            fr.StartPosition = FormStartPosition.CenterScreen;
            fr.Show();
        }

        private void btnQLHoaDonMuaHang_Click(object sender, EventArgs e)
        {
            if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Nhập kho") != true && Config._UserInfo.Permission.Contains("Xem hóa đơn") != true)
            {
                MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                return;
            }

            if (frQLHoaDonMuaHang == null || frQLHoaDonMuaHang.IsDisposed)
            {
                frQLHoaDonMuaHang = new frQLHoaDonMuaHang();
                frQLHoaDonMuaHang.TopLevel = false;
                frQLHoaDonMuaHang.Dock = DockStyle.Fill;
                frQLHoaDonMuaHang.FormBorderStyle = FormBorderStyle.None;
                TabItem tab = TabMain.CreateTab(frQLHoaDonMuaHang.Text);
                tab.AttachedControl.Controls.Add(frQLHoaDonMuaHang);
                TabMain.SelectedTabIndex = TabMain.Tabs.Count - 1;
                frQLHoaDonMuaHang.Show();
            }
            else
            {
                frQLHoaDonMuaHang.Activate();
                for (int i = 0; i < TabMain.Tabs.Count; i++)
                {
                    if (TabMain.Tabs[i].Text == frQLHoaDonMuaHang.Text)
                    {
                        TabMain.SelectedTabIndex = i;
                        return;
                    }
                }
            }

        }

        private void btnThongTinPhanMem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Tác giả: Lê thế Linh ĐT:0917.398.567 Email: Thelinhg2@gmail.com");

        }

        private void btnThu_Click(object sender, EventArgs e)
        {
            if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Thu tiền bán hàng") != true && Config._UserInfo.Permission.Contains("Xem hóa đơn") != true)
            {
                MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                return;
            }
            if (frDanhDachPhieuThu == null || frDanhDachPhieuThu.IsDisposed)
            {
                frDanhDachPhieuThu = new frDanhSachPhieuThu();
                frDanhDachPhieuThu.TopLevel = false;
                frDanhDachPhieuThu.Dock = DockStyle.Fill;
                frDanhDachPhieuThu.FormBorderStyle = FormBorderStyle.None;
                TabItem tab = TabMain.CreateTab(frDanhDachPhieuThu.Text);
                tab.AttachedControl.Controls.Add(frDanhDachPhieuThu);
                TabMain.SelectedTabIndex = TabMain.Tabs.Count - 1;
                frDanhDachPhieuThu.Show();
            }
            else
            {
                frDanhDachPhieuThu.Activate();
                for (int i = 0; i < TabMain.Tabs.Count; i++)
                {
                    if (TabMain.Tabs[i].Text == frDanhDachPhieuThu.Text)
                    {
                        TabMain.SelectedTabIndex = i;
                        return;
                    }
                }
            }


        }

        private void btnChi_Click(object sender, EventArgs e)
        {
            if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Chi tiền nhập hàng") != true && Config._UserInfo.Permission.Contains("xem hóa đơn") != true)
            {
                MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                return;
            }
            if (frDanhSachPhieuChi == null || frDanhSachPhieuChi.IsDisposed)
            {
                frDanhSachPhieuChi = new frDanhSachPhieuChi();
                frDanhSachPhieuChi.TopLevel = false;
                frDanhSachPhieuChi.Dock = DockStyle.Fill;
                frDanhSachPhieuChi.FormBorderStyle = FormBorderStyle.None;
                TabItem tab = TabMain.CreateTab(frDanhSachPhieuChi.Text);
                tab.AttachedControl.Controls.Add(frDanhSachPhieuChi);
                TabMain.SelectedTabIndex = TabMain.Tabs.Count - 1;
                frDanhSachPhieuChi.Show();
            }
            else
            {
                frDanhSachPhieuChi.Activate();
                for (int i = 0; i < TabMain.Tabs.Count; i++)
                {
                    if (TabMain.Tabs[i].Text == frDanhSachPhieuChi.Text)
                    {
                        TabMain.SelectedTabIndex = i;
                        return;
                    }
                }
            }

        }

        private void btnDanhSachCongNo_Click(object sender, EventArgs e)
        {
            if (Config._UserInfo.Permission.Contains("Công nợ") == false && Config._UserInfo.IsAdmin != true)
            {
                MessageBox.Show("Bạn không có quyền vào mục này vui lòng liên hệ người quản lý");
                return;

            }
            if (frDanhSachCongNo == null || frDanhSachCongNo.IsDisposed)
            {
                frDanhSachCongNo = new frDanhSachCongNo();
                frDanhSachCongNo.TopLevel = false;
                frDanhSachCongNo.Dock = DockStyle.Fill;
                frDanhSachCongNo.FormBorderStyle = FormBorderStyle.None;
                TabItem tab = TabMain.CreateTab(frDanhSachCongNo.Text);
                tab.AttachedControl.Controls.Add(frDanhSachCongNo);
                TabMain.SelectedTabIndex = TabMain.Tabs.Count - 1;
                frDanhSachCongNo.Show();
            }
            else
            {
                frDanhSachCongNo.Activate();
                for (int i = 0; i < TabMain.Tabs.Count; i++)
                {
                    if (TabMain.Tabs[i].Text == frDanhSachCongNo.Text)
                    {
                        TabMain.SelectedTabIndex = i;
                        return;
                    }
                }
            }

        }

        private void btnTonKho_Click(object sender, EventArgs e)
        {
            if (frDanhSachTonKho == null || frDanhSachTonKho.IsDisposed)
            {
                frDanhSachTonKho = new frDanhSachTonKho();
                frDanhSachTonKho.TopLevel = false;
                frDanhSachTonKho.Dock = DockStyle.Fill;
                frDanhSachTonKho.FormBorderStyle = FormBorderStyle.None;
                TabItem tab = TabMain.CreateTab(frDanhSachTonKho.Text);
                tab.AttachedControl.Controls.Add(frDanhSachTonKho);
                TabMain.SelectedTabIndex = TabMain.Tabs.Count - 1;
                frDanhSachTonKho.Show();
            }
            else
            {
                frDanhSachTonKho.Activate();
                for (int i = 0; i < TabMain.Tabs.Count; i++)
                {
                    if (TabMain.Tabs[i].Text == frDanhSachTonKho.Text)
                    {
                        TabMain.SelectedTabIndex = i;
                        return;
                    }
                }
            }


        }

        private void btnHangTraLai_Click(object sender, EventArgs e)
        {
            if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Hàng khách trả lại") != true && Config._UserInfo.Permission.Contains("Xem hóa đơn") != true)
            {
                MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                return;
            }
            frHangKhachTra fr = new frHangKhachTra();
            fr.StartPosition = FormStartPosition.CenterScreen;
            fr.Show();

        }

        private void btnQLHangKhachTra_Click(object sender, EventArgs e)
        {
            if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Hàng khách trả lại") != true && Config._UserInfo.Permission.Contains("Xem hóa đơn") != true)
            {
                MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                return;
            }
            if (frQLHoaDonHangKhachTra == null || frQLHoaDonHangKhachTra.IsDisposed)
            {
                frQLHoaDonHangKhachTra = new frQLHoaDonHangKhachTra();
                frQLHoaDonHangKhachTra.TopLevel = false;
                frQLHoaDonHangKhachTra.Dock = DockStyle.Fill;
                frQLHoaDonHangKhachTra.FormBorderStyle = FormBorderStyle.None;
                TabItem tab = TabMain.CreateTab(frQLHoaDonHangKhachTra.Text);
                tab.AttachedControl.Controls.Add(frQLHoaDonHangKhachTra);
                TabMain.SelectedTabIndex = TabMain.Tabs.Count - 1;
                frQLHoaDonHangKhachTra.Show();
            }
            else
            {
                frQLHoaDonHangKhachTra.Activate();
                for (int i = 0; i < TabMain.Tabs.Count; i++)
                {
                    if (TabMain.Tabs[i].Text == frQLHoaDonHangKhachTra.Text)
                    {
                        TabMain.SelectedTabIndex = i;
                        return;
                    }
                }
            }

        }

        private void btnChiHangKhachTra_Click(object sender, EventArgs e)
        {
            if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Chi tiền cho khách trả hàng") != true && Config._UserInfo.Permission.Contains("Xem hóa đơn") != true)
            {
                MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                return;
            }
            if (frDanhSachChiHangKhachTraLai == null || frDanhSachChiHangKhachTraLai.IsDisposed)
            {
                frDanhSachChiHangKhachTraLai = new frDanhSachChiHangKhachTraLai();
                frDanhSachChiHangKhachTraLai.TopLevel = false;
                frDanhSachChiHangKhachTraLai.Dock = DockStyle.Fill;
                frDanhSachChiHangKhachTraLai.FormBorderStyle = FormBorderStyle.None;
                TabItem tab = TabMain.CreateTab(frDanhSachChiHangKhachTraLai.Text);
                tab.AttachedControl.Controls.Add(frDanhSachChiHangKhachTraLai);
                TabMain.SelectedTabIndex = TabMain.Tabs.Count - 1;
                frDanhSachChiHangKhachTraLai.Show();
            }
            else
            {
                frDanhSachChiHangKhachTraLai.Activate();
                for (int i = 0; i < TabMain.Tabs.Count; i++)
                {
                    if (TabMain.Tabs[i].Text == frDanhSachChiHangKhachTraLai.Text)
                    {
                        TabMain.SelectedTabIndex = i;
                        return;
                    }
                }
            }


        }
        private void btnDuNoDauKyBenBan_Click(object sender, EventArgs e)
        {
            if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Tồn đầu kỳ") != true)
            {
                MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                return;
            }

            if (frDanhSachDuNoDauKy == null || frDanhSachDuNoDauKy.IsDisposed)
            {
                frDanhSachDuNoDauKy = new frDanhSachDuNoDauKy();
                frDanhSachDuNoDauKy.TopLevel = false;
                frDanhSachDuNoDauKy.Dock = DockStyle.Fill;
                frDanhSachDuNoDauKy.FormBorderStyle = FormBorderStyle.None;
                TabItem tab = TabMain.CreateTab(frDanhSachDuNoDauKy.Text);
                tab.AttachedControl.Controls.Add(frDanhSachDuNoDauKy);
                TabMain.SelectedTabIndex = TabMain.Tabs.Count - 1;
                frDanhSachDuNoDauKy.Show();
            }
            else
            {
                frDanhSachDuNoDauKy.Activate();
                for (int i = 0; i < TabMain.Tabs.Count; i++)
                {

                    if (TabMain.Tabs[i].Text == frDanhSachDuNoDauKy.Text)
                    {
                        TabMain.SelectedTabIndex = i;
                        return;
                    }
                }
            }

        }

        private void btnDanhSachTonKhoDauKy_Click(object sender, EventArgs e)
        {
            if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Tồn đầu kỳ") != true)
            {
                MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                return;
            }
            if (frDanhSachTonKhoDauKy == null || frDanhSachTonKhoDauKy.IsDisposed)
            {
                frDanhSachTonKhoDauKy = new frDanhSachTonKhoDauKy();
                frDanhSachTonKhoDauKy.TopLevel = false;
                frDanhSachTonKhoDauKy.Dock = DockStyle.Fill;
                frDanhSachTonKhoDauKy.FormBorderStyle = FormBorderStyle.None;
                TabItem tab = TabMain.CreateTab(frDanhSachTonKhoDauKy.Text);
                tab.AttachedControl.Controls.Add(frDanhSachTonKhoDauKy);
                TabMain.SelectedTabIndex = TabMain.Tabs.Count - 1;
                frDanhSachTonKhoDauKy.Show();
            }
            else
            {
                frDanhSachTonKhoDauKy.Activate();
                for (int i = 0; i < TabMain.Tabs.Count; i++)
                {

                    if (TabMain.Tabs[i].Text == frDanhSachTonKhoDauKy.Text)
                    {
                        TabMain.SelectedTabIndex = i;
                        return;
                    }
                }
            }


        }

        private void btnBaoCaoTongHop_Click(object sender, EventArgs e)
        {
            if (Config._UserInfo.Permission.Contains("Xem báo cáo tổng hợp") == false && Config._UserInfo.IsAdmin != true)
            {
                MessageBox.Show("Bạn không có quyền vào mục này vui lòng liên hệ người quản lý");
                return;

            }
            if (frBaoCaoTongHop == null || frBaoCaoTongHop.IsDisposed)
            {
                frBaoCaoTongHop = new frBaoCaoTongHop();
                frBaoCaoTongHop.TopLevel = false;
                frBaoCaoTongHop.Dock = DockStyle.Fill;
                frBaoCaoTongHop.FormBorderStyle = FormBorderStyle.None;
                TabItem tab = TabMain.CreateTab(frBaoCaoTongHop.Text);
                tab.AttachedControl.Controls.Add(frBaoCaoTongHop);
                TabMain.SelectedTabIndex = TabMain.Tabs.Count - 1;
                frBaoCaoTongHop.Show();
            }
            else
            {
                frBaoCaoTongHop.Activate();
                for (int i = 0; i < TabMain.Tabs.Count; i++)
                {
                    if (TabMain.Tabs[i].Text == frBaoCaoTongHop.Text)
                    {
                        TabMain.SelectedTabIndex = i;
                        return;
                    }
                }
            }

        }

        private void btnDanhSachCongNoNhaCungCap_Click(object sender, EventArgs e)
        {
            if (Config._UserInfo.Permission.Contains("Công nợ") == false && Config._UserInfo.IsAdmin != true)
            {
                MessageBox.Show("Bạn không có quyền vào mục này vui lòng liên hệ người quản lý");
                return;

            }
            if (frDanhSachConNoNCC == null || frDanhSachConNoNCC.IsDisposed)
            {
                frDanhSachConNoNCC = new frDanhSachCongNoNCC();
                frDanhSachConNoNCC.TopLevel = false;
                frDanhSachConNoNCC.Dock = DockStyle.Fill;
                frDanhSachConNoNCC.FormBorderStyle = FormBorderStyle.None;
                TabItem tab = TabMain.CreateTab(frDanhSachConNoNCC.Text);
                tab.AttachedControl.Controls.Add(frDanhSachConNoNCC);
                TabMain.SelectedTabIndex = TabMain.Tabs.Count - 1;
                frDanhSachConNoNCC.Show();
            }
            else
            {
                frDanhSachConNoNCC.Activate();
                for (int i = 0; i < TabMain.Tabs.Count; i++)
                {

                    if (TabMain.Tabs[i].Text == frDanhSachConNoNCC.Text)
                    {
                        TabMain.SelectedTabIndex = i;
                        return;
                    }
                }
            }
        }

        private void btnNoDauKyBenMu_Click(object sender, EventArgs e)
        {
            if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Tồn đầu kỳ") != true)
            {
                MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                return;
            }
            if (frDanhSachDuNoDauKyBenMua == null || frDanhSachDuNoDauKyBenMua.IsDisposed)
            {
                frDanhSachDuNoDauKyBenMua = new frDanhSachDuNoDauKyBenMua();
                frDanhSachDuNoDauKyBenMua.TopLevel = false;
                frDanhSachDuNoDauKyBenMua.Dock = DockStyle.Fill;
                frDanhSachDuNoDauKyBenMua.FormBorderStyle = FormBorderStyle.None;
                TabItem tab = TabMain.CreateTab(frDanhSachDuNoDauKyBenMua.Text);
                tab.AttachedControl.Controls.Add(frDanhSachDuNoDauKyBenMua);
                TabMain.SelectedTabIndex = TabMain.Tabs.Count - 1;
                frDanhSachDuNoDauKyBenMua.Show();
            }
            else
            {
                frDanhSachDuNoDauKyBenMua.Activate();
                for (int i = 0; i < TabMain.Tabs.Count; i++)
                {

                    if (TabMain.Tabs[i].Text == frDanhSachDuNoDauKyBenMua.Text)
                    {
                        TabMain.SelectedTabIndex = i;
                        return;
                    }
                }
            }

        }

        private void TabMain_TabItemOpen(object sender, EventArgs e)
        {
            panel1.Visible = false;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (System.IO.File.Exists(Application.StartupPath + @"\Licenses.dll") == true)
            {
                string UserName, Serial;
                System.IO.StreamReader Read = new System.IO.StreamReader(Application.StartupPath + @"\Licenses.dll");
                UserName = new MachineInfo().GetVolumeSerial("C");
                Serial = Read.ReadLine();
                Read.Close();
                if (UserName != null && Serial != null)
                {
                    frRegister fr1 = new frRegister();
                    if (fr1.CheckLicenses(UserName, Serial) == true)
                    {
                        MessageBox.Show("Phần mềm đã đăng ký bản quyền");
                        return;

                    }
                }

            }
            frRegister fr = new frRegister(1);
            fr.Show();

        }

        private void btndanhsachnguoidung_Click(object sender, EventArgs e)
        {
            if (Config._UserInfo.IsAdmin != true)
            {
                MessageBox.Show("Bạn không phải là admin bạn không có quyền vào mục này");
                return;
            }
            if (frDanhSachUser == null || frDanhSachUser.IsDisposed)
            {
                frDanhSachUser = new frDanhSachUser();
                frDanhSachUser.TopLevel = false;
                frDanhSachUser.Dock = DockStyle.Fill;
                frDanhSachUser.FormBorderStyle = FormBorderStyle.None;
                TabItem tab = TabMain.CreateTab(frDanhSachUser.Text);
                tab.AttachedControl.Controls.Add(frDanhSachUser);
                TabMain.SelectedTabIndex = TabMain.Tabs.Count - 1;
                frDanhSachUser.Show();
            }
            else
            {
                frDanhSachUser.Activate();
                for (int i = 0; i < TabMain.Tabs.Count; i++)
                {

                    if (TabMain.Tabs[i].Text == frDanhSachUser.Text)
                    {
                        TabMain.SelectedTabIndex = i;
                        return;
                    }
                }
            }
        }

        private void btnChiNoiBo_Click(object sender, EventArgs e)
        {
            if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Chi nội bộ") != true)
            {
                MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                return;
            }
            if (frDanhSachUser == null || frDanhSachUser.IsDisposed)
            {
                frDanhSachChiNoiBo = new frDanhSachChiNoiBo();
                frDanhSachChiNoiBo.TopLevel = false;
                frDanhSachChiNoiBo.Dock = DockStyle.Fill;
                frDanhSachChiNoiBo.FormBorderStyle = FormBorderStyle.None;
                TabItem tab = TabMain.CreateTab(frDanhSachChiNoiBo.Text);
                tab.AttachedControl.Controls.Add(frDanhSachChiNoiBo);
                TabMain.SelectedTabIndex = TabMain.Tabs.Count - 1;
                frDanhSachChiNoiBo.Show();
            }
            else
            {
                frDanhSachChiNoiBo.Activate();
                for (int i = 0; i < TabMain.Tabs.Count; i++)
                {

                    if (TabMain.Tabs[i].Text == frDanhSachChiNoiBo.Text)
                    {
                        TabMain.SelectedTabIndex = i;
                        return;
                    }
                }
            }

        }

        private void btnQuyTienMat_Click(object sender, EventArgs e)
        {
            if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Chi nội bộ") != true)
            {
                MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                return;
            }
            frBaoCaoQuyTienMat fr = new frBaoCaoQuyTienMat();          
            fr.StartPosition = FormStartPosition.CenterScreen;
            fr.Show();
           
        }

        private void btnQLHoaDonBanHangDaXoa_Click(object sender, EventArgs e)
        {
            if (Config._UserInfo.UserNameID != 0)
            {
                MessageBox.Show("Bạn không phải là admin bạn không có quyền vào mục này");
                return;
            }
            if (frQLHoaDonBanHangDaXoa == null || frQLHoaDonBanHangDaXoa.IsDisposed)
            {
                frQLHoaDonBanHangDaXoa = new frQLHoaDonBanHangDaXoa();
                frQLHoaDonBanHangDaXoa.TopLevel = false;
                frQLHoaDonBanHangDaXoa.Dock = DockStyle.Fill;
                frQLHoaDonBanHangDaXoa.FormBorderStyle = FormBorderStyle.None;
                TabItem tab = TabMain.CreateTab(frQLHoaDonBanHangDaXoa.Text);
                tab.AttachedControl.Controls.Add(frQLHoaDonBanHangDaXoa);
                TabMain.SelectedTabIndex = TabMain.Tabs.Count - 1;
                frQLHoaDonBanHangDaXoa.Show();
            }
            else
            {
                frQLHoaDonBanHangDaXoa.Activate();
                for (int i = 0; i < TabMain.Tabs.Count; i++)
                {

                    if (TabMain.Tabs[i].Text == frQLHoaDonBanHangDaXoa.Text)
                    {
                        TabMain.SelectedTabIndex = i;
                        return;
                    }
                }
            }
        }

        private void frMain_Load(object sender, EventArgs e)
        {
            Config_Dto objConfig = new Config_Dao().Config_GetByID(1);
            if (objConfig != null && objConfig.Notes != "")
            {
                lblMessager.Text = objConfig.Notes;
            }
        }

        private void btnLogHeThong_Click(object sender, EventArgs e)
        {
            if (Config._UserInfo.UserNameID != 0)
            {
                MessageBox.Show("Bạn không phải là admin bạn không có quyền vào mục này");
                return;
            }
            if (frDanhSachLogHeThong == null || frDanhSachLogHeThong.IsDisposed)
            {
                frDanhSachLogHeThong = new frDanhSachLogHeThong();
                frDanhSachLogHeThong.TopLevel = false;
                frDanhSachLogHeThong.Dock = DockStyle.Fill;
                frDanhSachLogHeThong.FormBorderStyle = FormBorderStyle.None;
                TabItem tab = TabMain.CreateTab(frDanhSachLogHeThong.Text);
                tab.AttachedControl.Controls.Add(frDanhSachLogHeThong);
                TabMain.SelectedTabIndex = TabMain.Tabs.Count - 1;
                frDanhSachLogHeThong.Show();
            }
            else
            {
                frDanhSachLogHeThong.Activate();
                for (int i = 0; i < TabMain.Tabs.Count; i++)
                {

                    if (TabMain.Tabs[i].Text == frDanhSachLogHeThong.Text)
                    {
                        TabMain.SelectedTabIndex = i;
                        return;
                    }
                }
            }

        }

        private void btnChamSocKhachHang_Click(object sender, EventArgs e)
        {
            if (frChamSocKhachHang == null || frChamSocKhachHang.IsDisposed)
            {
                frChamSocKhachHang = new frChamSocKhachHang();
                frChamSocKhachHang.TopLevel = false;
                frChamSocKhachHang.Dock = DockStyle.Fill;
                frChamSocKhachHang.FormBorderStyle = FormBorderStyle.None;
                TabItem tab = TabMain.CreateTab(frChamSocKhachHang.Text);
                tab.AttachedControl.Controls.Add(frChamSocKhachHang);
                TabMain.SelectedTabIndex = TabMain.Tabs.Count - 1;
                frChamSocKhachHang.Show();
            }
            else
            {
                frChamSocKhachHang.Activate();
                for (int i = 0; i < TabMain.Tabs.Count; i++)
                {

                    if (TabMain.Tabs[i].Text == frChamSocKhachHang.Text)
                    {
                        TabMain.SelectedTabIndex = i;
                        return;
                    }
                }
            }

        }

        private void btnHangTraNhaCungCap_Click(object sender, EventArgs e)
        {
            if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Hàng trả nhà cung cấp") != true)
            {
                MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                return;
            }
            frHangTraNhaCungCap fr = new frHangTraNhaCungCap();
            fr.StartPosition = FormStartPosition.CenterScreen;
            fr.Show();
        }

        private void btnQLHangTraNhaCungCap_Click(object sender, EventArgs e)
        {
            if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Hàng trả nhà cung cấp") != true && Config._UserInfo.Permission.Contains("Xem hóa đơn") != true)
            {
                MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                return;
            }
            if (frQLHangTraNhaCungCap == null || frQLHangTraNhaCungCap.IsDisposed)
            {
                frQLHangTraNhaCungCap = new frQLHangTraNhaCungCap();
                frQLHangTraNhaCungCap.TopLevel = false;
                frQLHangTraNhaCungCap.Dock = DockStyle.Fill;
                frQLHangTraNhaCungCap.FormBorderStyle = FormBorderStyle.None;
                TabItem tab = TabMain.CreateTab(frQLHangTraNhaCungCap.Text);
                tab.AttachedControl.Controls.Add(frQLHangTraNhaCungCap);
                TabMain.SelectedTabIndex = TabMain.Tabs.Count - 1;
                frQLHangTraNhaCungCap.Show();
            }
            else
            {
                frQLHangTraNhaCungCap.Activate();
                for (int i = 0; i < TabMain.Tabs.Count; i++)
                {

                    if (TabMain.Tabs[i].Text == frQLHangTraNhaCungCap.Text)
                    {
                        TabMain.SelectedTabIndex = i;
                        return;
                    }
                }
            }
        }

        private void btnNhanTienTuNCC_Click(object sender, EventArgs e)
        {
            if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Thu tiền trả hàng nhà cung cấp") != true && Config._UserInfo.Permission.Contains("Xem hóa đơn") != true)
            {
                MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                return;
            }
            if (frDanhDachPhieuNhanTienNCC == null || frDanhDachPhieuNhanTienNCC.IsDisposed)
            {
                frDanhDachPhieuNhanTienNCC = new frDanhDachPhieuNhanTienNCC();
                frDanhDachPhieuNhanTienNCC.TopLevel = false;
                frDanhDachPhieuNhanTienNCC.Dock = DockStyle.Fill;
                frDanhDachPhieuNhanTienNCC.FormBorderStyle = FormBorderStyle.None;
                TabItem tab = TabMain.CreateTab(frDanhDachPhieuNhanTienNCC.Text);
                tab.AttachedControl.Controls.Add(frDanhDachPhieuNhanTienNCC);
                TabMain.SelectedTabIndex = TabMain.Tabs.Count - 1;
                frDanhDachPhieuNhanTienNCC.Show();
            }
            else
            {
                frDanhDachPhieuNhanTienNCC.Activate();
                for (int i = 0; i < TabMain.Tabs.Count; i++)
                {

                    if (TabMain.Tabs[i].Text == frDanhDachPhieuNhanTienNCC.Text)
                    {
                        TabMain.SelectedTabIndex = i;
                        return;
                    }
                }
            }
        }

        private void btnThuNoiBo_Click(object sender, EventArgs e)
        {
            if (Config._UserInfo.IsAdmin != true && Config._UserInfo.Permission.Contains("Chi nội bộ") != true)
            {
                MessageBox.Show("Bạn không có quyền vào mục này, vui lòng liên hệ Admin");
                return;
            }
            if (frDanhSachUser == null || frDanhSachUser.IsDisposed)
            {
                frDanhSachThuNoiBo = new frDanhSachThuNoiBo();
                frDanhSachThuNoiBo.TopLevel = false;
                frDanhSachThuNoiBo.Dock = DockStyle.Fill;
                frDanhSachThuNoiBo.FormBorderStyle = FormBorderStyle.None;
                TabItem tab = TabMain.CreateTab(frDanhSachThuNoiBo.Text);
                tab.AttachedControl.Controls.Add(frDanhSachThuNoiBo);
                TabMain.SelectedTabIndex = TabMain.Tabs.Count - 1;
                frDanhSachThuNoiBo.Show();
            }
            else
            {
                frDanhSachThuNoiBo.Activate();
                for (int i = 0; i < TabMain.Tabs.Count; i++)
                {

                    if (TabMain.Tabs[i].Text == frDanhSachThuNoiBo.Text)
                    {
                        TabMain.SelectedTabIndex = i;
                        return;
                    }
                }
            }
        }

        private void btnBaoCaoHDSXKD_Click(object sender, EventArgs e)
        {
            if (Config._UserInfo.Permission.Contains("Xem báo cáo tổng hợp") == false && Config._UserInfo.IsAdmin != true)
            {
                MessageBox.Show("Bạn không có quyền vào mục này vui lòng liên hệ người quản lý");
                return;

            }

            frThoiGian fr = new frThoiGian(0, 3);
            fr.StartPosition = FormStartPosition.CenterScreen;
            fr.Show();

        }

        private void btnChuyenChiNhanh_Click(object sender, EventArgs e)
        {
            for (int i = TabMain.Tabs.Count - 1; i >= 0; i--)
            {
                TabItem tab = TabMain.Tabs[i];
                TabMain.Tabs.Remove(tab);
                foreach (Control c in tab.AttachedControl.Controls)
                {
                    c.Dispose();
                }
                if (tab.AttachedControl.Controls.Count == 0)
                {
                    panel1.Visible = true;
                }

            }
            frChuyenChiNhanh fr = new frChuyenChiNhanh();
            fr.StartPosition = FormStartPosition.CenterScreen;
            fr.ShowDialog();
        }

        private void btnBaoCaoNhapXuatTon_Click(object sender, EventArgs e)
        {
            if (Config._UserInfo.Permission.Contains("Xem báo cáo tổng hợp") == false && Config._UserInfo.IsAdmin != true)
            {
                MessageBox.Show("Bạn không có quyền vào mục này vui lòng liên hệ người quản lý");
                return;

            }

            if (frBaoCaoNhapXuatTon == null || frBaoCaoNhapXuatTon.IsDisposed)
            {
                frBaoCaoNhapXuatTon = new frBaoCaoNhapXuatTon();
                frBaoCaoNhapXuatTon.TopLevel = false;
                frBaoCaoNhapXuatTon.Dock = DockStyle.Fill;
                frBaoCaoNhapXuatTon.FormBorderStyle = FormBorderStyle.None;
                TabItem tab = TabMain.CreateTab(frBaoCaoNhapXuatTon.Text);
                tab.AttachedControl.Controls.Add(frBaoCaoNhapXuatTon);
                TabMain.SelectedTabIndex = TabMain.Tabs.Count - 1;
                frBaoCaoNhapXuatTon.Show();
            }
            else
            {
                frBaoCaoNhapXuatTon.Activate();
                for (int i = 0; i < TabMain.Tabs.Count; i++)
                {

                    if (TabMain.Tabs[i].Text == frBaoCaoNhapXuatTon.Text)
                    {
                        TabMain.SelectedTabIndex = i;
                        return;
                    }
                }
            }

        }

        private void btnQuanLyGiaVon_Click(object sender, EventArgs e)
        {
            if (frDanhSachGiaVon == null || frDanhSachGiaVon.IsDisposed)
            {
                frDanhSachGiaVon = new  frDanhSachGiaVon();
                frDanhSachGiaVon.TopLevel = false;
                frDanhSachGiaVon.Dock = DockStyle.Fill;
                frDanhSachGiaVon.FormBorderStyle = FormBorderStyle.None;
                TabItem tab = TabMain.CreateTab(frDanhSachGiaVon.Text);
                tab.AttachedControl.Controls.Add(frDanhSachGiaVon);
                TabMain.SelectedTabIndex = TabMain.Tabs.Count - 1;
                frDanhSachGiaVon.Show();
            }
            else
            {
                frDanhSachGiaVon.Activate();
                for (int i = 0; i < TabMain.Tabs.Count; i++)
                {

                    if (TabMain.Tabs[i].Text == frDanhSachGiaVon.Text)
                    {
                        TabMain.SelectedTabIndex = i;
                        return;
                    }
                }
            }
        }


    }
}
