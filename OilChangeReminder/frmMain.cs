using System.Globalization;

namespace OilChangeReminder
{
    public partial class frmMain : Form
    {
        private const int INTERVAL = 1500;  // km between oil changes
        private const int WARNING = 300;    // "due soon" when this many km or less are left

        private readonly string filePath = Path.Combine(Application.StartupPath, "oilrecords.csv");

        // Tells Program.cs whether to go back to the login page
        public bool LoggedOut { get; private set; } = false;

        public frmMain()
        {
            InitializeComponent();
        }

        // ---------- FORM LOAD ----------
        private void frmMain_Load(object sender, EventArgs e)
        {
            progressOil.Minimum = 0;
            progressOil.Maximum = INTERVAL;

            dgvHistory.Columns.Add("Date", "Date");
            dgvHistory.Columns.Add("Model", "Model");
            dgvHistory.Columns.Add("Plate", "Plate");
            dgvHistory.Columns.Add("Odo", "Odometer");
            dgvHistory.Columns.Add("Cost", "Cost (P)");
            dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            LoadRecords();
            AutoFillFromLastRecord();
        }

        // ---------- CHECK STATUS ----------
        private void btnCheck_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtLastOdo.Text, out int lastOdo) ||
                !int.TryParse(txtCurrentOdo.Text, out int currentOdo))
            {
                MessageBox.Show("Enter valid odometer numbers.", "Invalid Input",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (currentOdo < lastOdo)
            {
                MessageBox.Show("Current odometer cannot be lower than the last oil change.",
                    "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int nextDue = lastOdo + INTERVAL;
            int remaining = nextDue - currentOdo;
            int used = currentOdo - lastOdo;

            progressOil.Value = Math.Min(used, INTERVAL);

            if (remaining <= 0)
            {
                SetStatus("OVERDUE", Color.Red, Color.White,
                    "Overdue by " + Math.Abs(remaining) + " km. Change oil now!");
            }
            else if (remaining <= WARNING)
            {
                SetStatus("DUE SOON", Color.Gold, Color.Black,
                    "Change oil in " + remaining + " km (at " + nextDue + " km)");
            }
            else
            {
                SetStatus("GOOD", Color.LimeGreen, Color.White,
                    remaining + " km left (next change at " + nextDue + " km)");
            }
        }

        private void SetStatus(string text, Color back, Color fore, string detail)
        {
            lblStatus.Text = text;
            lblStatus.BackColor = back;
            lblStatus.ForeColor = fore;
            lblRemaining.Text = detail;
        }

        // ---------- SAVE OIL CHANGE ----------
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtModel.Text) ||
                string.IsNullOrWhiteSpace(txtPlate.Text))
            {
                MessageBox.Show("Enter the motorcycle model and plate number.",
                    "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtCurrentOdo.Text, out int odo) ||
                !decimal.TryParse(txtCost.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal cost))
            {
                MessageBox.Show("Enter a valid current odometer and oil cost.",
                    "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string date = DateTime.Now.ToString("yyyy-MM-dd");
            string line = date + "," +
                          txtModel.Text.Replace(",", " ").Trim() + "," +
                          txtPlate.Text.Replace(",", " ").Trim() + "," +
                          odo + "," +
                          cost.ToString(CultureInfo.InvariantCulture);

            File.AppendAllText(filePath, line + Environment.NewLine);

            // Oil was just changed, so the new "last oil change" is the current odometer
            txtLastOdo.Text = odo.ToString();
            txtCost.Clear();

            LoadRecords();
            ResetResult();

            MessageBox.Show("Oil change saved!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ---------- LOAD RECORDS INTO THE TABLE ----------
        private void LoadRecords()
        {
            dgvHistory.Rows.Clear();
            decimal total = 0;

            if (!File.Exists(filePath))
            {
                lblTotal.Text = "Total Spent: P0.00";
                return;
            }

            foreach (string line in File.ReadAllLines(filePath))
            {
                string[] p = line.Split(',');
                if (p.Length < 5) continue;

                dgvHistory.Rows.Add(p[0], p[1], p[2], p[3], p[4]);

                if (decimal.TryParse(p[4], NumberStyles.Number, CultureInfo.InvariantCulture, out decimal c))
                    total += c;
            }

            lblTotal.Text = "Total Spent: P" + total.ToString("N2");
        }

        // ---------- AUTO-FILL FROM THE LAST SAVED RECORD ----------
        private void AutoFillFromLastRecord()
        {
            if (dgvHistory.Rows.Count == 0) return;

            DataGridViewRow last = dgvHistory.Rows[dgvHistory.Rows.Count - 1];
            txtModel.Text = Convert.ToString(last.Cells["Model"].Value);
            txtPlate.Text = Convert.ToString(last.Cells["Plate"].Value);
            txtLastOdo.Text = Convert.ToString(last.Cells["Odo"].Value);
        }

        // ---------- DELETE SELECTED RECORD ----------
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvHistory.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a record to delete.", "Delete",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult ask = MessageBox.Show("Delete the selected record?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (ask != DialogResult.Yes) return;

            int index = dgvHistory.SelectedRows[0].Index;
            List<string> lines = new List<string>(File.ReadAllLines(filePath));

            // Only valid lines are shown in the table, so skip invalid ones when mapping the index
            int valid = -1;
            for (int i = 0; i < lines.Count; i++)
            {
                if (lines[i].Split(',').Length >= 5) valid++;
                if (valid == index)
                {
                    lines.RemoveAt(i);
                    break;
                }
            }

            File.WriteAllLines(filePath, lines);
            LoadRecords();
        }

        // ---------- CLEAR ----------
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtCurrentOdo.Clear();
            txtCost.Clear();
            ResetResult();
            txtCurrentOdo.Focus();
        }

        private void ResetResult()
        {
            lblStatus.Text = "";
            lblStatus.BackColor = SystemColors.Control;
            lblStatus.ForeColor = SystemColors.ControlText;
            lblRemaining.Text = "";
            progressOil.Value = 0;
        }

        // ---------- NUMBERS ONLY ----------
        private void NumbersOnly_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        // Cost allows one decimal point (for centavos)
        private void Cost_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;

            if (char.IsDigit(e.KeyChar)) return;

            if (e.KeyChar == '.' && !txtCost.Text.Contains('.')) return;

            e.Handled = true;
        }

        // ---------- LOGOUT ----------
        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoggedOut = true;
            this.Close();
        }
    }
}
