namespace AutokolcsonzesGUI
{
    partial class FormMain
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fájlToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.megnyitásToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.hozzáadásToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.újAdatToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.szűrésToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kilépésToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panel1 = new System.Windows.Forms.Panel();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.legnépszerűbbMárkaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.legdrágábbKölcsönzésToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.legtöbbetKölcsönzőÜgyfélToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kölcsönzésekSzámaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kölcsönzésekÁtlagosIdőtartalmaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.összesítettDíjSUMToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.decemberiKölcsönzésekToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.button1 = new System.Windows.Forms.Button();
            this.névAlapjánToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dataGridView1.Location = new System.Drawing.Point(0, 130);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(800, 320);
            this.dataGridView1.TabIndex = 1;
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fájlToolStripMenuItem,
            this.hozzáadásToolStripMenuItem,
            this.szűrésToolStripMenuItem,
            this.kilépésToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 2;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fájlToolStripMenuItem
            // 
            this.fájlToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.megnyitásToolStripMenuItem});
            this.fájlToolStripMenuItem.Name = "fájlToolStripMenuItem";
            this.fájlToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fájlToolStripMenuItem.Text = "Fájl";
            // 
            // megnyitásToolStripMenuItem
            // 
            this.megnyitásToolStripMenuItem.Name = "megnyitásToolStripMenuItem";
            this.megnyitásToolStripMenuItem.Size = new System.Drawing.Size(129, 22);
            this.megnyitásToolStripMenuItem.Text = "Megnyitás";
            this.megnyitásToolStripMenuItem.Click += new System.EventHandler(this.megnyitásToolStripMenuItem_Click);
            // 
            // hozzáadásToolStripMenuItem
            // 
            this.hozzáadásToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.újAdatToolStripMenuItem});
            this.hozzáadásToolStripMenuItem.Name = "hozzáadásToolStripMenuItem";
            this.hozzáadásToolStripMenuItem.Size = new System.Drawing.Size(84, 20);
            this.hozzáadásToolStripMenuItem.Text = "Hozzáadás...";
            // 
            // újAdatToolStripMenuItem
            // 
            this.újAdatToolStripMenuItem.Name = "újAdatToolStripMenuItem";
            this.újAdatToolStripMenuItem.Size = new System.Drawing.Size(113, 22);
            this.újAdatToolStripMenuItem.Text = "Új Adat";
            this.újAdatToolStripMenuItem.Click += new System.EventHandler(this.újAdatToolStripMenuItem_Click);
            // 
            // szűrésToolStripMenuItem
            // 
            this.szűrésToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.névAlapjánToolStripMenuItem});
            this.szűrésToolStripMenuItem.Name = "szűrésToolStripMenuItem";
            this.szűrésToolStripMenuItem.Size = new System.Drawing.Size(61, 20);
            this.szűrésToolStripMenuItem.Text = "Szűrés...";
            // 
            // kilépésToolStripMenuItem
            // 
            this.kilépésToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.legnépszerűbbMárkaToolStripMenuItem,
            this.legdrágábbKölcsönzésToolStripMenuItem,
            this.legtöbbetKölcsönzőÜgyfélToolStripMenuItem,
            this.kölcsönzésekSzámaToolStripMenuItem,
            this.kölcsönzésekÁtlagosIdőtartalmaToolStripMenuItem,
            this.összesítettDíjSUMToolStripMenuItem,
            this.decemberiKölcsönzésekToolStripMenuItem});
            this.kilépésToolStripMenuItem.Name = "kilépésToolStripMenuItem";
            this.kilépésToolStripMenuItem.Size = new System.Drawing.Size(83, 20);
            this.kilépésToolStripMenuItem.Text = "Műveletek...";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.textBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 24);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 100);
            this.panel1.TabIndex = 3;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(3, 15);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(248, 20);
            this.textBox1.TabIndex = 0;
            this.textBox1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox1_KeyDown);
            // 
            // legnépszerűbbMárkaToolStripMenuItem
            // 
            this.legnépszerűbbMárkaToolStripMenuItem.Name = "legnépszerűbbMárkaToolStripMenuItem";
            this.legnépszerűbbMárkaToolStripMenuItem.Size = new System.Drawing.Size(190, 22);
            this.legnépszerűbbMárkaToolStripMenuItem.Text = "Legnépszerűbb Márka";
            this.legnépszerűbbMárkaToolStripMenuItem.Click += new System.EventHandler(this.legnépszerűbbMárkaToolStripMenuItem_Click);
            // 
            // legdrágábbKölcsönzésToolStripMenuItem
            // 
            this.legdrágábbKölcsönzésToolStripMenuItem.Name = "legdrágábbKölcsönzésToolStripMenuItem";
            this.legdrágábbKölcsönzésToolStripMenuItem.Size = new System.Drawing.Size(197, 22);
            this.legdrágábbKölcsönzésToolStripMenuItem.Text = "Legdrágább kölcsönzés";
            this.legdrágábbKölcsönzésToolStripMenuItem.Click += new System.EventHandler(this.legdrágábbKölcsönzésToolStripMenuItem_Click);
            // 
            // legtöbbetKölcsönzőÜgyfélToolStripMenuItem
            // 
            this.legtöbbetKölcsönzőÜgyfélToolStripMenuItem.Name = "legtöbbetKölcsönzőÜgyfélToolStripMenuItem";
            this.legtöbbetKölcsönzőÜgyfélToolStripMenuItem.Size = new System.Drawing.Size(221, 22);
            this.legtöbbetKölcsönzőÜgyfélToolStripMenuItem.Text = "Legtöbbet kölcsönző Ügyfél";
            this.legtöbbetKölcsönzőÜgyfélToolStripMenuItem.Click += new System.EventHandler(this.legtöbbetKölcsönzőÜgyfélToolStripMenuItem_Click);
            // 
            // kölcsönzésekSzámaToolStripMenuItem
            // 
            this.kölcsönzésekSzámaToolStripMenuItem.Name = "kölcsönzésekSzámaToolStripMenuItem";
            this.kölcsönzésekSzámaToolStripMenuItem.Size = new System.Drawing.Size(221, 22);
            this.kölcsönzésekSzámaToolStripMenuItem.Text = "Kölcsönzések száma";
            this.kölcsönzésekSzámaToolStripMenuItem.Click += new System.EventHandler(this.kölcsönzésekSzámaToolStripMenuItem_Click);
            // 
            // kölcsönzésekÁtlagosIdőtartalmaToolStripMenuItem
            // 
            this.kölcsönzésekÁtlagosIdőtartalmaToolStripMenuItem.Name = "kölcsönzésekÁtlagosIdőtartalmaToolStripMenuItem";
            this.kölcsönzésekÁtlagosIdőtartalmaToolStripMenuItem.Size = new System.Drawing.Size(249, 22);
            this.kölcsönzésekÁtlagosIdőtartalmaToolStripMenuItem.Text = "Kölcsönzések átlagos időtartalma";
            this.kölcsönzésekÁtlagosIdőtartalmaToolStripMenuItem.Click += new System.EventHandler(this.kölcsönzésekÁtlagosIdőtartalmaToolStripMenuItem_Click);
            // 
            // összesítettDíjSUMToolStripMenuItem
            // 
            this.összesítettDíjSUMToolStripMenuItem.Name = "összesítettDíjSUMToolStripMenuItem";
            this.összesítettDíjSUMToolStripMenuItem.Size = new System.Drawing.Size(249, 22);
            this.összesítettDíjSUMToolStripMenuItem.Text = "Összesített díj (SUM)";
            this.összesítettDíjSUMToolStripMenuItem.Click += new System.EventHandler(this.összesítettDíjSUMToolStripMenuItem_Click);
            // 
            // decemberiKölcsönzésekToolStripMenuItem
            // 
            this.decemberiKölcsönzésekToolStripMenuItem.Name = "decemberiKölcsönzésekToolStripMenuItem";
            this.decemberiKölcsönzésekToolStripMenuItem.Size = new System.Drawing.Size(249, 22);
            this.decemberiKölcsönzésekToolStripMenuItem.Text = "Decemberi kölcsönzések";
            this.decemberiKölcsönzésekToolStripMenuItem.Click += new System.EventHandler(this.decemberiKölcsönzésekToolStripMenuItem_Click);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.button1.Location = new System.Drawing.Point(722, 3);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 37);
            this.button1.TabIndex = 1;
            this.button1.Text = "Bezárás";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // névAlapjánToolStripMenuItem
            // 
            this.névAlapjánToolStripMenuItem.Name = "névAlapjánToolStripMenuItem";
            this.névAlapjánToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.névAlapjánToolStripMenuItem.Text = "Név alapján";
            this.névAlapjánToolStripMenuItem.Click += new System.EventHandler(this.névAlapjánToolStripMenuItem_Click);
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FormMain";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fájlToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem megnyitásToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem hozzáadásToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem szűrésToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem újAdatToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kilépésToolStripMenuItem;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.ToolStripMenuItem legnépszerűbbMárkaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem legdrágábbKölcsönzésToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem legtöbbetKölcsönzőÜgyfélToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kölcsönzésekSzámaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kölcsönzésekÁtlagosIdőtartalmaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem összesítettDíjSUMToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem decemberiKölcsönzésekToolStripMenuItem;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ToolStripMenuItem névAlapjánToolStripMenuItem;
    }
}

