namespace WhyPingIsAGuiAppNow
{
	partial class Form1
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
            this.requestsCountBox = new System.Windows.Forms.NumericUpDown();
            this.requestSizeBox = new System.Windows.Forms.NumericUpDown();
            this.pingButton = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textBoxStatus = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textBoxAddress = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.numericUpDownTTL = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.checkBoxUntilEnd = new System.Windows.Forms.CheckBox();
            this.numericUpDownTimeout = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.requestsCountBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.requestSizeBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownTTL)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownTimeout)).BeginInit();
            this.SuspendLayout();
            // 
            // requestsCountBox
            // 
            this.requestsCountBox.Location = new System.Drawing.Point(12, 55);
            this.requestsCountBox.Name = "requestsCountBox";
            this.requestsCountBox.Size = new System.Drawing.Size(81, 20);
            this.requestsCountBox.TabIndex = 0;
            this.requestsCountBox.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            // 
            // requestSizeBox
            // 
            this.requestSizeBox.Location = new System.Drawing.Point(12, 81);
            this.requestSizeBox.Maximum = new decimal(new int[] {
            65500,
            0,
            0,
            0});
            this.requestSizeBox.Name = "requestSizeBox";
            this.requestSizeBox.Size = new System.Drawing.Size(81, 20);
            this.requestSizeBox.TabIndex = 1;
            this.requestSizeBox.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // pingButton
            // 
            this.pingButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.pingButton.Location = new System.Drawing.Point(263, 352);
            this.pingButton.Name = "pingButton";
            this.pingButton.Size = new System.Drawing.Size(83, 23);
            this.pingButton.TabIndex = 2;
            this.pingButton.Text = "Тестировать";
            this.pingButton.UseVisualStyleBackColor = true;
            this.pingButton.Click += new System.EventHandler(this.pingButton_Click);
            // 
            // buttonCancel
            // 
            this.buttonCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonCancel.Enabled = false;
            this.buttonCancel.Location = new System.Drawing.Point(182, 352);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(75, 23);
            this.buttonCancel.TabIndex = 3;
            this.buttonCancel.Text = "Отмена";
            this.buttonCancel.UseVisualStyleBackColor = true;
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(100, 57);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(117, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Количество запросов";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(100, 83);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Размер запросов";
            // 
            // textBoxStatus
            // 
            this.textBoxStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxStatus.BackColor = System.Drawing.SystemColors.Window;
            this.textBoxStatus.Font = new System.Drawing.Font("Consolas", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxStatus.Location = new System.Drawing.Point(12, 173);
            this.textBoxStatus.Multiline = true;
            this.textBoxStatus.Name = "textBoxStatus";
            this.textBoxStatus.ReadOnly = true;
            this.textBoxStatus.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxStatus.Size = new System.Drawing.Size(333, 173);
            this.textBoxStatus.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 157);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(41, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Статус";
            // 
            // textBoxAddress
            // 
            this.textBoxAddress.Location = new System.Drawing.Point(12, 29);
            this.textBoxAddress.Name = "textBoxAddress";
            this.textBoxAddress.Size = new System.Drawing.Size(205, 20);
            this.textBoxAddress.TabIndex = 8;
            this.textBoxAddress.Text = "8.8.8.8";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 10);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(38, 13);
            this.label4.TabIndex = 9;
            this.label4.Text = "Адрес";
            // 
            // numericUpDownTTL
            // 
            this.numericUpDownTTL.Location = new System.Drawing.Point(12, 134);
            this.numericUpDownTTL.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numericUpDownTTL.Name = "numericUpDownTTL";
            this.numericUpDownTTL.Size = new System.Drawing.Size(81, 20);
            this.numericUpDownTTL.TabIndex = 10;
            this.numericUpDownTTL.Value = new decimal(new int[] {
            128,
            0,
            0,
            0});
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(100, 136);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(27, 13);
            this.label5.TabIndex = 11;
            this.label5.Text = "TTL";
            // 
            // checkBoxUntilEnd
            // 
            this.checkBoxUntilEnd.AutoSize = true;
            this.checkBoxUntilEnd.Location = new System.Drawing.Point(223, 56);
            this.checkBoxUntilEnd.Name = "checkBoxUntilEnd";
            this.checkBoxUntilEnd.Size = new System.Drawing.Size(113, 17);
            this.checkBoxUntilEnd.TabIndex = 12;
            this.checkBoxUntilEnd.Text = "До прекращения";
            this.checkBoxUntilEnd.UseVisualStyleBackColor = true;
            this.checkBoxUntilEnd.CheckedChanged += new System.EventHandler(this.checkBoxUntilEnd_CheckedChanged);
            // 
            // numericUpDownTimeout
            // 
            this.numericUpDownTimeout.Location = new System.Drawing.Point(12, 108);
            this.numericUpDownTimeout.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.numericUpDownTimeout.Name = "numericUpDownTimeout";
            this.numericUpDownTimeout.Size = new System.Drawing.Size(81, 20);
            this.numericUpDownTimeout.TabIndex = 13;
            this.numericUpDownTimeout.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(100, 110);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(50, 13);
            this.label6.TabIndex = 14;
            this.label6.Text = "Таймаут";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(358, 387);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.numericUpDownTimeout);
            this.Controls.Add(this.checkBoxUntilEnd);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.numericUpDownTTL);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.textBoxAddress);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textBoxStatus);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.pingButton);
            this.Controls.Add(this.requestSizeBox);
            this.Controls.Add(this.requestsCountBox);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.requestsCountBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.requestSizeBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownTTL)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownTimeout)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.NumericUpDown requestsCountBox;
		private System.Windows.Forms.NumericUpDown requestSizeBox;
		private System.Windows.Forms.Button pingButton;
		private System.Windows.Forms.Button buttonCancel;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.TextBox textBoxStatus;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.TextBox textBoxAddress;
		private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown numericUpDownTTL;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.CheckBox checkBoxUntilEnd;
        private System.Windows.Forms.NumericUpDown numericUpDownTimeout;
        private System.Windows.Forms.Label label6;
    }
}

