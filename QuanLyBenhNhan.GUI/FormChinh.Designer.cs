namespace QuanLyBenhNhan.GUI
{
    partial class FormChinh
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            mnuChucNang = new ToolStripMenuItem();
            mnuThongKe = new ToolStripMenuItem();
            mnuBieuDo = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            label1 = new Label();
            label2 = new Label();
            txtMaBN = new TextBox();
            label3 = new Label();
            txtTenBN = new TextBox();
            label4 = new Label();
            cboTinhTrang = new ComboBox();
            label5 = new Label();
            txtGhiChu = new TextBox();
            label6 = new Label();
            cboLayNhiemTu = new ComboBox();
            groupBox1 = new GroupBox();
            dgvBenhNhan = new DataGridView();
            btnCapNhat = new Button();
            btnThoat = new Button();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBenhNhan).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuChucNang });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1096, 33);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuChucNang
            // 
            mnuChucNang.DropDownItems.AddRange(new ToolStripItem[] { mnuThongKe, mnuBieuDo, mnuThoat });
            mnuChucNang.Name = "mnuChucNang";
            mnuChucNang.Size = new Size(113, 29);
            mnuChucNang.Text = "Chức năng";
            // 
            // mnuThongKe
            // 
            mnuThongKe.Name = "mnuThongKe";
            mnuThongKe.Size = new Size(323, 34);
            mnuThongKe.Text = "Thống kê       Ctrl+R";
            mnuThongKe.Click += mnuThongKe_Click;
            // 
            // mnuBieuDo
            // 
            mnuBieuDo.Name = "mnuBieuDo";
            mnuBieuDo.Size = new Size(323, 34);
            mnuBieuDo.Text = "Biểu đồ thống kê     Ctrl+T";
            mnuBieuDo.Click += mnuBieuDo_Click;
            // 
            // mnuThoat
            // 
            mnuThoat.Name = "mnuThoat";
            mnuThoat.Size = new Size(323, 34);
            mnuThoat.Text = "Thoát";
            mnuThoat.Click += mnuThoat_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13F);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(267, 56);
            label1.Name = "label1";
            label1.Size = new Size(501, 36);
            label1.TabIndex = 1;
            label1.Text = "Thông Tin Ca Bệnh COVID-19 tại Việt Nam";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 112);
            label2.Name = "label2";
            label2.Size = new Size(69, 25);
            label2.TabIndex = 2;
            label2.Text = "Mã BN:";
            // 
            // txtMaBN
            // 
            txtMaBN.Location = new Point(159, 109);
            txtMaBN.MaxLength = 6;
            txtMaBN.Name = "txtMaBN";
            txtMaBN.Size = new Size(167, 31);
            txtMaBN.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(30, 158);
            label3.Name = "label3";
            label3.Size = new Size(70, 25);
            label3.TabIndex = 4;
            label3.Text = "Tên BN:";
            // 
            // txtTenBN
            // 
            txtTenBN.Location = new Point(159, 158);
            txtTenBN.MaxLength = 6;
            txtTenBN.Name = "txtTenBN";
            txtTenBN.Size = new Size(271, 31);
            txtTenBN.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(29, 211);
            label4.Name = "label4";
            label4.Size = new Size(97, 25);
            label4.TabIndex = 6;
            label4.Text = "Tình Trạng:";
            // 
            // cboTinhTrang
            // 
            cboTinhTrang.BackColor = SystemColors.Control;
            cboTinhTrang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTinhTrang.FormattingEnabled = true;
            cboTinhTrang.Location = new Point(159, 208);
            cboTinhTrang.Name = "cboTinhTrang";
            cboTinhTrang.Size = new Size(271, 33);
            cboTinhTrang.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(29, 266);
            label5.Name = "label5";
            label5.Size = new Size(78, 25);
            label5.TabIndex = 8;
            label5.Text = "Ghi Chú:";
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(159, 263);
            txtGhiChu.MaxLength = 6;
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.ScrollBars = ScrollBars.Vertical;
            txtGhiChu.Size = new Size(307, 203);
            txtGhiChu.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(30, 497);
            label6.Name = "label6";
            label6.Size = new Size(124, 25);
            label6.TabIndex = 10;
            label6.Text = "Lây Nhiễm Từ:";
            // 
            // cboLayNhiemTu
            // 
            cboLayNhiemTu.BackColor = SystemColors.Control;
            cboLayNhiemTu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLayNhiemTu.FormattingEnabled = true;
            cboLayNhiemTu.Location = new Point(159, 494);
            cboLayNhiemTu.Name = "cboLayNhiemTu";
            cboLayNhiemTu.Size = new Size(271, 33);
            cboLayNhiemTu.TabIndex = 11;
            // 
            // groupBox1
            // 
            groupBox1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(12, 84);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(477, 457);
            groupBox1.TabIndex = 12;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin bệnh nhân";
            // 
            // dgvBenhNhan
            // 
            dgvBenhNhan.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvBenhNhan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBenhNhan.Location = new Point(495, 95);
            dgvBenhNhan.MultiSelect = false;
            dgvBenhNhan.Name = "dgvBenhNhan";
            dgvBenhNhan.ReadOnly = true;
            dgvBenhNhan.RowHeadersWidth = 62;
            dgvBenhNhan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBenhNhan.Size = new Size(589, 470);
            dgvBenhNhan.TabIndex = 13;
            // 
            // btnCapNhat
            // 
            btnCapNhat.Location = new Point(159, 547);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(104, 34);
            btnCapNhat.TabIndex = 14;
            btnCapNhat.Text = "Cập Nhật";
            btnCapNhat.UseVisualStyleBackColor = true;
            btnCapNhat.Click += btnCapNhat_Click;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(283, 547);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(104, 34);
            btnThoat.TabIndex = 15;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // FormChinh
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1096, 594);
            Controls.Add(btnThoat);
            Controls.Add(btnCapNhat);
            Controls.Add(dgvBenhNhan);
            Controls.Add(cboLayNhiemTu);
            Controls.Add(label6);
            Controls.Add(txtGhiChu);
            Controls.Add(label5);
            Controls.Add(cboTinhTrang);
            Controls.Add(label4);
            Controls.Add(txtTenBN);
            Controls.Add(label3);
            Controls.Add(txtMaBN);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            Controls.Add(groupBox1);
            MainMenuStrip = menuStrip1;
            Name = "FormChinh";
            Text = "Quản lý thông tin bệnh nhân";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBenhNhan).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuChucNang;
        private ToolStripMenuItem mnuThongKe;
        private ToolStripMenuItem mnuBieuDo;
        private ToolStripMenuItem mnuThoat;
        private Label label1;
        private Label label2;
        private TextBox txtMaBN;
        private Label label3;
        private TextBox txtTenBN;
        private Label label4;
        private ComboBox cboTinhTrang;
        private Label label5;
        private TextBox txtGhiChu;
        private Label label6;
        private ComboBox cboLayNhiemTu;
        private GroupBox groupBox1;
        private DataGridView dgvBenhNhan;
        private Button btnCapNhat;
        private Button btnThoat;
    }
}
