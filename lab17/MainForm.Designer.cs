using System.Drawing;
using System.Windows.Forms;

namespace lab17
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;

        private GroupBox grpMoney;
        private Label lblH1;
        private Label lblK1;
        private Label lblH2;
        private Label lblK2;
        private TextBox txtH1;
        private TextBox txtK1;
        private TextBox txtH2;
        private TextBox txtK2;
        private Button btnMoneyAdd;

        private GroupBox grpFraction;
        private Label lblWhole;
        private Label lblNum;
        private Label lblDen;
        private TextBox txtW1;
        private TextBox txtN1;
        private TextBox txtD1;
        private TextBox txtW2;
        private TextBox txtN2;
        private TextBox txtD2;
        private Button btnFractionAdd;

        private GroupBox grpResult;
        private TextBox txtResult;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpMoney = new System.Windows.Forms.GroupBox();
            this.lblH1 = new System.Windows.Forms.Label();
            this.lblK1 = new System.Windows.Forms.Label();
            this.lblH2 = new System.Windows.Forms.Label();
            this.lblK2 = new System.Windows.Forms.Label();
            this.txtH1 = new System.Windows.Forms.TextBox();
            this.txtK1 = new System.Windows.Forms.TextBox();
            this.txtH2 = new System.Windows.Forms.TextBox();
            this.txtK2 = new System.Windows.Forms.TextBox();
            this.btnMoneyAdd = new System.Windows.Forms.Button();
            this.grpFraction = new System.Windows.Forms.GroupBox();
            this.lblWhole = new System.Windows.Forms.Label();
            this.lblNum = new System.Windows.Forms.Label();
            this.lblDen = new System.Windows.Forms.Label();
            this.txtW1 = new System.Windows.Forms.TextBox();
            this.txtN1 = new System.Windows.Forms.TextBox();
            this.txtD1 = new System.Windows.Forms.TextBox();
            this.txtW2 = new System.Windows.Forms.TextBox();
            this.txtN2 = new System.Windows.Forms.TextBox();
            this.txtD2 = new System.Windows.Forms.TextBox();
            this.btnFractionAdd = new System.Windows.Forms.Button();
            this.grpResult = new System.Windows.Forms.GroupBox();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.grpMoney.SuspendLayout();
            this.grpFraction.SuspendLayout();
            this.grpResult.SuspendLayout();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(120)))));
            this.lblTitle.Location = new System.Drawing.Point(20, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(593, 46);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Pair Classes Demo (Money Fraction)";

            // grpMoney
            this.grpMoney.Controls.Add(this.lblH1);
            this.grpMoney.Controls.Add(this.lblK1);
            this.grpMoney.Controls.Add(this.lblH2);
            this.grpMoney.Controls.Add(this.lblK2);
            this.grpMoney.Controls.Add(this.txtH1);
            this.grpMoney.Controls.Add(this.txtK1);
            this.grpMoney.Controls.Add(this.txtH2);
            this.grpMoney.Controls.Add(this.txtK2);
            this.grpMoney.Controls.Add(this.btnMoneyAdd);
            this.grpMoney.Location = new System.Drawing.Point(20, 70);
            this.grpMoney.Name = "grpMoney";
            this.grpMoney.Size = new System.Drawing.Size(350, 200);
            this.grpMoney.TabIndex = 1;
            this.grpMoney.TabStop = false;
            this.grpMoney.Text = "Money Operations";

            // lblH1
            this.lblH1.Location = new System.Drawing.Point(98, 24);
            this.lblH1.Name = "lblH1";
            this.lblH1.Size = new System.Drawing.Size(60, 23);
            this.lblH1.TabIndex = 0;
            this.lblH1.Text = "грн";

            // lblK1
            this.lblK1.Location = new System.Drawing.Point(188, 24);
            this.lblK1.Name = "lblK1";
            this.lblK1.Size = new System.Drawing.Size(60, 23);
            this.lblK1.TabIndex = 1;
            this.lblK1.Text = "коп";

            // lblH2
            this.lblH2.Location = new System.Drawing.Point(98, 84);
            this.lblH2.Name = "lblH2";
            this.lblH2.Size = new System.Drawing.Size(60, 23);
            this.lblH2.TabIndex = 2;
            this.lblH2.Text = "грн";

            // lblK2
            this.lblK2.Location = new System.Drawing.Point(188, 84);
            this.lblK2.Name = "lblK2";
            this.lblK2.Size = new System.Drawing.Size(60, 23);
            this.lblK2.TabIndex = 3;
            this.lblK2.Text = "коп";

            // txtH1
            this.txtH1.Location = new System.Drawing.Point(98, 50);
            this.txtH1.Name = "txtH1";
            this.txtH1.Size = new System.Drawing.Size(60, 30);
            this.txtH1.TabIndex = 4;

            // txtK1
            this.txtK1.Location = new System.Drawing.Point(188, 50);
            this.txtK1.Name = "txtK1";
            this.txtK1.Size = new System.Drawing.Size(60, 30);
            this.txtK1.TabIndex = 5;

            // txtH2
            this.txtH2.Location = new System.Drawing.Point(98, 110);
            this.txtH2.Name = "txtH2";
            this.txtH2.Size = new System.Drawing.Size(60, 30);
            this.txtH2.TabIndex = 6;

            // txtK2
            this.txtK2.Location = new System.Drawing.Point(188, 110);
            this.txtK2.Name = "txtK2";
            this.txtK2.Size = new System.Drawing.Size(60, 30);
            this.txtK2.TabIndex = 7;

            // btnMoneyAdd
            this.btnMoneyAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(149)))), ((int)(((byte)(237)))));
            this.btnMoneyAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMoneyAdd.ForeColor = System.Drawing.Color.White;
            this.btnMoneyAdd.Location = new System.Drawing.Point(100, 150);
            this.btnMoneyAdd.Name = "btnMoneyAdd";
            this.btnMoneyAdd.Size = new System.Drawing.Size(150, 35);
            this.btnMoneyAdd.TabIndex = 8;
            this.btnMoneyAdd.Text = "Add Money";
            this.btnMoneyAdd.UseVisualStyleBackColor = false;
            this.btnMoneyAdd.Click += new System.EventHandler(this.btnMoneyAdd_Click);

            // grpFraction
            this.grpFraction.Controls.Add(this.lblWhole);
            this.grpFraction.Controls.Add(this.lblNum);
            this.grpFraction.Controls.Add(this.lblDen);
            this.grpFraction.Controls.Add(this.txtW1);
            this.grpFraction.Controls.Add(this.txtN1);
            this.grpFraction.Controls.Add(this.txtD1);
            this.grpFraction.Controls.Add(this.txtW2);
            this.grpFraction.Controls.Add(this.txtN2);
            this.grpFraction.Controls.Add(this.txtD2);
            this.grpFraction.Controls.Add(this.btnFractionAdd);
            this.grpFraction.Location = new System.Drawing.Point(400, 70);
            this.grpFraction.Name = "grpFraction";
            this.grpFraction.Size = new System.Drawing.Size(350, 200);
            this.grpFraction.TabIndex = 2;
            this.grpFraction.TabStop = false;
            this.grpFraction.Text = "Fraction Operations";
 
            // lblWhole
            this.lblWhole.AutoSize = true;
            this.lblWhole.Location = new System.Drawing.Point(64, 34);
            this.lblWhole.Name = "lblWhole";
            this.lblWhole.Size = new System.Drawing.Size(59, 23);
            this.lblWhole.TabIndex = 0;
            this.lblWhole.Text = "Whole";

            // lblNum 
            this.lblNum.AutoSize = true;
            this.lblNum.Location = new System.Drawing.Point(153, 34);
            this.lblNum.Name = "lblNum";
            this.lblNum.Size = new System.Drawing.Size(48, 23);
            this.lblNum.TabIndex = 1;
            this.lblNum.Text = "Num";

            // lblDen
            this.lblDen.AutoSize = true;
            this.lblDen.Location = new System.Drawing.Point(241, 34);
            this.lblDen.Name = "lblDen";
            this.lblDen.Size = new System.Drawing.Size(41, 23);
            this.lblDen.TabIndex = 2;
            this.lblDen.Text = "Den";

            // txtW1 
            this.txtW1.Location = new System.Drawing.Point(68, 60);
            this.txtW1.Name = "txtW1";
            this.txtW1.Size = new System.Drawing.Size(40, 30);
            this.txtW1.TabIndex = 3;

            // txtN1
            this.txtN1.Location = new System.Drawing.Point(157, 60);
            this.txtN1.Name = "txtN1";
            this.txtN1.Size = new System.Drawing.Size(40, 30);
            this.txtN1.TabIndex = 4;

            // txtD1
            this.txtD1.Location = new System.Drawing.Point(242, 60);
            this.txtD1.Name = "txtD1";
            this.txtD1.Size = new System.Drawing.Size(40, 30);
            this.txtD1.TabIndex = 5;

            // txtW2
            this.txtW2.Location = new System.Drawing.Point(68, 110);
            this.txtW2.Name = "txtW2";
            this.txtW2.Size = new System.Drawing.Size(40, 30);
            this.txtW2.TabIndex = 6;

            // txtN2
            this.txtN2.Location = new System.Drawing.Point(157, 110);
            this.txtN2.Name = "txtN2";
            this.txtN2.Size = new System.Drawing.Size(40, 30);
            this.txtN2.TabIndex = 7;

            // txtD2
            this.txtD2.Location = new System.Drawing.Point(242, 110);
            this.txtD2.Name = "txtD2";
            this.txtD2.Size = new System.Drawing.Size(40, 30);
            this.txtD2.TabIndex = 8;

            // btnFractionAdd
            this.btnFractionAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(179)))), ((int)(((byte)(113)))));
            this.btnFractionAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFractionAdd.ForeColor = System.Drawing.Color.White;
            this.btnFractionAdd.Location = new System.Drawing.Point(100, 150);
            this.btnFractionAdd.Name = "btnFractionAdd";
            this.btnFractionAdd.Size = new System.Drawing.Size(150, 35);
            this.btnFractionAdd.TabIndex = 9;
            this.btnFractionAdd.Text = "Add Fraction";
            this.btnFractionAdd.UseVisualStyleBackColor = false;
            this.btnFractionAdd.Click += new System.EventHandler(this.btnFractionAdd_Click);

            // grpResult
            this.grpResult.Controls.Add(this.txtResult);
            this.grpResult.Location = new System.Drawing.Point(20, 300);
            this.grpResult.Name = "grpResult";
            this.grpResult.Size = new System.Drawing.Size(730, 100);
            this.grpResult.TabIndex = 3;
            this.grpResult.TabStop = false;
            this.grpResult.Text = "Result";

            // txtResult
            this.txtResult.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtResult.Location = new System.Drawing.Point(20, 40);
            this.txtResult.Name = "txtResult";
            this.txtResult.Size = new System.Drawing.Size(680, 34);
            this.txtResult.TabIndex = 0;

            // MainForm
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(780, 430);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.grpMoney);
            this.Controls.Add(this.grpFraction);
            this.Controls.Add(this.grpResult);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "MainForm";
            this.Text = "Lab17 Pair Demo";
            this.grpMoney.ResumeLayout(false);
            this.grpMoney.PerformLayout();
            this.grpFraction.ResumeLayout(false);
            this.grpFraction.PerformLayout();
            this.grpResult.ResumeLayout(false);
            this.grpResult.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
