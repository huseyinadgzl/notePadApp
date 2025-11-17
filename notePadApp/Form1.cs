using System;
using System.IO;
using System.Windows.Forms;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        this.Text = "Basit Not Defteri";
    }

    private void yeniToolStripMenuItem_Click(object sender, EventArgs e)
    {
        textBox1.Clear();
        this.Text = "Basit Not Defteri - Yeni";
    }

    private void açToolStripMenuItem_Click(object sender, EventArgs e)
    {
        openFileDialog1.Filter = "Metin Dosyaları (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*";
        if (openFileDialog1.ShowDialog() == DialogResult.OK)
        {
            try
            {
                textBox1.Text = File.ReadAllText(openFileDialog1.FileName);
                this.Text = "Basit Not Defteri - " + Path.GetFileName(openFileDialog1.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dosya okuma hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void kaydetToolStripMenuItem_Click(object sender, EventArgs e)
    {
        saveFileDialog1.Filter = "Metin Dosyaları (*.txt)|*.txt";
        if (saveFileDialog1.ShowDialog() == DialogResult.OK)
        {
            try
            {
                File.WriteAllText(saveFileDialog1.FileName, textBox1.Text);
                this.Text = "Basit Not Defteri - " + Path.GetFileName(saveFileDialog1.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dosya kaydetme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void InitializeComponent()
    {
        this.textBox1 = new System.Windows.Forms.TextBox();
        this.menuStrip1 = new System.Windows.Forms.MenuStrip();
        this.dosyaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.yeniToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.açToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.kaydetToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
        this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
        this.menuStrip1.SuspendLayout();
        this.SuspendLayout();
        // 
        // textBox1
        // 
        this.textBox1.Dock = System.Windows.Forms.DockStyle.Fill;
        this.textBox1.Location = new System.Drawing.Point(0, 24);
        this.textBox1.Multiline = true;
        this.textBox1.Name = "textBox1";
        this.textBox1.Size = new System.Drawing.Size(800, 426);
        this.textBox1.TabIndex = 0;
        // 
        // menuStrip1
        // 
        this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.dosyaToolStripMenuItem});
        this.menuStrip1.Location = new System.Drawing.Point(0, 0);
        this.menuStrip1.Name = "menuStrip1";
        this.menuStrip1.Size = new System.Drawing.Size(800, 24);
        this.menuStrip1.TabIndex = 1;
        this.menuStrip1.Text = "menuStrip1";
        // 
        // dosyaToolStripMenuItem
        // 
        this.dosyaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.yeniToolStripMenuItem,
            this.açToolStripMenuItem,
            this.kaydetToolStripMenuItem});
        this.dosyaToolStripMenuItem.Name = "dosyaToolStripMenuItem";
        this.dosyaToolStripMenuItem.Size = new System.Drawing.Size(51, 20);
        this.dosyaToolStripMenuItem.Text = "Dosya";
        // 
        // yeniToolStripMenuItem
        // 
        this.yeniToolStripMenuItem.Name = "yeniToolStripMenuItem";
        this.yeniToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        this.yeniToolStripMenuItem.Text = "Yeni";
        this.yeniToolStripMenuItem.Click += new System.EventHandler(this.yeniToolStripMenuItem_Click);
        // 
        // açToolStripMenuItem
        // 
        this.açToolStripMenuItem.Name = "açToolStripMenuItem";
        this.açToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        this.açToolStripMenuItem.Text = "Aç";
        this.açToolStripMenuItem.Click += new System.EventHandler(this.açToolStripMenuItem_Click);
        // 
        // kaydetToolStripMenuItem
        // 
        this.kaydetToolStripMenuItem.Name = "kaydetToolStripMenuItem";
        this.kaydetToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        this.kaydetToolStripMenuItem.Text = "Kaydet";
        this.kaydetToolStripMenuItem.Click += new System.EventHandler(this.kaydetToolStripMenuItem_Click);
        // 
        // openFileDialog1
        // 
        this.openFileDialog1.FileName = "openFileDialog1";
        // 
        // Form1
        // 
        this.ClientSize = new System.Drawing.Size(800, 450);
        this.Controls.Add(this.textBox1);
        this.Controls.Add(this.menuStrip1);
        this.MainMenuStrip = this.menuStrip1;
        this.Name = "Form1";
        this.menuStrip1.ResumeLayout(false);
        this.menuStrip1.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();

    }

    private System.Windows.Forms.TextBox textBox1;
    private System.Windows.Forms.MenuStrip menuStrip1;
    private System.Windows.Forms.ToolStripMenuItem dosyaToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem yeniToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem açToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem kaydetToolStripMenuItem;
    private System.Windows.Forms.OpenFileDialog openFileDialog1;
    private System.Windows.Forms.SaveFileDialog saveFileDialog1;
}