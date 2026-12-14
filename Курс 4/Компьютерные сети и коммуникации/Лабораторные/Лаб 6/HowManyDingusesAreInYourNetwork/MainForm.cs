using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace HowManyDingusesAreInYourNetwork
{
	public partial class MainForm : Form
	{
		private readonly NetworkModel _model;
		private readonly HelpForm _helpForm;

		public MainForm()
		{
			InitializeComponent();
			_helpForm = new HelpForm();
			_model = new NetworkModel();
			comboBoxType.Items.AddRange(SegmentTypes.GetNames());
		}

		private void UpdateUi()
		{
			var table = _model.GetAsTable();
			dataGridViewNet.Columns.Clear();
			dataGridViewNet.DataSource = table;
			
			// Обновление статуса
			var status = _model.GetStatus();
			textBoxPdv.Text = $@"{status.Pdv:F3} bt";
			textBoxPvv.Text = $@"{status.Pvv:F3} bt";
			textBoxStatus.Text = status.Message;
			ledStatus.BackColor = status.Color;
		}

		private void buttonAdd_Click(object sender, EventArgs e)
		{
			var segment = new NetSegment
			{
				SegmentType = SegmentTypes.GetByName((string)comboBoxType.SelectedItem),
				Lenght = (float)numericUpDownLenght.Value
			};
			_model.AddSegment(segment);
			UpdateUi();
		}

		private void buttonRemove_Click(object sender, EventArgs e)
		{
			var dialogResult = MessageBox.Show(@"Вы действительно хотите удалить выделенные сегменты?", @"Подтверждение", MessageBoxButtons.YesNo,  MessageBoxIcon.Question);
			if (dialogResult == DialogResult.No) return;
			List<int> selected = [];
			for (var i = 0; i < dataGridViewNet.SelectedCells.Count; i++)
				selected.Add(dataGridViewNet.SelectedCells[i].RowIndex);
			_model.RemoveSegments([.. selected]);
			UpdateUi();
		}
		
		private void comboBoxType_SelectedIndexChanged(object sender, EventArgs e)
		{
			buttonAdd.Enabled = comboBoxType.SelectedIndex != -1;
		}
		
		#region Перемещение строк
		private int _dragRowIndex = -1;
		private void dataGridViewNet_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button != MouseButtons.Left) return;
			var hit = dataGridViewNet.HitTest(e.X, e.Y);
			if (hit.RowIndex < 0) return;
			_dragRowIndex = hit.RowIndex;
			dataGridViewNet.DoDragDrop(dataGridViewNet.Rows[_dragRowIndex], DragDropEffects.Move);
		}

		private void dataGridViewNet_DragOver(object sender, DragEventArgs e)
		{
			e.Effect = DragDropEffects.Move;
		}

		private void dataGridViewNet_DragDrop(object sender, DragEventArgs e)
		{
			var clientPoint = dataGridViewNet.PointToClient(new Point(e.X, e.Y));
			var targetIndex = dataGridViewNet.HitTest(clientPoint.X, clientPoint.Y).RowIndex;

			if (_dragRowIndex < 0 || targetIndex < 0 || _dragRowIndex == targetIndex) return;
			_model.EditSegment(_dragRowIndex, targetIndex);
			UpdateUi();
		}
		#endregion

		private void buttonHelp_Click(object sender, EventArgs e)
		{
			_helpForm.Show();
		}
	}
}
