namespace Cofrin
{
    partial class formLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(formLogin));
            statusStrip1 = new StatusStrip();
            toolStrip1 = new ToolStrip();
            toolStripLabel1 = new ToolStripLabel();
            toolStripLabel4 = new ToolStripLabel();
            txtLogin = new ToolStripTextBox();
            toolStripLabel2 = new ToolStripLabel();
            txtPassword = new ToolStripTextBox();
            btnConfirmar = new ToolStripButton();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // statusStrip1
            // 
            statusStrip1.Location = new Point(0, 429);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(420, 22);
            statusStrip1.TabIndex = 0;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStrip1
            // 
            toolStrip1.Anchor = AnchorStyles.Left;
            toolStrip1.BackColor = Color.FromArgb(205, 198, 180);
            toolStrip1.Dock = DockStyle.None;
            toolStrip1.GripStyle = ToolStripGripStyle.Hidden;
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolStripLabel1, toolStripLabel4, txtLogin, toolStripLabel2, txtPassword, btnConfirmar });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(418, 25);
            toolStrip1.TabIndex = 1;
            toolStrip1.Text = "toolStrip1";
            // 
            // toolStripLabel1
            // 
            toolStripLabel1.Name = "toolStripLabel1";
            toolStripLabel1.Size = new Size(0, 22);
            // 
            // toolStripLabel4
            // 
            toolStripLabel4.Font = new Font("Trebuchet MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            toolStripLabel4.ForeColor = Color.FromArgb(41, 71, 107);
            toolStripLabel4.Name = "toolStripLabel4";
            toolStripLabel4.Size = new Size(43, 22);
            toolStripLabel4.Text = "Login:";
            // 
            // txtLogin
            // 
            txtLogin.BackColor = Color.FromArgb(234, 227, 213);
            txtLogin.BorderStyle = BorderStyle.FixedSingle;
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new Size(150, 25);
            // 
            // toolStripLabel2
            // 
            toolStripLabel2.Font = new Font("Trebuchet MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            toolStripLabel2.ForeColor = Color.FromArgb(41, 71, 107);
            toolStripLabel2.Name = "toolStripLabel2";
            toolStripLabel2.Size = new Size(45, 22);
            toolStripLabel2.Text = "Senha:";
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(234, 227, 213);
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(150, 25);
            // 
            // btnConfirmar
            // 
            btnConfirmar.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnConfirmar.Image = (Image)resources.GetObject("btnConfirmar.Image");
            btnConfirmar.ImageTransparentColor = Color.Magenta;
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(23, 22);
            btnConfirmar.Text = "toolStripButton1";
            btnConfirmar.Click += toolStripButton1_Click;
            // 
            // formLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(234, 227, 213);
            ClientSize = new Size(420, 451);
            Controls.Add(toolStrip1);
            Controls.Add(statusStrip1);
            Cursor = Cursors.IBeam;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "formLogin";
            SizeGripStyle = SizeGripStyle.Hide;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private StatusStrip statusStrip1;
        private ToolStrip toolStrip1;
        private ToolStripLabel toolStripLabel1;
        private ToolStripTextBox txtLogin;
        private ToolStripLabel toolStripLabel2;
        private ToolStripTextBox txtPassword;
        private ToolStripButton btnConfirmar;
        private ToolStripLabel toolStripLabel4;
    }
}
