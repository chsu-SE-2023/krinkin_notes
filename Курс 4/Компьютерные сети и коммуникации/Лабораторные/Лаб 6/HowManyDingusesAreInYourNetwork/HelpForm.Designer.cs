using System.ComponentModel;

namespace HowManyDingusesAreInYourNetwork;

partial class HelpForm
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private IContainer components = null;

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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HelpForm));
        this.tabControl1 = new System.Windows.Forms.TabControl();
        this.tabPage1 = new System.Windows.Forms.TabPage();
        this.richTextBox2 = new System.Windows.Forms.RichTextBox();
        this.tabPage2 = new System.Windows.Forms.TabPage();
        this.richTextBox1 = new System.Windows.Forms.RichTextBox();
        this.dataGridViewTypes = new System.Windows.Forms.DataGridView();
        this.tabControl1.SuspendLayout();
        this.tabPage1.SuspendLayout();
        this.tabPage2.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTypes)).BeginInit();
        this.SuspendLayout();
        // 
        // tabControl1
        // 
        this.tabControl1.Controls.Add(this.tabPage1);
        this.tabControl1.Controls.Add(this.tabPage2);
        this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tabControl1.Location = new System.Drawing.Point(0, 0);
        this.tabControl1.Name = "tabControl1";
        this.tabControl1.SelectedIndex = 0;
        this.tabControl1.Size = new System.Drawing.Size(675, 384);
        this.tabControl1.TabIndex = 0;
        // 
        // tabPage1
        // 
        this.tabPage1.Controls.Add(this.richTextBox2);
        this.tabPage1.Location = new System.Drawing.Point(4, 22);
        this.tabPage1.Name = "tabPage1";
        this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
        this.tabPage1.Size = new System.Drawing.Size(667, 358);
        this.tabPage1.TabIndex = 0;
        this.tabPage1.Text = "Характеристики сети";
        this.tabPage1.UseVisualStyleBackColor = true;
        // 
        // richTextBox2
        // 
        this.richTextBox2.Location = new System.Drawing.Point(0, 0);
        this.richTextBox2.Name = "richTextBox2";
        this.richTextBox2.ReadOnly = true;
        this.richTextBox2.Size = new System.Drawing.Size(667, 358);
        this.richTextBox2.TabIndex = 0;
        this.richTextBox2.Text = resources.GetString("richTextBox2.Text");
        // 
        // tabPage2
        // 
        this.tabPage2.Controls.Add(this.richTextBox1);
        this.tabPage2.Controls.Add(this.dataGridViewTypes);
        this.tabPage2.Location = new System.Drawing.Point(4, 22);
        this.tabPage2.Name = "tabPage2";
        this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
        this.tabPage2.Size = new System.Drawing.Size(667, 358);
        this.tabPage2.TabIndex = 1;
        this.tabPage2.Text = "Типы сегментов";
        this.tabPage2.UseVisualStyleBackColor = true;
        // 
        // richTextBox1
        // 
        this.richTextBox1.Location = new System.Drawing.Point(0, 0);
        this.richTextBox1.Name = "richTextBox1";
        this.richTextBox1.ReadOnly = true;
        this.richTextBox1.Size = new System.Drawing.Size(667, 102);
        this.richTextBox1.TabIndex = 1;
        this.richTextBox1.Text = resources.GetString("richTextBox1.Text");
        // 
        // dataGridViewTypes
        // 
        this.dataGridViewTypes.AllowUserToAddRows = false;
        this.dataGridViewTypes.AllowUserToDeleteRows = false;
        this.dataGridViewTypes.AllowUserToResizeColumns = false;
        this.dataGridViewTypes.AllowUserToResizeRows = false;
        this.dataGridViewTypes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dataGridViewTypes.BackgroundColor = System.Drawing.SystemColors.Window;
        this.dataGridViewTypes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dataGridViewTypes.Location = new System.Drawing.Point(0, 108);
        this.dataGridViewTypes.Name = "dataGridViewTypes";
        this.dataGridViewTypes.RowHeadersVisible = false;
        this.dataGridViewTypes.Size = new System.Drawing.Size(667, 250);
        this.dataGridViewTypes.TabIndex = 0;
        // 
        // HelpForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(675, 384);
        this.Controls.Add(this.tabControl1);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.Name = "HelpForm";
        this.ShowIcon = false;
        this.Text = "Помощь";
        this.tabControl1.ResumeLayout(false);
        this.tabPage1.ResumeLayout(false);
        this.tabPage2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTypes)).EndInit();
        this.ResumeLayout(false);
    }

    private System.Windows.Forms.RichTextBox richTextBox2;

    private System.Windows.Forms.RichTextBox richTextBox1;

    private System.Windows.Forms.DataGridView dataGridViewTypes;

    private System.Windows.Forms.TabControl tabControl1;
    private System.Windows.Forms.TabPage tabPage1;
    private System.Windows.Forms.TabPage tabPage2;

    #endregion
}