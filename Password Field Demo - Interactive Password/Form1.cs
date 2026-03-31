namespace Password_Field_Demo___Interactive_Password
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPassword_MouseEnter(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = false;
          
        }

        private void txtPassword_MouseLeave(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = true;
            lblStatus.Text = "status : Ready...";
        }

        private void txtPassword_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtPassword.Text))
            {
                // Password ko clipboard (copy memory) mein bhej do
                Clipboard.SetText(txtPassword.Text);

                // Status label update karen
                lblStatus.Text = "Status: Password Copied!";
                lblStatus.ForeColor = Color.Green; // Optional: status ka rang badal den
            }
            else
            {
                lblStatus.Text = "Status: Nothing to copy!";
            }
        }

        private void txtPassword_MouseHover(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = false;
            lblStatus.Text = "status : Revealing Password...";
        }

        private void txtPassword_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            txtPassword.Clear();
            lblStatus.Text = "status : Field Cleard...";
        }

        private void txtPassword_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                // 1. Random password generate karne ke liye characters
                string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
                Random rand = new Random();
                char[] password = new char[8]; // 8 characters ka password

                for (int i = 0; i < 8; i++)
                {
                    password[i] = chars[rand.Next(chars.Length)];
                }

                // 2. Password ko TextBox mein set karen
                txtPassword.Text = new string(password);

                // 3. Status update karen
                lblStatus.Text = "Status: Random Password Generated!";
            }
        }
    }
}
