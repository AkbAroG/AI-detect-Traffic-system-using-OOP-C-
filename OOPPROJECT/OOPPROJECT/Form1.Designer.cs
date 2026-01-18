
namespace SmartTrafficManagementSystem
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Button btnSimulate;
        private System.Windows.Forms.Button btnStartCycle;
        private System.Windows.Forms.Button btnStop;

        private System.Windows.Forms.Label lblCurrentGreen;
        private System.Windows.Forms.Label lblCountdown;

        private System.Windows.Forms.DataGridView dgv;

        private System.Windows.Forms.GroupBox grpSignals;
        private System.Windows.Forms.Label lblNorthTitle;
        private System.Windows.Forms.Label lblSouthTitle;
        private System.Windows.Forms.Label lblEastTitle;
        private System.Windows.Forms.Label lblWestTitle;

        private System.Windows.Forms.Label lblNorthSignal;
        private System.Windows.Forms.Label lblSouthSignal;
        private System.Windows.Forms.Label lblEastSignal;
        private System.Windows.Forms.Label lblWestSignal;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnSimulate = new System.Windows.Forms.Button();
            this.btnStartCycle = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.lblCurrentGreen = new System.Windows.Forms.Label();
            this.lblCountdown = new System.Windows.Forms.Label();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.grpSignals = new System.Windows.Forms.GroupBox();

            this.lblNorthTitle = new System.Windows.Forms.Label();
            this.lblSouthTitle = new System.Windows.Forms.Label();
            this.lblEastTitle = new System.Windows.Forms.Label();
            this.lblWestTitle = new System.Windows.Forms.Label();

            this.lblNorthSignal = new System.Windows.Forms.Label();
            this.lblSouthSignal = new System.Windows.Forms.Label();
            this.lblEastSignal = new System.Windows.Forms.Label();
            this.lblWestSignal = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.grpSignals.SuspendLayout();
            this.SuspendLayout();

            // btnSimulate
            this.btnSimulate.Location = new System.Drawing.Point(18, 16);
            this.btnSimulate.Size = new System.Drawing.Size(200, 34);
            this.btnSimulate.Text = "Simulate / Detect";

            // btnStartCycle
            this.btnStartCycle.Location = new System.Drawing.Point(228, 16);
            this.btnStartCycle.Size = new System.Drawing.Size(120, 34);
            this.btnStartCycle.Text = "Start Cycle";

            // btnStop
            this.btnStop.Location = new System.Drawing.Point(358, 16);
            this.btnStop.Size = new System.Drawing.Size(120, 34);
            this.btnStop.Text = "Stop";

            // lblCurrentGreen
            this.lblCurrentGreen.AutoSize = true;
            this.lblCurrentGreen.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCurrentGreen.Location = new System.Drawing.Point(505, 18);
            this.lblCurrentGreen.Text = "Current GREEN: -";

            // lblCountdown
            this.lblCountdown.AutoSize = true;
            this.lblCountdown.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCountdown.Location = new System.Drawing.Point(505, 40);
            this.lblCountdown.Text = "Time Remaining: -";

            // dgv
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.ReadOnly = true;
            this.dgv.RowHeadersVisible = false;
            this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.Location = new System.Drawing.Point(18, 80);
            this.dgv.Size = new System.Drawing.Size(960, 300);

            this.dgv.Columns.Add("Route", "Route");
            this.dgv.Columns.Add("Car", "Car");
            this.dgv.Columns.Add("Bike", "Bike");
            this.dgv.Columns.Add("Truck", "Truck/WaterTanker");
            this.dgv.Columns.Add("TukTuk", "TukTuk/DonkeyCart");
            this.dgv.Columns.Add("Cycle", "Cycle");
            this.dgv.Columns.Add("Tempo", "Tempo");
            this.dgv.Columns.Add("Density", "Weighted Density");
            this.dgv.Columns.Add("GreenTime", "Green Time (s)");
            this.dgv.Columns.Add("Order", "Order");

            // grpSignals
            this.grpSignals.Location = new System.Drawing.Point(18, 400);
            this.grpSignals.Size = new System.Drawing.Size(960, 165);
            this.grpSignals.Text = "Signals";

            this.lblNorthTitle.Text = "North";
            this.lblNorthTitle.Location = new System.Drawing.Point(35, 28);

            this.lblSouthTitle.Text = "South";
            this.lblSouthTitle.Location = new System.Drawing.Point(275, 28);

            this.lblEastTitle.Text = "East";
            this.lblEastTitle.Location = new System.Drawing.Point(515, 28);

            this.lblWestTitle.Text = "West";
            this.lblWestTitle.Location = new System.Drawing.Point(755, 28);

            SetupSignalLabel(this.lblNorthSignal, 25, 55);
            SetupSignalLabel(this.lblSouthSignal, 265, 55);
            SetupSignalLabel(this.lblEastSignal, 505, 55);
            SetupSignalLabel(this.lblWestSignal, 745, 55);

            this.grpSignals.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                lblNorthTitle,lblSouthTitle,lblEastTitle,lblWestTitle,
                lblNorthSignal,lblSouthSignal,lblEastSignal,lblWestSignal
            });

            // Form
            this.ClientSize = new System.Drawing.Size(998, 590);
            this.Controls.Add(this.grpSignals);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.lblCountdown);
            this.Controls.Add(this.lblCurrentGreen);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.btnStartCycle);
            this.Controls.Add(this.btnSimulate);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Smart Traffic Management System";

            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.grpSignals.ResumeLayout(false);
            this.grpSignals.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private static void SetupSignalLabel(System.Windows.Forms.Label lbl, int left, int top)
        {
            lbl.Left = left;
            lbl.Top = top;
            lbl.Width = 190;
            lbl.Height = 85;
            lbl.Text = "RED";
            lbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lbl.BackColor = System.Drawing.Color.DarkRed;
            lbl.ForeColor = System.Drawing.Color.White;
            lbl.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            lbl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        }
    }
}