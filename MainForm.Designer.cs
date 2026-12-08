namespace MailSendngProgram
{
    partial class MainForm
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
            lbl_title = new Label();
            lbl_user = new Label();
            lbl_pass = new Label();
            lbl_recv = new Label();
            lbl_subj = new Label();
            label5 = new Label();
            label6 = new Label();
            txtb_user = new TextBox();
            txtb_pass = new TextBox();
            txtb_recv = new TextBox();
            txtb_subj = new TextBox();
            rtb_content = new RichTextBox();
            btn_select = new Button();
            btn_send = new Button();
            lbl_file_name = new Label();
            SuspendLayout();
            // 
            // lbl_title
            // 
            lbl_title.AutoSize = true;
            lbl_title.Location = new Point(12, 9);
            lbl_title.Name = "lbl_title";
            lbl_title.Size = new Size(336, 32);
            lbl_title.TabIndex = 0;
            lbl_title.Text = " GỬI MAIL BẰNG GMAIL SMTP";
            // 
            // lbl_user
            // 
            lbl_user.AutoSize = true;
            lbl_user.Location = new Point(21, 60);
            lbl_user.Name = "lbl_user";
            lbl_user.Size = new Size(188, 32);
            lbl_user.TabIndex = 1;
            lbl_user.Text = "Tài khoản Gmail:";
            // 
            // lbl_pass
            // 
            lbl_pass.AutoSize = true;
            lbl_pass.Location = new Point(21, 102);
            lbl_pass.Name = "lbl_pass";
            lbl_pass.Size = new Size(166, 32);
            lbl_pass.TabIndex = 2;
            lbl_pass.Text = "App Password:";
            // 
            // lbl_recv
            // 
            lbl_recv.AutoSize = true;
            lbl_recv.Location = new Point(21, 147);
            lbl_recv.Name = "lbl_recv";
            lbl_recv.Size = new Size(206, 32);
            lbl_recv.TabIndex = 3;
            lbl_recv.Text = "Email người nhận:";
            // 
            // lbl_subj
            // 
            lbl_subj.AutoSize = true;
            lbl_subj.Location = new Point(21, 194);
            lbl_subj.Name = "lbl_subj";
            lbl_subj.Size = new Size(99, 32);
            lbl_subj.TabIndex = 4;
            lbl_subj.Text = "Tiêu đề:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(21, 239);
            label5.Name = "label5";
            label5.Size = new Size(167, 32);
            label5.TabIndex = 5;
            label5.Text = "Tệp đính kèm:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(21, 300);
            label6.Name = "label6";
            label6.Size = new Size(120, 32);
            label6.TabIndex = 6;
            label6.Text = "Nội dung:";
            // 
            // txtb_user
            // 
            txtb_user.Location = new Point(286, 57);
            txtb_user.Name = "txtb_user";
            txtb_user.Size = new Size(486, 39);
            txtb_user.TabIndex = 7;
            // 
            // txtb_pass
            // 
            txtb_pass.Location = new Point(286, 102);
            txtb_pass.Name = "txtb_pass";
            txtb_pass.Size = new Size(486, 39);
            txtb_pass.TabIndex = 8;
            txtb_pass.UseSystemPasswordChar = true;
            // 
            // txtb_recv
            // 
            txtb_recv.Location = new Point(286, 147);
            txtb_recv.Name = "txtb_recv";
            txtb_recv.Size = new Size(486, 39);
            txtb_recv.TabIndex = 9;
            // 
            // txtb_subj
            // 
            txtb_subj.Location = new Point(286, 194);
            txtb_subj.Name = "txtb_subj";
            txtb_subj.Size = new Size(486, 39);
            txtb_subj.TabIndex = 10;
            // 
            // rtb_content
            // 
            rtb_content.Location = new Point(286, 300);
            rtb_content.Name = "rtb_content";
            rtb_content.Size = new Size(486, 190);
            rtb_content.TabIndex = 11;
            rtb_content.Text = "";
            // 
            // btn_select
            // 
            btn_select.Location = new Point(286, 239);
            btn_select.Name = "btn_select";
            btn_select.Size = new Size(150, 46);
            btn_select.TabIndex = 12;
            btn_select.Text = "Chọn";
            btn_select.UseVisualStyleBackColor = true;
            btn_select.Click += btn_select_Click;
            // 
            // btn_send
            // 
            btn_send.Location = new Point(286, 496);
            btn_send.Name = "btn_send";
            btn_send.Size = new Size(150, 46);
            btn_send.TabIndex = 13;
            btn_send.Text = "Gửi";
            btn_send.UseVisualStyleBackColor = true;
            btn_send.Click += btn_send_Click;
            // 
            // lbl_file_name
            // 
            lbl_file_name.AutoSize = true;
            lbl_file_name.Location = new Point(442, 253);
            lbl_file_name.Name = "lbl_file_name";
            lbl_file_name.Size = new Size(29, 32);
            lbl_file_name.TabIndex = 14;
            lbl_file_name.Text = "...";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(797, 562);
            Controls.Add(lbl_file_name);
            Controls.Add(btn_send);
            Controls.Add(btn_select);
            Controls.Add(rtb_content);
            Controls.Add(txtb_subj);
            Controls.Add(txtb_recv);
            Controls.Add(txtb_pass);
            Controls.Add(txtb_user);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(lbl_subj);
            Controls.Add(lbl_recv);
            Controls.Add(lbl_pass);
            Controls.Add(lbl_user);
            Controls.Add(lbl_title);
            Name = "MainForm";
            Text = "Mail Sending Program";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl_title;
        private Label lbl_user;
        private Label lbl_pass;
        private Label lbl_recv;
        private Label lbl_subj;
        private Label label5;
        private Label label6;
        private TextBox txtb_user;
        private TextBox txtb_pass;
        private TextBox txtb_recv;
        private TextBox txtb_subj;
        private RichTextBox rtb_content;
        private Button btn_select;
        private Button btn_send;
        private Label lbl_file_name;
    }
}
