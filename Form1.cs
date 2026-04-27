using System;
using System.Diagnostics;
using System.Windows.Forms;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text.RegularExpressions; // Thư viện cho tính năng Validation Regex

namespace ResidentManagementSystemm
{
    public partial class Form1 : Form
    {
        private Process _cppEngine;

        public Form1()
        {
            InitializeComponent();

            // ÉP NỐI DÂY SỰ KIỆN TỰ ĐỘNG
            this.btnThem.Click += new EventHandler(btnThem_Click);
            this.btnBaoCao.Click += new EventHandler(btnBaoCao_Click);
            this.cboLoai.SelectedIndexChanged += new EventHandler(cboLoai_SelectedIndexChanged);
            this.FormClosing += new FormClosingEventHandler(Form1_FormClosing);

            // Dây sự kiện cho nút Xóa trên bảng
            this.dgvDanhSach.CellContentClick += new DataGridViewCellEventHandler(dgvDanhSach_CellContentClick);

            SetupUI();
            StartEngine();
        }

        // --- 1. SETUP GIAO DIỆN ---
        private void SetupUI()
        {
            cboLoai.Items.Clear();
            cboLoai.Items.Add("Thường trú");
            cboLoai.Items.Add("Tạm trú");
            cboLoai.SelectedIndex = 0;

            dgvDanhSach.ColumnCount = 5;
            dgvDanhSach.Columns[0].Name = "CCCD";
            dgvDanhSach.Columns[1].Name = "Họ và Tên";
            dgvDanhSach.Columns[2].Name = "Năm Sinh";
            dgvDanhSach.Columns[3].Name = "Loại Cư Trú";
            dgvDanhSach.Columns[4].Name = "Phí Dịch Vụ (VNĐ)";
            dgvDanhSach.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDanhSach.AllowUserToAddRows = false;

            // TẠO CỘT NÚT XÓA (Tính năng số 3)
            DataGridViewButtonColumn btnDelete = new DataGridViewButtonColumn();
            btnDelete.Name = "colXoa";
            btnDelete.HeaderText = "Hành Động";
            btnDelete.Text = "Xóa";
            btnDelete.UseColumnTextForButtonValue = true;
            dgvDanhSach.Columns.Add(btnDelete);
        }

