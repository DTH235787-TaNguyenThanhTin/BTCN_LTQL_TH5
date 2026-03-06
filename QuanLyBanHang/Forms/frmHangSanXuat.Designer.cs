namespace QuanLyBanHang.Forms
{
    partial class frmHangSanXuat
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtHang = new TextBox();
            txtMaHang = new TextBox();
            DiaChi = new DataGridViewTextBoxColumn();
            SDT = new DataGridViewTextBoxColumn();
            dataGridView = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            MaNV = new DataGridViewTextBoxColumn();
            TenNhanVien = new DataGridViewTextBoxColumn();
            btnXuat = new Button();
            btnNhap = new Button();
            btnTimKiem = new Button();
            btnThoat = new Button();
            btnHuyBo = new Button();
            btnLuu = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            label2 = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // txtHang
            // 
            txtHang.Location = new Point(546, 129);
            txtHang.Name = "txtHang";
            txtHang.Size = new Size(272, 31);
            txtHang.TabIndex = 67;
            // 
            // txtMaHang
            // 
            txtMaHang.Location = new Point(546, 90);
            txtMaHang.Name = "txtMaHang";
            txtMaHang.Size = new Size(272, 31);
            txtMaHang.TabIndex = 66;
            // 
            // DiaChi
            // 
            DiaChi.DataPropertyName = "DiaChi";
            DiaChi.HeaderText = "Địa chỉ";
            DiaChi.MinimumWidth = 8;
            DiaChi.Name = "DiaChi";
            DiaChi.ReadOnly = true;
            // 
            // SDT
            // 
            SDT.DataPropertyName = "SDT";
            SDT.HeaderText = "Số điện thoại";
            SDT.MinimumWidth = 8;
            SDT.Name = "SDT";
            SDT.ReadOnly = true;
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { ID, MaNV, TenNhanVien, SDT, DiaChi });
            dataGridView.Location = new Point(17, 250);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.ReadOnly = true;
            dataGridView.RowHeadersWidth = 62;
            dataGridView.Size = new Size(1184, 334);
            dataGridView.TabIndex = 65;
            // 
            // ID
            // 
            ID.DataPropertyName = "ID";
            ID.HeaderText = "ID";
            ID.MinimumWidth = 8;
            ID.Name = "ID";
            ID.ReadOnly = true;
            // 
            // MaNV
            // 
            MaNV.DataPropertyName = "MaNV";
            MaNV.HeaderText = "Mã Nhân Viên";
            MaNV.MinimumWidth = 8;
            MaNV.Name = "MaNV";
            MaNV.ReadOnly = true;
            // 
            // TenNhanVien
            // 
            TenNhanVien.DataPropertyName = "TenNhanVien";
            TenNhanVien.HeaderText = "Tên Nhân Viên";
            TenNhanVien.MinimumWidth = 8;
            TenNhanVien.Name = "TenNhanVien";
            TenNhanVien.ReadOnly = true;
            // 
            // btnXuat
            // 
            btnXuat.Location = new Point(1009, 203);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(104, 41);
            btnXuat.TabIndex = 64;
            btnXuat.Text = "Xuất…";
            btnXuat.UseVisualStyleBackColor = true;
            btnXuat.Click += btnXuat_Click;
            // 
            // btnNhap
            // 
            btnNhap.Location = new Point(899, 203);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(104, 41);
            btnNhap.TabIndex = 63;
            btnNhap.Text = "Nhập…";
            btnNhap.UseVisualStyleBackColor = true;
            btnNhap.Click += btnNhap_Click;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(789, 203);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(104, 41);
            btnTimKiem.TabIndex = 62;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(679, 203);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(104, 41);
            btnThoat.TabIndex = 61;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            
            // 
            // btnHuyBo
            // 
            btnHuyBo.Location = new Point(569, 203);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(104, 41);
            btnHuyBo.TabIndex = 60;
            btnHuyBo.Text = "Hủy bỏ";
            btnHuyBo.UseVisualStyleBackColor = true;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(459, 203);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(104, 41);
            btnLuu.TabIndex = 59;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(349, 203);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(104, 41);
            btnXoa.TabIndex = 58;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(239, 203);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(104, 41);
            btnSua.TabIndex = 57;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(129, 203);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(104, 41);
            btnThem.TabIndex = 56;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(346, 132);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(152, 32);
            label2.TabIndex = 51;
            label2.Text = "Tên Hãng (*):";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(346, 87);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(182, 32);
            label1.TabIndex = 50;
            label1.Text = "Mã Hãng SX (*):";
            // 
            // frmHangSanXuat
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1220, 623);
            Controls.Add(txtHang);
            Controls.Add(txtMaHang);
            Controls.Add(dataGridView);
            Controls.Add(btnXuat);
            Controls.Add(btnNhap);
            Controls.Add(btnTimKiem);
            Controls.Add(btnThoat);
            Controls.Add(btnHuyBo);
            Controls.Add(btnLuu);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmHangSanXuat";
            Text = "frmHangSanXuat";
            Load += frmHangSanXuat_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtHang;
        private TextBox txtMaHang;
        private DataGridViewTextBoxColumn DiaChi;
        private DataGridViewTextBoxColumn SDT;
        private DataGridView dataGridView;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn MaNV;
        private DataGridViewTextBoxColumn TenNhanVien;
        private Button btnXuat;
        private Button btnNhap;
        private Button btnTimKiem;
        private Button btnThoat;
        private Button btnHuyBo;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private Label label2;
        private Label label1;
    }
}