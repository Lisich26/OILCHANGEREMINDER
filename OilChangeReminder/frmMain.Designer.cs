namespace OilChangeReminder
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpMoto = new System.Windows.Forms.GroupBox();
            this.lblModel = new System.Windows.Forms.Label();
            this.txtModel = new System.Windows.Forms.TextBox();
            this.lblPlate = new System.Windows.Forms.Label();
            this.txtPlate = new System.Windows.Forms.TextBox();
            this.grpOdo = new System.Windows.Forms.GroupBox();
            this.lblLast = new System.Windows.Forms.Label();
            this.txtLastOdo = new System.Windows.Forms.TextBox();
            this.lblCurrent = new System.Windows.Forms.Label();
            this.txtCurrentOdo = new System.Windows.Forms.TextBox();
            this.lblCost = new System.Windows.Forms.Label();
            this.txtCost = new System.Windows.Forms.TextBox();
            this.btnCheck = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblRemaining = new System.Windows.Forms.Label();
            this.progressOil = new System.Windows.Forms.ProgressBar();
            this.dgvHistory = new System.Windows.Forms.DataGridView();
            this.btnDelete = new System.Windows.Forms.Button();
            this.lblTotal = new System.Windows.Forms.Label();
            this.grpMoto.SuspendLayout();
            this.grpOdo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).BeginInit();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = false;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(0, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(700, 35);
            this.lblTitle.TabIndex = 20;
            this.lblTitle.Text = "OIL CHANGE REMINDER";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // grpMoto
            //
            this.grpMoto.Controls.Add(this.lblModel);
            this.grpMoto.Controls.Add(this.txtModel);
            this.grpMoto.Controls.Add(this.lblPlate);
            this.grpMoto.Controls.Add(this.txtPlate);
            this.grpMoto.Location = new System.Drawing.Point(15, 55);
            this.grpMoto.Name = "grpMoto";
            this.grpMoto.Size = new System.Drawing.Size(670, 65);
            this.grpMoto.TabIndex = 0;
            this.grpMoto.TabStop = false;
            this.grpMoto.Text = "Motorcycle Info";
            //
            // lblModel
            //
            this.lblModel.AutoSize = true;
            this.lblModel.Location = new System.Drawing.Point(15, 28);
            this.lblModel.Name = "lblModel";
            this.lblModel.Text = "Model:";
            //
            // txtModel
            //
            this.txtModel.Location = new System.Drawing.Point(75, 25);
            this.txtModel.Name = "txtModel";
            this.txtModel.Size = new System.Drawing.Size(220, 25);
            this.txtModel.TabIndex = 0;
            //
            // lblPlate
            //
            this.lblPlate.AutoSize = true;
            this.lblPlate.Location = new System.Drawing.Point(320, 28);
            this.lblPlate.Name = "lblPlate";
            this.lblPlate.Text = "Plate No.:";
            //
            // txtPlate
            //
            this.txtPlate.Location = new System.Drawing.Point(400, 25);
            this.txtPlate.Name = "txtPlate";
            this.txtPlate.Size = new System.Drawing.Size(150, 25);
            this.txtPlate.TabIndex = 1;
            //
            // grpOdo
            //
            this.grpOdo.Controls.Add(this.lblLast);
            this.grpOdo.Controls.Add(this.txtLastOdo);
            this.grpOdo.Controls.Add(this.lblCurrent);
            this.grpOdo.Controls.Add(this.txtCurrentOdo);
            this.grpOdo.Controls.Add(this.lblCost);
            this.grpOdo.Controls.Add(this.txtCost);
            this.grpOdo.Location = new System.Drawing.Point(15, 130);
            this.grpOdo.Name = "grpOdo";
            this.grpOdo.Size = new System.Drawing.Size(670, 105);
            this.grpOdo.TabIndex = 1;
            this.grpOdo.TabStop = false;
            this.grpOdo.Text = "Odometer & Cost";
            //
            // lblLast
            //
            this.lblLast.AutoSize = true;
            this.lblLast.Location = new System.Drawing.Point(15, 28);
            this.lblLast.Name = "lblLast";
            this.lblLast.Text = "Last Oil Change (km):";
            //
            // txtLastOdo
            //
            this.txtLastOdo.Location = new System.Drawing.Point(190, 25);
            this.txtLastOdo.Name = "txtLastOdo";
            this.txtLastOdo.Size = new System.Drawing.Size(110, 25);
            this.txtLastOdo.TabIndex = 0;
            this.txtLastOdo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.NumbersOnly_KeyPress);
            //
            // lblCurrent
            //
            this.lblCurrent.AutoSize = true;
            this.lblCurrent.Location = new System.Drawing.Point(330, 28);
            this.lblCurrent.Name = "lblCurrent";
            this.lblCurrent.Text = "Current Odometer (km):";
            //
            // txtCurrentOdo
            //
            this.txtCurrentOdo.Location = new System.Drawing.Point(520, 25);
            this.txtCurrentOdo.Name = "txtCurrentOdo";
            this.txtCurrentOdo.Size = new System.Drawing.Size(110, 25);
            this.txtCurrentOdo.TabIndex = 1;
            this.txtCurrentOdo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.NumbersOnly_KeyPress);
            //
            // lblCost
            //
            this.lblCost.AutoSize = true;
            this.lblCost.Location = new System.Drawing.Point(15, 65);
            this.lblCost.Name = "lblCost";
            this.lblCost.Text = "Oil Cost (P):";
            //
            // txtCost
            //
            this.txtCost.Location = new System.Drawing.Point(190, 62);
            this.txtCost.Name = "txtCost";
            this.txtCost.Size = new System.Drawing.Size(110, 25);
            this.txtCost.TabIndex = 2;
            this.txtCost.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Cost_KeyPress);
            //
            // btnCheck
            //
            this.btnCheck.BackColor = System.Drawing.Color.SteelBlue;
            this.btnCheck.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheck.ForeColor = System.Drawing.Color.White;
            this.btnCheck.Location = new System.Drawing.Point(15, 245);
            this.btnCheck.Name = "btnCheck";
            this.btnCheck.Size = new System.Drawing.Size(150, 35);
            this.btnCheck.TabIndex = 2;
            this.btnCheck.Text = "Check Status";
            this.btnCheck.UseVisualStyleBackColor = false;
            this.btnCheck.Click += new System.EventHandler(this.btnCheck_Click);
            //
            // btnSave
            //
            this.btnSave.BackColor = System.Drawing.Color.SeaGreen;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(175, 245);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(150, 35);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "Save Oil Change";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnClear
            //
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Location = new System.Drawing.Point(335, 245);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(150, 35);
            this.btnClear.TabIndex = 4;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            //
            // btnLogout
            //
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Location = new System.Drawing.Point(535, 245);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(150, 35);
            this.btnLogout.TabIndex = 5;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            //
            // lblStatus
            //
            this.lblStatus.AutoSize = false;
            this.lblStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblStatus.Location = new System.Drawing.Point(15, 292);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(670, 55);
            this.lblStatus.TabIndex = 21;
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblRemaining
            //
            this.lblRemaining.AutoSize = false;
            this.lblRemaining.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblRemaining.Location = new System.Drawing.Point(15, 350);
            this.lblRemaining.Name = "lblRemaining";
            this.lblRemaining.Size = new System.Drawing.Size(670, 25);
            this.lblRemaining.TabIndex = 22;
            this.lblRemaining.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // progressOil
            //
            this.progressOil.Location = new System.Drawing.Point(15, 380);
            this.progressOil.Maximum = 1500;
            this.progressOil.Name = "progressOil";
            this.progressOil.Size = new System.Drawing.Size(670, 22);
            this.progressOil.TabIndex = 23;
            //
            // dgvHistory
            //
            this.dgvHistory.AllowUserToAddRows = false;
            this.dgvHistory.AllowUserToDeleteRows = false;
            this.dgvHistory.BackgroundColor = System.Drawing.Color.White;
            this.dgvHistory.Location = new System.Drawing.Point(15, 415);
            this.dgvHistory.MultiSelect = false;
            this.dgvHistory.Name = "dgvHistory";
            this.dgvHistory.ReadOnly = true;
            this.dgvHistory.RowHeadersVisible = false;
            this.dgvHistory.Size = new System.Drawing.Size(670, 120);
            this.dgvHistory.TabIndex = 24;
            //
            // btnDelete
            //
            this.btnDelete.BackColor = System.Drawing.Color.IndianRed;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(15, 545);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(150, 32);
            this.btnDelete.TabIndex = 6;
            this.btnDelete.Text = "Delete Selected";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            //
            // lblTotal
            //
            this.lblTotal.AutoSize = false;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(385, 548);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(300, 28);
            this.lblTotal.TabIndex = 25;
            this.lblTotal.Text = "Total Spent: P0.00";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // frmMain
            //
            this.AcceptButton = this.btnCheck;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(700, 595);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.grpMoto);
            this.Controls.Add(this.grpOdo);
            this.Controls.Add(this.btnCheck);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblRemaining);
            this.Controls.Add(this.progressOil);
            this.Controls.Add(this.dgvHistory);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.lblTotal);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Oil Change Reminder";
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.grpMoto.ResumeLayout(false);
            this.grpMoto.PerformLayout();
            this.grpOdo.ResumeLayout(false);
            this.grpOdo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpMoto;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.TextBox txtModel;
        private System.Windows.Forms.Label lblPlate;
        private System.Windows.Forms.TextBox txtPlate;
        private System.Windows.Forms.GroupBox grpOdo;
        private System.Windows.Forms.Label lblLast;
        private System.Windows.Forms.TextBox txtLastOdo;
        private System.Windows.Forms.Label lblCurrent;
        private System.Windows.Forms.TextBox txtCurrentOdo;
        private System.Windows.Forms.Label lblCost;
        private System.Windows.Forms.TextBox txtCost;
        private System.Windows.Forms.Button btnCheck;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblRemaining;
        private System.Windows.Forms.ProgressBar progressOil;
        private System.Windows.Forms.DataGridView dgvHistory;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label lblTotal;
    }
}
