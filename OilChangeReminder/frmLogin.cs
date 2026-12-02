namespace OilChangeReminder
{
    public partial class frmLogin : Form
    {
        // Change these if you want a different login
        private const string USERNAME = "admin";
        private const string PASSWORD = "1234";

        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUser.Text.Trim() == USERNAME && txtPass.Text == PASSWORD)
            {
                this.DialogResult = DialogResult.OK; // closes the dialog, main form opens
            }
            else
            {
                MessageBox.Show("Wrong username or password.", "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPass.Clear();
                txtPass.Focus();
            }
        }

        private void chkShow_CheckedChanged(object sender, EventArgs e)
        {
            txtPass.UseSystemPasswordChar = !chkShow.Checked;
        }
    }
}
