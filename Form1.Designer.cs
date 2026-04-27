namespace ResidentManagementSystemm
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
            grpInput = new GroupBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            numThoiHan = new NumericUpDown();
            cboLoai = new ComboBox();
            numNamSinh = new NumericUpDown();
            txtHoTen = new TextBox();
            txtCCCD = new TextBox();
            pnlControls = new Panel();
            btnBaoCao = new Button();
            btnThem = new Button();
            dgvDanhSach = new DataGridView();
            grpInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numThoiHan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numNamSinh).BeginInit();
            pnlControls.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDanhSach).BeginInit();
            SuspendLayout();
            // 
            // grpInput
            // 
            grpInput.Controls.Add(label5);
            grpInput.Controls.Add(label4);
            grpInput.Controls.Add(label3);
            grpInput.Controls.Add(label2);
            grpInput.Controls.Add(label1);
            grpInput.Controls.Add(numThoiHan);
            grpInput.Controls.Add(cboLoai);
            grpInput.Controls.Add(numNamSinh);
            grpInput.Controls.Add(txtHoTen);
            grpInput.Controls.Add(txtCCCD);
            grpInput.Dock = DockStyle.Top;
            grpInput.Location = new Point(0, 0);
            grpInput.Name = "grpInput";
            grpInput.Size = new Size(800, 100);
            grpInput.TabIndex = 0;
            grpInput.TabStop = false;
            grpInput.Text = "Thông tin nhân khẩu";
            grpInput.Enter += grpInput_Enter_1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(439, 25);
            label5.Name = "label5";
            label5.Size = new Size(102, 15);
            label5.TabIndex = 9;
            label5.Text = "Thời hạn (Tháng):";
            label5.Click += label5_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(223, 54);
            label4.Name = "label4";
            label4.Size = new Size(66, 15);
            label4.TabIndex = 8;
            label4.Text = "Loại cư trú:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(226, 24);
            label3.Name = "label3";
            label3.Size = new Size(61, 15);
            label3.TabIndex = 7;
            label3.Text = "Năm sinh:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(41, 54);
            label2.Name = "label2";
            label2.Size = new Size(46, 15);
            label2.TabIndex = 6;
            label2.Text = "Họ tên:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(13, 25);
            label1.Name = "label1";
            label1.Size = new Size(74, 15);
            label1.TabIndex = 5;
            label1.Text = "Nhập CCCD:";
            // 
            // numThoiHan
            // 
            numThoiHan.Location = new Point(547, 22);
            numThoiHan.Name = "numThoiHan";
            numThoiHan.Size = new Size(120, 23);
            numThoiHan.TabIndex = 4;
            numThoiHan.Visible = false;
            // 
            // cboLoai
            // 
            cboLoai.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoai.FormattingEnabled = true;
            cboLoai.Location = new Point(292, 51);
            cboLoai.Name = "cboLoai";
            cboLoai.Size = new Size(121, 23);
            cboLoai.TabIndex = 3;
            cboLoai.SelectedIndexChanged += cboLoai_SelectedIndexChanged_1;
            // 
            // numNamSinh
            // 
            numNamSinh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            numNamSinh.Location = new Point(293, 22);
            numNamSinh.Maximum = new decimal(new int[] { 2026, 0, 0, 0 });
            numNamSinh.Minimum = new decimal(new int[] { 1920, 0, 0, 0 });
            numNamSinh.Name = "numNamSinh";
            numNamSinh.Size = new Size(120, 23);
            numNamSinh.TabIndex = 2;
            numNamSinh.Value = new decimal(new int[] { 2000, 0, 0, 0 });
            // 
            // txtHoTen
            // 
            txtHoTen.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtHoTen.Location = new Point(93, 51);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(100, 23);
            txtHoTen.TabIndex = 1;
            txtHoTen.TextChanged += txtHoTen_TextChanged;
            // 
            // txtCCCD
            // 
            txtCCCD.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtCCCD.Location = new Point(93, 22);
            txtCCCD.Name = "txtCCCD";
            txtCCCD.Size = new Size(100, 23);
            txtCCCD.TabIndex = 0;
            // 
            // pnlControls
            // 
            pnlControls.Controls.Add(btnBaoCao);
            pnlControls.Controls.Add(btnThem);
            pnlControls.Dock = DockStyle.Top;
            pnlControls.Location = new Point(0, 100);
            pnlControls.Name = "pnlControls";
            pnlControls.Size = new Size(800, 50);
            pnlControls.TabIndex = 1;
            pnlControls.Paint += pnlControls_Paint;
            // 
            // btnBaoCao
            // 
            btnBaoCao.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBaoCao.Location = new Point(482, 20);
            btnBaoCao.Name = "btnBaoCao";
            btnBaoCao.Size = new Size(86, 23);
            btnBaoCao.TabIndex = 1;
            btnBaoCao.Text = "Xuất Báo Cáo";
            btnBaoCao.UseVisualStyleBackColor = true;
            // 
            // btnThem
            // 
            btnThem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnThem.Location = new Point(139, 20);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(112, 23);
            btnThem.TabIndex = 0;
            btnThem.Text = "Thêm Thành Viên";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += button1_Click;
            // 
            // dgvDanhSach
            // 
            dgvDanhSach.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDanhSach.Dock = DockStyle.Fill;
            dgvDanhSach.Location = new Point(0, 150);
            dgvDanhSach.Name = "dgvDanhSach";
            dgvDanhSach.Size = new Size(800, 300);
            dgvDanhSach.TabIndex = 2;
            dgvDanhSach.CellContentClick += dgvDanhSach_CellContentClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvDanhSach);
            Controls.Add(pnlControls);
            Controls.Add(grpInput);
            Name = "Form1";
            Text = "Hệ thống Quản lý Hộ Dân";
            Load += Form1_Load;
            grpInput.ResumeLayout(false);
            grpInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numThoiHan).EndInit();
            ((System.ComponentModel.ISupportInitialize)numNamSinh).EndInit();
            pnlControls.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDanhSach).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpInput;
        private TextBox txtHoTen;
        private TextBox txtCCCD;
        private NumericUpDown numNamSinh;
        private ComboBox cboLoai;
        private Panel pnlControls;
        private Button btnBaoCao;
        private Button btnThem;
        private DataGridView dgvDanhSach;
        private NumericUpDown numThoiHan;
        private Label label2;
        private Label label1;
        private Label label5;
        private Label label4;
        private Label label3;
    }
}
