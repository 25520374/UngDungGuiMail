using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace UngDungGuiMail
{
    public partial class Form1 : Form
    {
        List<string> danhSachTep = new List<string>();
        string matKhauUngDungLuu = "";
        public Form1()
        {
            InitializeComponent();
            Text = "Soạn thư";
            oNoiDung.Multiline = true;
        }

        private void btnTepDinhKem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog hopThoai = new OpenFileDialog())
            {
                hopThoai.Title = "Chọn tệp đính kèm";
                hopThoai.Filter = "Tất cả tệp (*.*)|*.*";
                hopThoai.Multiselect = true;

                if (hopThoai.ShowDialog() == DialogResult.OK)
                {
                    danhSachTep.Clear();
                    danhSachTep.AddRange(hopThoai.FileNames);

                    MessageBox.Show(
                        "Đã chọn " + danhSachTep.Count + " tệp đính kèm:\n" + string.Join("\n", danhSachTep),
                        "Tệp đính kèm",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
        }

        private async void btnGui_Click(object sender, EventArgs e)
        {
            string emailGui = oTu.Text.Trim();
            string emailNhan = oToi.Text.Trim();
            string tieuDe = oTieuDe.Text.Trim();
            string noiDung = oNoiDung.Text;

            if (string.IsNullOrEmpty(emailGui) || string.IsNullOrEmpty(emailNhan))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ ô 'Từ' và 'Tới'.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string matKhau = HoiMatKhauUngDung(matKhauUngDungLuu);
            if (string.IsNullOrEmpty(matKhau))
            {
                return;
            }

            matKhauUngDungLuu = matKhau.Replace(" ", "");
            List<string> tepGuiDi = new List<string>(danhSachTep);

            btnGui.Enabled = false;
            btnTepDinhKem.Enabled = false;
            Text = "Soạn thư - Đang gửi...";

            try
            {
                await Task.Run(() => GuiEmailGmail(emailGui, matKhauUngDungLuu, emailNhan, tieuDe, noiDung, tepGuiDi));
                Text = "Soạn thư";
                MessageBox.Show("Gửi email thành công.", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception loi)
            {
                Text = "Soạn thư";
                MessageBox.Show("Gửi email thất bại:\n" + loi.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnGui.Enabled = true;
                btnTepDinhKem.Enabled = true;
            }
        }
        private void GuiEmailGmail(string emailGui, string matKhauUngDung, string emailNhan, string tieuDe, string noiDung, List<string> tepGuiDi)
        {
            Encoding maHoaUtf8 = Encoding.UTF8;

            using (MailMessage thu = new MailMessage())
            {
                thu.From = new MailAddress(emailGui, emailGui, maHoaUtf8);

                string[] danhSachNguoiNhan = emailNhan.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string diaChi in danhSachNguoiNhan)
                {
                    thu.To.Add(new MailAddress(diaChi.Trim()));
                }

                thu.Subject = tieuDe;
                thu.SubjectEncoding = maHoaUtf8;
                thu.Body = noiDung;
                thu.BodyEncoding = maHoaUtf8;
                thu.IsBodyHtml = false;

                foreach (string duongDan in tepGuiDi)
                {
                    if (File.Exists(duongDan))
                    {
                        Attachment tep = new Attachment(duongDan);
                        tep.NameEncoding = maHoaUtf8;
                        thu.Attachments.Add(tep);
                    }
                }

                using (SmtpClient mayChu = new SmtpClient("smtp.gmail.com", 587))
                {
                    mayChu.EnableSsl = true;
                    mayChu.UseDefaultCredentials = false;
                    mayChu.Credentials = new NetworkCredential(emailGui, matKhauUngDung);
                    mayChu.Send(thu);
                }
            }
        }
        private string HoiMatKhauUngDung(string matKhauMacDinh)
        {
            using (Form hopThoaiMatKhau = new Form())
            {
                hopThoaiMatKhau.Text = "Mật khẩu ứng dụng Gmail";
                hopThoaiMatKhau.Size = new Size(380, 150);
                hopThoaiMatKhau.StartPosition = FormStartPosition.CenterParent;
                hopThoaiMatKhau.FormBorderStyle = FormBorderStyle.FixedDialog;
                hopThoaiMatKhau.MaximizeBox = false;
                hopThoaiMatKhau.MinimizeBox = false;

                Label nhanGhiChu = new Label();
                nhanGhiChu.Text = "Nhập App Password (16 ký tự):";
                nhanGhiChu.Location = new Point(15, 15);
                nhanGhiChu.AutoSize = true;

                TextBox oNhapMatKhau = new TextBox();
                oNhapMatKhau.Location = new Point(15, 40);
                oNhapMatKhau.Size = new Size(335, 25);
                oNhapMatKhau.UseSystemPasswordChar = true;
                oNhapMatKhau.Text = matKhauMacDinh;

                Button nutDongY = new Button();
                nutDongY.Text = "Xác nhận";
                nutDongY.Location = new Point(270, 75);
                nutDongY.Size = new Size(80, 28);
                nutDongY.DialogResult = DialogResult.OK;

                hopThoaiMatKhau.Controls.Add(nhanGhiChu);
                hopThoaiMatKhau.Controls.Add(oNhapMatKhau);
                hopThoaiMatKhau.Controls.Add(nutDongY);
                hopThoaiMatKhau.AcceptButton = nutDongY;

                return hopThoaiMatKhau.ShowDialog(this) == DialogResult.OK ? oNhapMatKhau.Text : "";
            }
        }
    }
}