        // --- 2. KHỞI ĐỘNG C++ ---
        private void StartEngine()
        {
            try
            {
                _cppEngine = new Process();
                _cppEngine.StartInfo.FileName = "main.exe";
                _cppEngine.StartInfo.UseShellExecute = false;
                _cppEngine.StartInfo.RedirectStandardInput = true;
                _cppEngine.StartInfo.RedirectStandardOutput = true;
                _cppEngine.StartInfo.CreateNoWindow = true;
                _cppEngine.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("CẢNH BÁO: Không tìm thấy file main.exe của C++!\n" + ex.Message, "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- 3. ẨN HIỆN Ô THỜI HẠN ---
        private void cboLoai_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (numThoiHan != null)
            {
                numThoiHan.Visible = (cboLoai.SelectedIndex == 1);
            }
        }

        // --- 4. THÊM THÀNH VIÊN (Có Regex) ---
        private void btnThem_Click(object sender, EventArgs e)
        {
            // Lớp khiên 1: Chống bỏ trống
            if (string.IsNullOrWhiteSpace(txtCCCD.Text) || string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ CCCD và Họ Tên!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lớp khiên 2: Regex bắt buộc 12 số
            if (!Regex.IsMatch(txtCCCD.Text.Trim(), @"^\d{12}$"))
            {
                MessageBox.Show("Lỗi bảo mật: CCCD phải bao gồm chính xác 12 chữ số!", "Sai Định Dạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCCCD.Focus();
                return;
            }

            // Lớp khiên 3: Chặn tuổi ảo
            int namHienTai = DateTime.Now.Year;
            if (numNamSinh.Value < 1900 || numNamSinh.Value > namHienTai)
            {
                MessageBox.Show($"Lỗi logic: Năm sinh phải nằm trong khoảng từ 1900 đến {namHienTai}!", "Sai Định Dạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                numNamSinh.Focus();
                return;
            }

            if (_cppEngine == null || _cppEngine.HasExited)
            {
                MessageBox.Show("Động cơ C++ đang không hoạt động!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var command = new
            {
                Action = "ADD",
                Data = new
                {
                    Type = cboLoai.SelectedIndex + 1,
                    CCCD = txtCCCD.Text.Trim(),
                    HoTen = txtHoTen.Text.Trim(),
                    NamSinh = (int)numNamSinh.Value,
                    ThoiHan = numThoiHan.Visible ? (int)numThoiHan.Value : 0
                }
            };

            _cppEngine.StandardInput.WriteLine(JsonConvert.SerializeObject(command));
            string response = _cppEngine.StandardOutput.ReadLine();

            if (!string.IsNullOrEmpty(response))
            {
                try
                {
                    var resJson = JObject.Parse(response);
                    if (resJson["Status"]?.ToString() == "Success")
                    {
                        MessageBox.Show("Thêm dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtCCCD.Clear();
                        txtHoTen.Clear();
                    }
                    else
                    {
                        MessageBox.Show("C++ từ chối: " + resJson["Msg"], "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch
                {
                    MessageBox.Show("Lỗi định dạng JSON từ C++.", "Lỗi Debug", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // --- 5. XUẤT BÁO CÁO ---
        private void btnBaoCao_Click(object sender, EventArgs e)
        {
            if (_cppEngine == null || _cppEngine.HasExited) return;

            var command = new { Action = "REPORT" };
            _cppEngine.StandardInput.WriteLine(JsonConvert.SerializeObject(command));

            string response = _cppEngine.StandardOutput.ReadLine();

            if (!string.IsNullOrEmpty(response))
            {
                try
                {
                    var resJson = JObject.Parse(response);
                    dgvDanhSach.Rows.Clear();

                    var danhSach = resJson["DanhSach"];
                    if (danhSach != null)
                    {
                        foreach (var item in danhSach)
                        {
                            string loai = (int)item["Type"] == 1 ? "Thường trú" : "Tạm trú";
                            dgvDanhSach.Rows.Add(item["CCCD"], item["HoTen"], item["NamSinh"], loai, item["Phi"]);
                        }
                    }
                    MessageBox.Show($"Tổng thu phí toàn khu phố: {resJson["TongPhi"]} VNĐ", "Báo Cáo Tổng Kết", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch
                {
                    MessageBox.Show("Lỗi đọc dữ liệu mảng từ C++", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // --- 6. XÓA THÀNH VIÊN ---
        private void dgvDanhSach_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvDanhSach.Columns[e.ColumnIndex].Name == "colXoa")
            {
                string cccd = dgvDanhSach.Rows[e.RowIndex].Cells["CCCD"].Value.ToString();
                DialogResult dialog = MessageBox.Show($"Bạn có chắc chắn muốn xóa nhân khẩu có CCCD: {cccd}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (dialog == DialogResult.Yes)
                {
                    var command = new { Action = "DELETE", CCCD = cccd };
                    _cppEngine.StandardInput.WriteLine(JsonConvert.SerializeObject(command));

                    string response = _cppEngine.StandardOutput.ReadLine();
                    if (!string.IsNullOrEmpty(response))
                    {
                        var resJson = JObject.Parse(response);
                        if (resJson["Status"]?.ToString() == "Success")
                        {
                            MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            btnBaoCao.PerformClick(); // Load lại bảng
                        }
                        else
                        {
                            MessageBox.Show("Lỗi từ C++: " + resJson["Msg"], "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        // --- 7. DỌN RÁC BỘ NHỚ ---
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_cppEngine != null && !_cppEngine.HasExited)
            {
                _cppEngine.StandardInput.WriteLine("EXIT");
                _cppEngine.WaitForExit(500);
                if (!_cppEngine.HasExited) _cppEngine.Kill();
            }
        }

        // --- CÁC HÀM BÙ NHÌN ---
        private void txtHoTen_TextChanged(object sender, EventArgs e) { }
        private void button1_Click(object sender, EventArgs e) { }
        private void Form1_Load(object sender, EventArgs e) { }
        private void cboLoai_SelectedIndexChanged_1(object sender, EventArgs e) { }
        private void grpInput_Enter(object sender, EventArgs e) { }

        private void pnlControls_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void grpInput_Enter_1(object sender, EventArgs e)
        {

        }
    }
}