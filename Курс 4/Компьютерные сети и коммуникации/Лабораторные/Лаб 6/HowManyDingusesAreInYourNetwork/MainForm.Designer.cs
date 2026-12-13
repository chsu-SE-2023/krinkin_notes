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
		/// Требуемый метод для поддержки конструктора — не изменяйте 
		/// содержимое этого метода с помощью редактора кода.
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
			this.panel3 = new System.Windows.Forms.Panel();
			this.buttonCalculate = new System.Windows.Forms.Button();
			this.label11 = new System.Windows.Forms.Label();
			this.textBox3 = new System.Windows.Forms.TextBox();
			this.label10 = new System.Windows.Forms.Label();
			this.label9 = new System.Windows.Forms.Label();
			this.textBox2 = new System.Windows.Forms.TextBox();
			this.textBox1 = new System.Windows.Forms.TextBox();
			this.label8 = new System.Windows.Forms.Label();
			this.Position = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Type = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Lenght = new System.Windows.Forms.DataGridViewTextBoxColumn();
			((System.ComponentModel.ISupportInitialize)(this.dataGridViewNet)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.numericUpDownLenght)).BeginInit();
			this.panel1.SuspendLayout();
			this.panel3.SuspendLayout();
			this.SuspendLayout();
			// 
			// dataGridViewNet
			// 
			this.dataGridViewNet.AllowDrop = true;
			this.dataGridViewNet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridViewNet.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Position,
            this.Type,
            this.Lenght});
			this.dataGridViewNet.Location = new System.Drawing.Point(256, 3);
			this.dataGridViewNet.Name = "dataGridViewNet";
			this.dataGridViewNet.RowHeadersVisible = false;
			this.dataGridViewNet.Size = new System.Drawing.Size(302, 259);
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
			this.label2.Size = new System.Drawing.Size(121, 13);
			this.label2.TabIndex = 3;
			this.label2.Text = "Добавление сегмента";
			// 
			// numericUpDownLenght
			// 
			this.numericUpDownLenght.Location = new System.Drawing.Point(6, 55);
			this.numericUpDownLenght.Name = "numericUpDownLenght";
			this.numericUpDownLenght.Size = new System.Drawing.Size(122, 20);
			this.numericUpDownLenght.TabIndex = 4;
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Location = new System.Drawing.Point(134, 57);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(108, 13);
			this.label3.TabIndex = 5;
			this.label3.Text = "Длина сегмента (м)";
			// 
			// buttonAdd
			// 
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
			// panel3
			// 
			this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel3.Controls.Add(this.buttonCalculate);
			this.panel3.Controls.Add(this.label11);
			this.panel3.Controls.Add(this.textBox3);
			this.panel3.Controls.Add(this.label10);
			this.panel3.Controls.Add(this.label9);
			this.panel3.Controls.Add(this.textBox2);
			this.panel3.Controls.Add(this.textBox1);
			this.panel3.Controls.Add(this.label8);
			this.panel3.Location = new System.Drawing.Point(2, 114);
			this.panel3.Name = "panel3";
			this.panel3.Size = new System.Drawing.Size(251, 148);
			this.panel3.TabIndex = 9;
			// 
			// buttonCalculate
			// 
			this.buttonCalculate.Location = new System.Drawing.Point(6, 116);
			this.buttonCalculate.Name = "buttonCalculate";
			this.buttonCalculate.Size = new System.Drawing.Size(75, 23);
			this.buttonCalculate.TabIndex = 7;
			this.buttonCalculate.Text = "Рассчитать";
			this.buttonCalculate.UseVisualStyleBackColor = true;
			// 
			// label11
			// 
			this.label11.AutoSize = true;
			this.label11.Location = new System.Drawing.Point(201, 93);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(41, 13);
			this.label11.TabIndex = 6;
			this.label11.Text = "Статус";
			// 
			// textBox3
			// 
			this.textBox3.Location = new System.Drawing.Point(6, 90);
			this.textBox3.Name = "textBox3";
			this.textBox3.ReadOnly = true;
			this.textBox3.Size = new System.Drawing.Size(192, 20);
			this.textBox3.TabIndex = 5;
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
			// textBox2
			// 
			this.textBox2.Location = new System.Drawing.Point(6, 60);
			this.textBox2.Name = "textBox2";
			this.textBox2.ReadOnly = true;
			this.textBox2.Size = new System.Drawing.Size(103, 20);
			this.textBox2.TabIndex = 2;
			// 
			// textBox1
			// 
			this.textBox1.Location = new System.Drawing.Point(6, 29);
			this.textBox1.Name = "textBox1";
			this.textBox1.ReadOnly = true;
			this.textBox1.Size = new System.Drawing.Size(103, 20);
			this.textBox1.TabIndex = 1;
			// 
			// label8
			// 
			this.label8.AutoSize = true;
			this.label8.Location = new System.Drawing.Point(6, 7);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(48, 13);
			this.label8.TabIndex = 0;
			this.label8.Text = "Рассчёт";
			// 
			// Position
			// 
			this.Position.HeaderText = "Положение";
			this.Position.Name = "Position";
			// 
			// Type
			// 
			this.Type.HeaderText = "Тип сегмента";
			this.Type.Name = "Type";
			// 
			// Lenght
			// 
			this.Lenght.HeaderText = "Длина сегмента";
			this.Lenght.Name = "Lenght";
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(561, 264);
			this.Controls.Add(this.panel3);
			this.Controls.Add(this.dataGridViewNet);
			this.Controls.Add(this.panel1);
			this.Name = "MainForm";
			this.Text = "MainForm";
			((System.ComponentModel.ISupportInitialize)(this.dataGridViewNet)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.numericUpDownLenght)).EndInit();
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			this.panel3.ResumeLayout(false);
			this.panel3.PerformLayout();
			this.ResumeLayout(false);

		}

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
		private System.Windows.Forms.TextBox textBox2;
		private System.Windows.Forms.TextBox textBox1;
		private System.Windows.Forms.Label label8;
		private System.Windows.Forms.Label label11;
		private System.Windows.Forms.TextBox textBox3;
		private System.Windows.Forms.Label label10;
		private System.Windows.Forms.Label label9;
		private System.Windows.Forms.Button buttonCalculate;
		private System.Windows.Forms.DataGridViewTextBoxColumn Position;
		private System.Windows.Forms.DataGridViewTextBoxColumn Type;
		private System.Windows.Forms.DataGridViewTextBoxColumn Lenght;
	}
}

