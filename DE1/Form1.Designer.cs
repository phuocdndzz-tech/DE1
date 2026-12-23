namespace DE1
{
    partial class Form1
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
            chứcNăngToolStripMenuItem = new ToolStripMenuItem();
            mnuGuiTien = new ToolStripMenuItem();
            mnuSoDuCuoiKy = new ToolStripMenuItem();
            mnuXuatBaoCao = new ToolStripMenuItem();
            label1 = new Label();
            groupBox1 = new GroupBox();
            btnThem = new Button();
            txtNoiDung = new TextBox();
            txtSoTien = new TextBox();
            label5 = new Label();
            label4 = new Label();
            cboLoaiGD = new ComboBox();
            label3 = new Label();
            cboSoTK = new ComboBox();
            label2 = new Label();
            dgvGiaoDich = new DataGridView();
            menuStrip1.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGiaoDich).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { chứcNăngToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(884, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // chứcNăngToolStripMenuItem
            // 
            chứcNăngToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuGuiTien, mnuSoDuCuoiKy, mnuXuatBaoCao });
            chứcNăngToolStripMenuItem.Name = "chứcNăngToolStripMenuItem";
            chứcNăngToolStripMenuItem.Size = new Size(79, 20);
            chứcNăngToolStripMenuItem.Text = "Chức Năng";
            // 
            // mnuGuiTien
            // 
            mnuGuiTien.Name = "mnuGuiTien";
            mnuGuiTien.ShortcutKeys = Keys.F1;
            mnuGuiTien.Size = new Size(212, 22);
            mnuGuiTien.Text = "Các giao dịch Gửi TIền";
            mnuGuiTien.Click += mnuGuiTien_Click;
            // 
            // mnuSoDuCuoiKy
            // 
            mnuSoDuCuoiKy.Name = "mnuSoDuCuoiKy";
            mnuSoDuCuoiKy.ShortcutKeys = Keys.F2;
            mnuSoDuCuoiKy.Size = new Size(212, 22);
            mnuSoDuCuoiKy.Text = "Số Dư Cuối Kỳ";
            mnuSoDuCuoiKy.Click += mnuSoDuCuoiKy_Click;
            // 
            // mnuXuatBaoCao
            // 
            mnuXuatBaoCao.Name = "mnuXuatBaoCao";
            mnuXuatBaoCao.ShortcutKeys = Keys.Control | Keys.R;
            mnuXuatBaoCao.Size = new Size(212, 22);
            mnuXuatBaoCao.Text = "Xuất Báo Cáo";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Blue;
            label1.Location = new Point(240, 48);
            label1.Name = "label1";
            label1.Size = new Size(242, 31);
            label1.TabIndex = 1;
            label1.Text = "Thông tin giao dịch";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(txtNoiDung);
            groupBox1.Controls.Add(txtSoTien);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(cboLoaiGD);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(cboSoTK);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(12, 113);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(270, 360);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin giao dịch";
            // 
            // btnThem
            // 
            btnThem.BackColor = SystemColors.ActiveBorder;
            btnThem.Location = new Point(71, 306);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(80, 30);
            btnThem.TabIndex = 8;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += bthThem_Click;
            // 
            // txtNoiDung
            // 
            txtNoiDung.Location = new Point(71, 162);
            txtNoiDung.Multiline = true;
            txtNoiDung.Name = "txtNoiDung";
            txtNoiDung.Size = new Size(193, 122);
            txtNoiDung.TabIndex = 7;
            // 
            // txtSoTien
            // 
            txtSoTien.Location = new Point(71, 107);
            txtSoTien.Name = "txtSoTien";
            txtSoTien.Size = new Size(117, 23);
            txtSoTien.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 165);
            label5.Name = "label5";
            label5.Size = new Size(63, 15);
            label5.TabIndex = 5;
            label5.Text = "Nội dung: ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 115);
            label4.Name = "label4";
            label4.Size = new Size(49, 15);
            label4.TabIndex = 4;
            label4.Text = "Số Tiền:";
            // 
            // cboLoaiGD
            // 
            cboLoaiGD.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiGD.FormattingEnabled = true;
            cboLoaiGD.Location = new Point(71, 74);
            cboLoaiGD.Name = "cboLoaiGD";
            cboLoaiGD.Size = new Size(162, 23);
            cboLoaiGD.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 77);
            label3.Name = "label3";
            label3.Size = new Size(26, 15);
            label3.TabIndex = 2;
            label3.Text = "GD:";
            // 
            // cboSoTK
            // 
            cboSoTK.BackColor = SystemColors.Window;
            cboSoTK.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSoTK.FormattingEnabled = true;
            cboSoTK.Location = new Point(71, 32);
            cboSoTK.Name = "cboSoTK";
            cboSoTK.Size = new Size(121, 23);
            cboSoTK.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 40);
            label2.Name = "label2";
            label2.Size = new Size(43, 15);
            label2.TabIndex = 0;
            label2.Text = "Số TK: ";
            label2.Click += label2_Click;
            // 
            // dgvGiaoDich
            // 
            dgvGiaoDich.AllowUserToAddRows = false;
            dgvGiaoDich.AllowUserToDeleteRows = false;
            dgvGiaoDich.AllowUserToResizeColumns = false;
            dgvGiaoDich.AllowUserToResizeRows = false;
            dgvGiaoDich.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGiaoDich.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGiaoDich.Location = new Point(288, 113);
            dgvGiaoDich.MultiSelect = false;
            dgvGiaoDich.Name = "dgvGiaoDich";
            dgvGiaoDich.ReadOnly = true;
            dgvGiaoDich.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGiaoDich.Size = new Size(565, 360);
            dgvGiaoDich.TabIndex = 3;
            dgvGiaoDich.CellClick += dgvGiaoDich_CellClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 481);
            Controls.Add(dgvGiaoDich);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản Lý Giao Dịch ";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGiaoDich).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem chứcNăngToolStripMenuItem;
        private ToolStripMenuItem mnuGuiTien;
        private ToolStripMenuItem mnuSoDuCuoiKy;
        private ToolStripMenuItem mnuXuatBaoCao;
        private Label label1;
        private GroupBox groupBox1;
        private Label label2;
        private ComboBox cboSoTK;
        private ComboBox cboLoaiGD;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtNoiDung;
        private TextBox txtSoTien;
        private Button btnThem;
        private DataGridView dgvGiaoDich;
    }
}
