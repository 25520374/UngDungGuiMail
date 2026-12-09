namespace UngDungGuiMail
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            oTieuDe = new TextBox();
            btnGui = new Button();
            oNoiDung = new RichTextBox();
            btnTepDinhKem = new Button();
            oToi = new TextBox();
            oTu = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13F);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(44, 36);
            label1.TabIndex = 1;
            label1.Text = "Từ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13F);
            label2.Location = new Point(12, 74);
            label2.Name = "label2";
            label2.Size = new Size(51, 36);
            label2.TabIndex = 2;
            label2.Text = "Tới";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13F);
            label3.Location = new Point(3, 154);
            label3.Name = "label3";
            label3.Size = new Size(100, 36);
            label3.TabIndex = 4;
            label3.Text = "Tiêu đề";
            // 
            // oTieuDe
            // 
            oTieuDe.Location = new Point(121, 143);
            oTieuDe.Multiline = true;
            oTieuDe.Name = "oTieuDe";
            oTieuDe.Size = new Size(913, 47);
            oTieuDe.TabIndex = 5;
            // 
            // btnGui
            // 
            btnGui.Font = new Font("Segoe UI", 13F);
            btnGui.Location = new Point(12, 621);
            btnGui.Name = "btnGui";
            btnGui.Size = new Size(162, 63);
            btnGui.TabIndex = 6;
            btnGui.Text = "Gửi";
            btnGui.UseVisualStyleBackColor = true;
            btnGui.Click += btnGui_Click;
            // 
            // oNoiDung
            // 
            oNoiDung.Location = new Point(3, 223);
            oNoiDung.Name = "oNoiDung";
            oNoiDung.Size = new Size(1031, 377);
            oNoiDung.TabIndex = 7;
            oNoiDung.Text = "";
            // 
            // btnTepDinhKem
            // 
            btnTepDinhKem.Font = new Font("Segoe UI", 13F);
            btnTepDinhKem.Location = new Point(818, 621);
            btnTepDinhKem.Name = "btnTepDinhKem";
            btnTepDinhKem.Size = new Size(206, 63);
            btnTepDinhKem.TabIndex = 8;
            btnTepDinhKem.Text = "Tệp đính kèm";
            btnTepDinhKem.UseVisualStyleBackColor = true;
            btnTepDinhKem.Click += btnTepDinhKem_Click;
            // 
            // oToi
            // 
            oToi.Location = new Point(121, 74);
            oToi.Multiline = true;
            oToi.Name = "oToi";
            oToi.Size = new Size(913, 47);
            oToi.TabIndex = 9;
            // 
            // oTu
            // 
            oTu.Location = new Point(121, 9);
            oTu.Multiline = true;
            oTu.Name = "oTu";
            oTu.Size = new Size(913, 47);
            oTu.TabIndex = 10;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1036, 696);
            Controls.Add(oTu);
            Controls.Add(oToi);
            Controls.Add(btnTepDinhKem);
            Controls.Add(oNoiDung);
            Controls.Add(btnGui);
            Controls.Add(oTieuDe);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Soạn thư";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Label label1;
        private Label label2;
        private TextBox textBox2;
        private Label label3;
        private TextBox oTieuDe;
        private Button btnGui;
        private RichTextBox oNoiDung;
        private Button btnTepDinhKem;
        private TextBox oToi;
        private TextBox oTu;
    }
}
