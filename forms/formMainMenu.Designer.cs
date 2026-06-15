namespace Cofrin.forms
{
    partial class formMainMenu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(formMainMenu));
            statusStrip1 = new StatusStrip();
            menuStrip1 = new MenuStrip();
            cadastroToolStripMenuItem = new ToolStripMenuItem();
            entradasToolStripMenuItem = new ToolStripMenuItem();
            saídasToolStripMenuItem = new ToolStripMenuItem();
            loginToolStripMenuItem = new ToolStripMenuItem();
            análisesToolStripMenuItem = new ToolStripMenuItem();
            resumoToolStripMenuItem = new ToolStripMenuItem();
            ganhosAoLongoDoMêsToolStripMenuItem = new ToolStripMenuItem();
            gastosAoLongoDoMêsToolStripMenuItem = new ToolStripMenuItem();
            panelMain = new Panel();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // statusStrip1
            // 
            statusStrip1.Location = new Point(0, 428);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 22);
            statusStrip1.TabIndex = 0;
            statusStrip1.Text = "statusStrip1";
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { cadastroToolStripMenuItem, análisesToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // cadastroToolStripMenuItem
            // 
            cadastroToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { entradasToolStripMenuItem, saídasToolStripMenuItem, loginToolStripMenuItem });
            cadastroToolStripMenuItem.Name = "cadastroToolStripMenuItem";
            cadastroToolStripMenuItem.Size = new Size(66, 20);
            cadastroToolStripMenuItem.Text = "Cadastro";
            // 
            // entradasToolStripMenuItem
            // 
            entradasToolStripMenuItem.Name = "entradasToolStripMenuItem";
            entradasToolStripMenuItem.Size = new Size(119, 22);
            entradasToolStripMenuItem.Text = "Entradas";
            entradasToolStripMenuItem.Click += entradasToolStripMenuItem_Click;
            // 
            // saídasToolStripMenuItem
            // 
            saídasToolStripMenuItem.Name = "saídasToolStripMenuItem";
            saídasToolStripMenuItem.Size = new Size(119, 22);
            saídasToolStripMenuItem.Text = "Saídas";
            // 
            // loginToolStripMenuItem
            // 
            loginToolStripMenuItem.Name = "loginToolStripMenuItem";
            loginToolStripMenuItem.Size = new Size(119, 22);
            loginToolStripMenuItem.Text = "Login";
            // 
            // análisesToolStripMenuItem
            // 
            análisesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { resumoToolStripMenuItem, ganhosAoLongoDoMêsToolStripMenuItem, gastosAoLongoDoMêsToolStripMenuItem });
            análisesToolStripMenuItem.Name = "análisesToolStripMenuItem";
            análisesToolStripMenuItem.Size = new Size(62, 20);
            análisesToolStripMenuItem.Text = "Análises";
            // 
            // resumoToolStripMenuItem
            // 
            resumoToolStripMenuItem.Name = "resumoToolStripMenuItem";
            resumoToolStripMenuItem.Size = new Size(206, 22);
            resumoToolStripMenuItem.Text = "Resumo";
            // 
            // ganhosAoLongoDoMêsToolStripMenuItem
            // 
            ganhosAoLongoDoMêsToolStripMenuItem.Name = "ganhosAoLongoDoMêsToolStripMenuItem";
            ganhosAoLongoDoMêsToolStripMenuItem.Size = new Size(206, 22);
            ganhosAoLongoDoMêsToolStripMenuItem.Text = "Ganhos ao longo do mês";
            // 
            // gastosAoLongoDoMêsToolStripMenuItem
            // 
            gastosAoLongoDoMêsToolStripMenuItem.Name = "gastosAoLongoDoMêsToolStripMenuItem";
            gastosAoLongoDoMêsToolStripMenuItem.Size = new Size(206, 22);
            gastosAoLongoDoMêsToolStripMenuItem.Text = "Gastos ao longo do mês";
            // 
            // panelMain
            // 
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 24);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(800, 404);
            panelMain.TabIndex = 2;
            // 
            // formMainMenu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(234, 227, 213);
            ClientSize = new Size(800, 450);
            Controls.Add(panelMain);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            Name = "formMainMenu";
            Text = "Menu Principal";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private StatusStrip statusStrip1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem cadastroToolStripMenuItem;
        private ToolStripMenuItem entradasToolStripMenuItem;
        private ToolStripMenuItem saídasToolStripMenuItem;
        private ToolStripMenuItem loginToolStripMenuItem;
        private ToolStripMenuItem análisesToolStripMenuItem;
        private ToolStripMenuItem resumoToolStripMenuItem;
        private ToolStripMenuItem ganhosAoLongoDoMêsToolStripMenuItem;
        private ToolStripMenuItem gastosAoLongoDoMêsToolStripMenuItem;
        private Panel panelMain;
    }
}