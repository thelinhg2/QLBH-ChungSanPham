using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Dto;
using DataAcess;
namespace QuanLyBanHang_New
{
    public partial class frLoaiDanhMuc :DevComponents.DotNetBar.Office2007Form
    {
        int Status = 0;//{0=xem,1=them,2=Sua}   
        int ID;
        public  delegate void Mydelegate();
        public Mydelegate Mysender;       
        public frLoaiDanhMuc()
        {
            InitializeComponent();
        }
        public frLoaiDanhMuc(int _Status)
        {
            InitializeComponent();  
            Status = _Status;
        }
        public frLoaiDanhMuc(int _Status,int _ID)
        {
            InitializeComponent();           
            Status = _Status;
            ID = _ID;
        }  
        private void btndong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnluu_them_Click(object sender, EventArgs e)
        {
            
            if (txtLoaidanhmuc.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa nhập loại danh mục");
                txtLoaidanhmuc.BackColor = Color.Yellow;
                txtLoaidanhmuc.Focus();
                return;
            }
            TypeList_Dto MyItem = new TypeList_Dto();            
            MyItem.Type = txtLoaidanhmuc.Text.Trim();
            MyItem.DataType = txtKieudulieu.Text.Trim();
            if (Status == 1)
            {
                if (new TypeList_Dao().TypeList_Insert(MyItem) == 1)
                {
                    Mysender();
                    txtLoaidanhmuc.Clear();
                    txtKieudulieu.Clear();
                }
                else
                {
                    MessageBox.Show("Danh mục này đã tồn tại");
                    return;
                }
            }
            if (Status == 2)
            {                
                MyItem.Type_ID=ID;
                if (new TypeList_Dao().TypeList_Update(MyItem) == 1)
                {
                    Mysender();
                }
                else
                {
                    MessageBox.Show("Danh mục này đã tồn tại");
                    return;
                }
            }
            txtLoaidanhmuc.BackColor = Color.White;
           
        }
       
        private void frDanhMuc_Load(object sender, EventArgs e)
        {
            if (Status == 2)
            {
                TypeList_Dto liItem = new TypeList_Dao().TypeList_GetByID(ID);
                txtLoaidanhmuc.Text  = liItem.Type;
                txtKieudulieu.Text = liItem.DataType;
                
            }
           
            
        }

        private void btnLuu_dong_Click(object sender, EventArgs e)
        {
            TypeList_Dao Mylist = new TypeList_Dao();
            TypeList_Dto MyItem = new TypeList_Dto();
            MyItem.Type = txtLoaidanhmuc.Text.Trim();
            MyItem.DataType = txtKieudulieu.Text.Trim();
            if (Status == 1 && txtKieudulieu.Text != "")
            {
                Mylist.TypeList_Insert(MyItem);
                Mysender();
                this.Close();
            }
            if (Status == 2)
            {
                TypeList_Dto MyLiItem = new TypeList_Dto();
                MyLiItem.Type_ID = ID;
                MyLiItem.Type = txtLoaidanhmuc.Text.Trim();
                MyLiItem.DataType = txtKieudulieu.Text.Trim();
                new TypeList_Dao().TypeList_Update(MyLiItem);
                Mysender();
                this.Close();

            }

      
        }

    }
}
