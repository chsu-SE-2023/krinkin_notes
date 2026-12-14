namespace HowManyDingusesAreInYourNetwork
{
	partial class MainForm
	{
		/// <summary>
		/// Обязательная переменная конструктора.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Освободить все используемые ресурсы.
		/// </summary>
		/// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Код, автоматически созданный конструктором форм Windows

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.dataGridViewNet = new System.Windows.Forms.DataGridView();
			this.comboBoxType = new System.Windows.Forms.ComboBox();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.numericUpDownLenght = new System.Windows.Forms.NumericUpDown();
			this.label3 = new System.Windows.Forms.Label();
			this.buttonAdd = new System.Windows.Forms.Button();
			this.printDocument1 = new System.Drawing.Printing.PrintDocument();
			this.panel1 = new System.Windows.Forms.Panel();
			this.buttonRemove = new System.Windows.Forms.Button();
			this.panel3 = new System.Windows.Forms.Panel();
			this.label10 = new System.Windows.Forms.Label();
			this.label9 = new System.Windows.Forms.Label();
			this.textBoxPvv = new System.Windows.Forms.TextBox();
			this.textBoxPdv = new System.Windows.Forms.TextBox();
			this.label8 = new System.Windows.Forms.Label();
			this.ledStatus = new System.Windows.Forms.TextBox();
			this.textBoxStatus = new System.Windows.Forms.TextBox();
			this.panel2 = new System.Windows.Forms.Panel();
			this.buttonHelp = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)(this.dataGridViewNet)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.numericUpDownLenght)).BeginInit();
			this.panel1.SuspendLayout();
			this.panel3.SuspendLayout();
			this.panel2.SuspendLayout();
			this.SuspendLayout();
			// 
			// dataGridViewNet
			// 
			this.dataGridViewNet.AllowDrop = true;
			this.dataGridViewNet.AllowUserToAddRows = false;
			this.dataGridViewNet.AllowUserToDeleteRows = false;
			this.dataGridViewNet.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
			this.dataGridViewNet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dataGridViewNet.BackgroundColor = System.Drawing.SystemColors.Window;
			this.dataGridViewNet.Location = new System.Drawing.Point(256, 3);
			this.dataGridViewNet.Name = "dataGridViewNet";
			this.dataGridViewNet.RowHeadersVisible = false;
			this.dataGridViewNet.Size = new System.Drawing.Size(303, 200);
			this.dataGridViewNet.TabIndex = 0;
			this.dataGridViewNet.DragDrop += new System.Windows.Forms.DragEventHandler(this.dataGridViewNet_DragDrop);
			this.dataGridViewNet.DragOver += new System.Windows.Forms.DragEventHandler(this.dataGridViewNet_DragOver);
			this.dataGridViewNet.MouseDown += new System.Windows.Forms.MouseEventHandler(this.dataGridViewNet_MouseDown);
			// 
			// comboBoxType
			// 
			this.comboBoxType.FormattingEnabled = true;
			this.comboBoxType.Location = new System.Drawing.Point(6, 28);
			this.comboBoxType.Name = "comboBoxType";
			this.comboBoxType.Size = new System.Drawing.Size(122, 21);
			this.comboBoxType.TabIndex = 1;
			this.comboBoxType.SelectedIndexChanged += new System.EventHandler(this.comboBoxType_SelectedIndexChanged);
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(134, 31);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(77, 13);
			this.label1.TabIndex = 2;
			this.label1.Text = "Тип сегмента";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(4, 8);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(160, 13);
			this.label2.TabIndex = 3;
			this.label2.Text = "Управление сегментами сети";
			// 
			// numericUpDownLenght
			// 
			this.numericUpDownLenght.DecimalPlaces = 2;
			this.numericUpDownLenght.Location = new System.Drawing.Point(6, 55);
			this.numericUpDownLenght.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
			this.numericUpDownLenght.Name = "numericUpDownLenght";
			this.numericUpDownLenght.Size = new System.Drawing.Size(120, 20);
			this.numericUpDownLenght.TabIndex = 4;
			this.numericUpDownLenght.Value = new decimal(new int[] { 100, 0, 0, 0 });
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Location = new System.Drawing.Point(134, 56);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(108, 13);
			this.label3.TabIndex = 5;
			this.label3.Text = "Длина сегмента (м)";
			// 
			// buttonAdd
			// 
			this.buttonAdd.Enabled = false;
			this.buttonAdd.Location = new System.Drawing.Point(6, 81);
			this.buttonAdd.Name = "buttonAdd";
			this.buttonAdd.Size = new System.Drawing.Size(75, 23);
			this.buttonAdd.TabIndex = 6;
			this.buttonAdd.Text = "Добавить";
			this.buttonAdd.UseVisualStyleBackColor = true;
			this.buttonAdd.Click += new System.EventHandler(this.buttonAdd_Click);
			// 
			// panel1
			// 
			this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel1.Controls.Add(this.buttonRemove);
			this.panel1.Controls.Add(this.label2);
			this.panel1.Controls.Add(this.buttonAdd);
			this.panel1.Controls.Add(this.label3);
			this.panel1.Controls.Add(this.comboBoxType);
			this.panel1.Controls.Add(this.label1);
			this.panel1.Controls.Add(this.numericUpDownLenght);
			this.panel1.Location = new System.Drawing.Point(2, 3);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(251, 113);
			this.panel1.TabIndex = 7;
			// 
			// buttonRemove
			// 
			this.buttonRemove.Location = new System.Drawing.Point(86, 82);
			this.buttonRemove.Margin = new System.Windows.Forms.Padding(2);
			this.buttonRemove.Name = "buttonRemove";
			this.buttonRemove.Size = new System.Drawing.Size(74, 21);
			this.buttonRemove.TabIndex = 7;
			this.buttonRemove.Text = "Удалить";
			this.buttonRemove.UseVisualStyleBackColor = true;
			this.buttonRemove.Click += new System.EventHandler(this.buttonRemove_Click);
			// 
			// panel3
			// 
			this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel3.Controls.Add(this.label10);
			this.panel3.Controls.Add(this.label9);
			this.panel3.Controls.Add(this.textBoxPvv);
			this.panel3.Controls.Add(this.textBoxPdv);
			this.panel3.Controls.Add(this.label8);
			this.panel3.Location = new System.Drawing.Point(2, 114);
			this.panel3.Name = "panel3";
			this.panel3.Size = new System.Drawing.Size(251, 89);
			this.panel3.TabIndex = 9;
			// 
			// label10
			// 
			this.label10.AutoSize = true;
			this.label10.Location = new System.Drawing.Point(115, 63);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(28, 13);
			this.label10.TabIndex = 4;
			this.label10.Text = "PVV";
			// 
			// label9
			// 
			this.label9.AutoSize = true;
			this.label9.Location = new System.Drawing.Point(115, 32);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(29, 13);
			this.label9.TabIndex = 3;
			this.label9.Text = "PDV";
			// 
			// textBoxPvv
			// 
			this.textBoxPvv.Location = new System.Drawing.Point(6, 60);
			this.textBoxPvv.Name = "textBoxPvv";
			this.textBoxPvv.ReadOnly = true;
			this.textBoxPvv.Size = new System.Drawing.Size(103, 20);
			this.textBoxPvv.TabIndex = 2;
			this.textBoxPvv.Text = "0.000 bt";
			// 
			// textBoxPdv
			// 
			this.textBoxPdv.Location = new System.Drawing.Point(6, 29);
			this.textBoxPdv.Name = "textBoxPdv";
			this.textBoxPdv.ReadOnly = true;
			this.textBoxPdv.Size = new System.Drawing.Size(103, 20);
			this.textBoxPdv.TabIndex = 1;
			this.textBoxPdv.Text = "0.000 bt";
			// 
			// label8
			// 
			this.label8.AutoSize = true;
			this.label8.Location = new System.Drawing.Point(6, 7);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(116, 13);
			this.label8.TabIndex = 0;
			this.label8.Text = "Характеристики сети";
			// 
			// ledStatus
			// 
			this.ledStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
			this.ledStatus.BackColor = System.Drawing.Color.Yellow;
			this.ledStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.ledStatus.Location = new System.Drawing.Point(2, 0);
			this.ledStatus.Name = "ledStatus";
			this.ledStatus.ReadOnly = true;
			this.ledStatus.Size = new System.Drawing.Size(20, 20);
			this.ledStatus.TabIndex = 7;
			// 
			// textBoxStatus
			// 
			this.textBoxStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
			this.textBoxStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBoxStatus.Location = new System.Drawing.Point(25, 0);
			this.textBoxStatus.Name = "textBoxStatus";
			this.textBoxStatus.ReadOnly = true;
			this.textBoxStatus.Size = new System.Drawing.Size(512, 20);
			this.textBoxStatus.TabIndex = 5;
			this.textBoxStatus.Text = "Нет сети";
			// 
			// panel2
			// 
			this.panel2.Controls.Add(this.buttonHelp);
			this.panel2.Controls.Add(this.textBoxStatus);
			this.panel2.Controls.Add(this.ledStatus);
			this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.panel2.Location = new System.Drawing.Point(0, 206);
			this.panel2.Name = "panel2";
			this.panel2.Size = new System.Drawing.Size(562, 20);
			this.panel2.TabIndex = 10;
			// 
			// buttonHelp
			// 
			this.buttonHelp.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.buttonHelp.Location = new System.Drawing.Point(539, 0);
			this.buttonHelp.Name = "buttonHelp";
			this.buttonHelp.Size = new System.Drawing.Size(20, 20);
			this.buttonHelp.TabIndex = 8;
			this.buttonHelp.Text = "?";
			this.buttonHelp.UseVisualStyleBackColor = true;
			this.buttonHelp.Click += new System.EventHandler(this.buttonHelp_Click);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(562, 228);
			this.Controls.Add(this.panel2);
			this.Controls.Add(this.panel3);
			this.Controls.Add(this.dataGridViewNet);
			this.Controls.Add(this.panel1);
			this.MaximumSize = new System.Drawing.Size(999999, 999999);
			this.MinimumSize = new System.Drawing.Size(578, 267);
			this.Name = "MainForm";
			this.Padding = new System.Windows.Forms.Padding(0, 0, 0, 2);
			this.Text = "How many dinguses are in your network?";
			((System.ComponentModel.ISupportInitialize)(this.dataGridViewNet)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.numericUpDownLenght)).EndInit();
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			this.panel3.ResumeLayout(false);
			this.panel3.PerformLayout();
			this.panel2.ResumeLayout(false);
			this.panel2.PerformLayout();
			this.ResumeLayout(false);
		}

		private System.Windows.Forms.Button buttonHelp;

		private System.Windows.Forms.Panel panel2;

		private System.Windows.Forms.TextBox ledStatus;

		private System.Windows.Forms.Button buttonRemove;

		#endregion

		private System.Windows.Forms.DataGridView dataGridViewNet;
		private System.Windows.Forms.ComboBox comboBoxType;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.NumericUpDown numericUpDownLenght;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Button buttonAdd;
		private System.Drawing.Printing.PrintDocument printDocument1;
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.Panel panel3;
		private System.Windows.Forms.TextBox textBoxPvv;
		private System.Windows.Forms.TextBox textBoxPdv;
		private System.Windows.Forms.Label label8;
		private System.Windows.Forms.TextBox textBoxStatus;
		private System.Windows.Forms.Label label10;
		private System.Windows.Forms.Label label9;
	}
}

