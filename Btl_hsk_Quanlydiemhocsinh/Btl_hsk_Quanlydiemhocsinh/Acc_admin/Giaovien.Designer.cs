
using System;

namespace Btl_hsk_Quanlydiemhocsinh.Acc_admin
{
    partial class Giaovien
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.magv = new System.Windows.Forms.TextBox();
            this.tengv = new System.Windows.Forms.TextBox();
            this.ngaysinh = new System.Windows.Forms.TextBox();
            this.diachi = new System.Windows.Forms.TextBox();
            this.sodt = new System.Windows.Forms.TextBox();
            this.mamon = new System.Windows.Forms.TextBox();
            this.btn_add = new System.Windows.Forms.Button();
            this.btn_update = new System.Windows.Forms.Button();
            this.btn_del = new System.Windows.Forms.Button();
            this.btn_timkiem = new System.Windows.Forms.Button();
            this.rd_nam = new System.Windows.Forms.RadioButton();
            this.rd_nu = new System.Windows.Forms.RadioButton();
            this.pd_timkiem = new System.Windows.Forms.Panel();
            this.btnBaoCao2 = new System.Windows.Forms.Button();
            this.pd_gt = new System.Windows.Forms.Panel();
            this.nu = new System.Windows.Forms.RadioButton();
            this.nam = new System.Windows.Forms.RadioButton();
            this.tenmon = new System.Windows.Forms.TextBox();
            this.tengv2 = new System.Windows.Forms.TextBox();
            this.magv1 = new System.Windows.Forms.TextBox();
            this.cb_mon = new System.Windows.Forms.CheckBox();
            this.cb_gioitinh = new System.Windows.Forms.CheckBox();
            this.cb_tengv = new System.Windows.Forms.CheckBox();
            this.cb_magv = new System.Windows.Forms.CheckBox();
            this.btn_thoat = new System.Windows.Forms.Button();
            this.btn_xacnhan = new System.Windows.Forms.Button();
            this.btl_QuanlydiemhocsinhDataSet1 = new Btl_hsk_Quanlydiemhocsinh.Btl_QuanlydiemhocsinhDataSet();
            this.btl_QuanlydiemhocsinhDataSet2 = new Btl_hsk_Quanlydiemhocsinh.Btl_QuanlydiemhocsinhDataSet();
            this.btnBaoCao = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.pd_timkiem.SuspendLayout();
            this.pd_gt.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btl_QuanlydiemhocsinhDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btl_QuanlydiemhocsinhDataSet2)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(574, 23);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1002, 634);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView1.SelectionChanged += new System.EventHandler(this.Giaovien_Load);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(-4, 42);
            this.label1.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(185, 34);
            this.label1.TabIndex = 1;
            this.label1.Text = "Mã giáo viên :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(-4, 122);
            this.label2.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(192, 34);
            this.label2.TabIndex = 2;
            this.label2.Text = "Tên giáo viên :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(-4, 198);
            this.label3.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(137, 34);
            this.label3.TabIndex = 3;
            this.label3.Text = "Giới tính :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(-4, 283);
            this.label4.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(150, 34);
            this.label4.TabIndex = 4;
            this.label4.Text = "Ngày sinh :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(-4, 369);
            this.label5.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(116, 34);
            this.label5.TabIndex = 5;
            this.label5.Text = "Địa chỉ :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(-4, 459);
            this.label6.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(187, 34);
            this.label6.TabIndex = 6;
            this.label6.Text = "Số điện thoại :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(-4, 550);
            this.label7.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(132, 34);
            this.label7.TabIndex = 7;
            this.label7.Text = "Mã môn :";
            // 
            // magv
            // 
            this.magv.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.magv.Location = new System.Drawing.Point(190, 23);
            this.magv.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.magv.Multiline = true;
            this.magv.Name = "magv";
            this.magv.Size = new System.Drawing.Size(368, 48);
            this.magv.TabIndex = 8;
            // 
            // tengv
            // 
            this.tengv.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tengv.Location = new System.Drawing.Point(190, 102);
            this.tengv.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.tengv.Multiline = true;
            this.tengv.Name = "tengv";
            this.tengv.Size = new System.Drawing.Size(368, 48);
            this.tengv.TabIndex = 9;
            // 
            // ngaysinh
            // 
            this.ngaysinh.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ngaysinh.Location = new System.Drawing.Point(190, 264);
            this.ngaysinh.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.ngaysinh.Multiline = true;
            this.ngaysinh.Name = "ngaysinh";
            this.ngaysinh.Size = new System.Drawing.Size(368, 48);
            this.ngaysinh.TabIndex = 10;
            // 
            // diachi
            // 
            this.diachi.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.diachi.Location = new System.Drawing.Point(190, 350);
            this.diachi.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.diachi.Multiline = true;
            this.diachi.Name = "diachi";
            this.diachi.Size = new System.Drawing.Size(368, 48);
            this.diachi.TabIndex = 12;
            // 
            // sodt
            // 
            this.sodt.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sodt.Location = new System.Drawing.Point(190, 441);
            this.sodt.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.sodt.Multiline = true;
            this.sodt.Name = "sodt";
            this.sodt.Size = new System.Drawing.Size(368, 48);
            this.sodt.TabIndex = 13;
            // 
            // mamon
            // 
            this.mamon.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mamon.Location = new System.Drawing.Point(190, 531);
            this.mamon.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.mamon.Multiline = true;
            this.mamon.Name = "mamon";
            this.mamon.Size = new System.Drawing.Size(368, 48);
            this.mamon.TabIndex = 14;
            // 
            // btn_add
            // 
            this.btn_add.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_add.Location = new System.Drawing.Point(2, 614);
            this.btn_add.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btn_add.Name = "btn_add";
            this.btn_add.Size = new System.Drawing.Size(150, 44);
            this.btn_add.TabIndex = 16;
            this.btn_add.Text = "Thêm";
            this.btn_add.UseVisualStyleBackColor = true;
            this.btn_add.Click += new System.EventHandler(this.button1_Click);
            // 
            // btn_update
            // 
            this.btn_update.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_update.Location = new System.Drawing.Point(190, 614);
            this.btn_update.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btn_update.Name = "btn_update";
            this.btn_update.Size = new System.Drawing.Size(150, 44);
            this.btn_update.TabIndex = 17;
            this.btn_update.Text = "Sửa";
            this.btn_update.UseVisualStyleBackColor = true;
            this.btn_update.Click += new System.EventHandler(this.button2_Click);
            // 
            // btn_del
            // 
            this.btn_del.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_del.Location = new System.Drawing.Point(190, 670);
            this.btn_del.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btn_del.Name = "btn_del";
            this.btn_del.Size = new System.Drawing.Size(150, 44);
            this.btn_del.TabIndex = 18;
            this.btn_del.Text = "Xoá";
            this.btn_del.UseVisualStyleBackColor = true;
            this.btn_del.Click += new System.EventHandler(this.button3_Click);
            // 
            // btn_timkiem
            // 
            this.btn_timkiem.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_timkiem.Location = new System.Drawing.Point(363, 614);
            this.btn_timkiem.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btn_timkiem.Name = "btn_timkiem";
            this.btn_timkiem.Size = new System.Drawing.Size(150, 44);
            this.btn_timkiem.TabIndex = 19;
            this.btn_timkiem.Text = "Tìm kiếm";
            this.btn_timkiem.UseVisualStyleBackColor = true;
            this.btn_timkiem.Click += new System.EventHandler(this.btn_timkiem_Click);
            // 
            // rd_nam
            // 
            this.rd_nam.AutoSize = true;
            this.rd_nam.Location = new System.Drawing.Point(190, 198);
            this.rd_nam.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.rd_nam.Name = "rd_nam";
            this.rd_nam.Size = new System.Drawing.Size(87, 29);
            this.rd_nam.TabIndex = 20;
            this.rd_nam.Text = "Nam";
            this.rd_nam.UseVisualStyleBackColor = true;
            // 
            // rd_nu
            // 
            this.rd_nu.AutoSize = true;
            this.rd_nu.Checked = true;
            this.rd_nu.Location = new System.Drawing.Point(336, 198);
            this.rd_nu.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.rd_nu.Name = "rd_nu";
            this.rd_nu.Size = new System.Drawing.Size(70, 29);
            this.rd_nu.TabIndex = 21;
            this.rd_nu.TabStop = true;
            this.rd_nu.Text = "Nữ";
            this.rd_nu.UseVisualStyleBackColor = true;
            // 
            // pd_timkiem
            // 
            this.pd_timkiem.Controls.Add(this.btnBaoCao2);
            this.pd_timkiem.Controls.Add(this.pd_gt);
            this.pd_timkiem.Controls.Add(this.tenmon);
            this.pd_timkiem.Controls.Add(this.tengv2);
            this.pd_timkiem.Controls.Add(this.magv1);
            this.pd_timkiem.Controls.Add(this.cb_mon);
            this.pd_timkiem.Controls.Add(this.cb_gioitinh);
            this.pd_timkiem.Controls.Add(this.cb_tengv);
            this.pd_timkiem.Controls.Add(this.cb_magv);
            this.pd_timkiem.Controls.Add(this.btn_thoat);
            this.pd_timkiem.Controls.Add(this.btn_xacnhan);
            this.pd_timkiem.Location = new System.Drawing.Point(3, 3);
            this.pd_timkiem.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pd_timkiem.Name = "pd_timkiem";
            this.pd_timkiem.Size = new System.Drawing.Size(560, 711);
            this.pd_timkiem.TabIndex = 22;
            this.pd_timkiem.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // btnBaoCao2
            // 
            this.btnBaoCao2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBaoCao2.Location = new System.Drawing.Point(201, 530);
            this.btnBaoCao2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnBaoCao2.Name = "btnBaoCao2";
            this.btnBaoCao2.Size = new System.Drawing.Size(156, 73);
            this.btnBaoCao2.TabIndex = 21;
            this.btnBaoCao2.Text = "Báo cáo";
            this.btnBaoCao2.UseVisualStyleBackColor = true;
            this.btnBaoCao2.Click += new System.EventHandler(this.btnBaoCao2_Click);
            // 
            // pd_gt
            // 
            this.pd_gt.Controls.Add(this.nu);
            this.pd_gt.Controls.Add(this.nam);
            this.pd_gt.Location = new System.Drawing.Point(238, 264);
            this.pd_gt.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pd_gt.Name = "pd_gt";
            this.pd_gt.Size = new System.Drawing.Size(316, 69);
            this.pd_gt.TabIndex = 18;
            // 
            // nu
            // 
            this.nu.AutoSize = true;
            this.nu.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nu.Location = new System.Drawing.Point(172, 23);
            this.nu.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.nu.Name = "nu";
            this.nu.Size = new System.Drawing.Size(84, 38);
            this.nu.TabIndex = 1;
            this.nu.TabStop = true;
            this.nu.Text = "Nữ";
            this.nu.UseVisualStyleBackColor = true;
            // 
            // nam
            // 
            this.nam.AutoSize = true;
            this.nam.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nam.Location = new System.Drawing.Point(6, 23);
            this.nam.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.nam.Name = "nam";
            this.nam.Size = new System.Drawing.Size(104, 38);
            this.nam.TabIndex = 0;
            this.nam.TabStop = true;
            this.nam.Text = "Nam";
            this.nam.UseVisualStyleBackColor = true;
            // 
            // tenmon
            // 
            this.tenmon.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tenmon.Location = new System.Drawing.Point(238, 391);
            this.tenmon.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.tenmon.Multiline = true;
            this.tenmon.Name = "tenmon";
            this.tenmon.Size = new System.Drawing.Size(312, 56);
            this.tenmon.TabIndex = 17;
            // 
            // tengv2
            // 
            this.tengv2.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tengv2.Location = new System.Drawing.Point(238, 164);
            this.tengv2.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.tengv2.Multiline = true;
            this.tengv2.Name = "tengv2";
            this.tengv2.Size = new System.Drawing.Size(312, 56);
            this.tengv2.TabIndex = 16;
            // 
            // magv1
            // 
            this.magv1.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.magv1.Location = new System.Drawing.Point(238, 39);
            this.magv1.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.magv1.Multiline = true;
            this.magv1.Name = "magv1";
            this.magv1.Size = new System.Drawing.Size(312, 56);
            this.magv1.TabIndex = 15;
            // 
            // cb_mon
            // 
            this.cb_mon.AutoSize = true;
            this.cb_mon.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cb_mon.Location = new System.Drawing.Point(6, 411);
            this.cb_mon.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.cb_mon.Name = "cb_mon";
            this.cb_mon.Size = new System.Drawing.Size(241, 38);
            this.cb_mon.TabIndex = 14;
            this.cb_mon.Text = "Môn giảng dạy :";
            this.cb_mon.UseVisualStyleBackColor = true;
            this.cb_mon.CheckedChanged += new System.EventHandler(this.cb_mon_CheckedChanged);
            // 
            // cb_gioitinh
            // 
            this.cb_gioitinh.AutoSize = true;
            this.cb_gioitinh.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cb_gioitinh.Location = new System.Drawing.Point(6, 292);
            this.cb_gioitinh.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.cb_gioitinh.Name = "cb_gioitinh";
            this.cb_gioitinh.Size = new System.Drawing.Size(169, 38);
            this.cb_gioitinh.TabIndex = 13;
            this.cb_gioitinh.Text = "Giới tính :";
            this.cb_gioitinh.UseVisualStyleBackColor = true;
            this.cb_gioitinh.CheckedChanged += new System.EventHandler(this.cb_gioitinh_CheckedChanged);
            // 
            // cb_tengv
            // 
            this.cb_tengv.AutoSize = true;
            this.cb_tengv.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cb_tengv.Location = new System.Drawing.Point(6, 183);
            this.cb_tengv.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.cb_tengv.Name = "cb_tengv";
            this.cb_tengv.Size = new System.Drawing.Size(224, 38);
            this.cb_tengv.TabIndex = 12;
            this.cb_tengv.Text = "Tên giáo viên :";
            this.cb_tengv.UseVisualStyleBackColor = true;
            this.cb_tengv.CheckedChanged += new System.EventHandler(this.cb_tengv_CheckedChanged);
            // 
            // cb_magv
            // 
            this.cb_magv.AutoSize = true;
            this.cb_magv.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cb_magv.Location = new System.Drawing.Point(6, 58);
            this.cb_magv.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.cb_magv.Name = "cb_magv";
            this.cb_magv.Size = new System.Drawing.Size(217, 38);
            this.cb_magv.TabIndex = 11;
            this.cb_magv.Text = "Mã giáo viên :";
            this.cb_magv.UseVisualStyleBackColor = true;
            this.cb_magv.CheckedChanged += new System.EventHandler(this.cb_magv_CheckedChanged_1);
            // 
            // btn_thoat
            // 
            this.btn_thoat.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_thoat.Location = new System.Drawing.Point(394, 530);
            this.btn_thoat.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btn_thoat.Name = "btn_thoat";
            this.btn_thoat.Size = new System.Drawing.Size(156, 73);
            this.btn_thoat.TabIndex = 20;
            this.btn_thoat.Text = "Quay lại";
            this.btn_thoat.UseVisualStyleBackColor = true;
            this.btn_thoat.Click += new System.EventHandler(this.btn_thoat_Click);
            // 
            // btn_xacnhan
            // 
            this.btn_xacnhan.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_xacnhan.Location = new System.Drawing.Point(8, 530);
            this.btn_xacnhan.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btn_xacnhan.Name = "btn_xacnhan";
            this.btn_xacnhan.Size = new System.Drawing.Size(156, 73);
            this.btn_xacnhan.TabIndex = 19;
            this.btn_xacnhan.Text = "Xác nhận";
            this.btn_xacnhan.UseVisualStyleBackColor = true;
            this.btn_xacnhan.Click += new System.EventHandler(this.btn_xacnhan_Click_1);
            // 
            // btl_QuanlydiemhocsinhDataSet1
            // 
            this.btl_QuanlydiemhocsinhDataSet1.DataSetName = "Btl_QuanlydiemhocsinhDataSet";
            this.btl_QuanlydiemhocsinhDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // btl_QuanlydiemhocsinhDataSet2
            // 
            this.btl_QuanlydiemhocsinhDataSet2.DataSetName = "Btl_QuanlydiemhocsinhDataSet";
            this.btl_QuanlydiemhocsinhDataSet2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // btnBaoCao
            // 
            this.btnBaoCao.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBaoCao.Location = new System.Drawing.Point(2, 670);
            this.btnBaoCao.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnBaoCao.Name = "btnBaoCao";
            this.btnBaoCao.Size = new System.Drawing.Size(150, 44);
            this.btnBaoCao.TabIndex = 23;
            this.btnBaoCao.Text = "Báo cáo";
            this.btnBaoCao.UseVisualStyleBackColor = true;
            this.btnBaoCao.Click += new System.EventHandler(this.btnBaoCao_Click);
            // 
            // Giaovien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1600, 758);
            this.Controls.Add(this.pd_timkiem);
            this.Controls.Add(this.rd_nu);
            this.Controls.Add(this.rd_nam);
            this.Controls.Add(this.btn_timkiem);
            this.Controls.Add(this.btn_del);
            this.Controls.Add(this.btn_update);
            this.Controls.Add(this.btn_add);
            this.Controls.Add(this.mamon);
            this.Controls.Add(this.sodt);
            this.Controls.Add(this.diachi);
            this.Controls.Add(this.ngaysinh);
            this.Controls.Add(this.tengv);
            this.Controls.Add(this.magv);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnBaoCao);
            this.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Name = "Giaovien";
            this.Text = "Giaovien";
            this.Load += new System.EventHandler(this.Giaovien_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.pd_timkiem.ResumeLayout(false);
            this.pd_timkiem.PerformLayout();
            this.pd_gt.ResumeLayout(false);
            this.pd_gt.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btl_QuanlydiemhocsinhDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btl_QuanlydiemhocsinhDataSet2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }


        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox magv;
        private System.Windows.Forms.TextBox tengv;
        private System.Windows.Forms.TextBox ngaysinh;
        private System.Windows.Forms.TextBox diachi;
        private System.Windows.Forms.TextBox sodt;
        private System.Windows.Forms.TextBox mamon;
        private System.Windows.Forms.Button btn_add;
        private System.Windows.Forms.Button btn_update;
        private System.Windows.Forms.Button btn_del;
        private System.Windows.Forms.Button btn_timkiem;
        private System.Windows.Forms.RadioButton rd_nam;
        private System.Windows.Forms.RadioButton rd_nu;
        private System.Windows.Forms.Panel pd_timkiem;
        private System.Windows.Forms.Panel pd_gt;
        private System.Windows.Forms.RadioButton nu;
        private System.Windows.Forms.RadioButton nam;
        private System.Windows.Forms.TextBox tenmon;
        private System.Windows.Forms.TextBox tengv2;
        private System.Windows.Forms.TextBox magv1;
        private System.Windows.Forms.CheckBox cb_mon;
        private System.Windows.Forms.CheckBox cb_gioitinh;
        private System.Windows.Forms.CheckBox cb_tengv;
        private System.Windows.Forms.CheckBox cb_magv;
        private System.Windows.Forms.Button btn_thoat;
        private System.Windows.Forms.Button btn_xacnhan;
        private Btl_QuanlydiemhocsinhDataSet btl_QuanlydiemhocsinhDataSet1;
        private Btl_QuanlydiemhocsinhDataSet btl_QuanlydiemhocsinhDataSet2;
        private System.Windows.Forms.Button btnBaoCao;
        private System.Windows.Forms.Button btnBaoCao2;
    }
}