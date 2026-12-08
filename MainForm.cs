using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace MailSendngProgram
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btn_select_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                lbl_file_name.Text = dialog.FileName;
            }
        }

        private void btn_send_Click(object sender, EventArgs e)
        {
            try
            {
                var message = new MimeMessage();

                message.From.Add(new MailboxAddress(txtb_user.Text, txtb_user.Text));

                message.To.Add(new MailboxAddress(txtb_recv.Text, txtb_recv.Text));

                message.Subject = txtb_subj.Text;

                var builder = new BodyBuilder();
                builder.TextBody = rtb_content.Text;

                if (lbl_file_name.Text != "...")
                {
                    builder.Attachments.Add(lbl_file_name.Text);
                }

                message.Body = builder.ToMessageBody();

                using (var smtp = new SmtpClient())
                {
                    smtp.Connect(
                        "smtp.gmail.com",
                        587,
                        SecureSocketOptions.StartTls
                    );

                    smtp.Authenticate(
                        txtb_user.Text,
                        txtb_pass.Text.Replace(" ", "")
                    );

                    smtp.Send(message);

                    smtp.Disconnect(true);
                }

                MessageBox.Show(
                    "Gửi email thành công!",
                    "Thông báo",    
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Có lỗi xảy ra khi gửi email: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
