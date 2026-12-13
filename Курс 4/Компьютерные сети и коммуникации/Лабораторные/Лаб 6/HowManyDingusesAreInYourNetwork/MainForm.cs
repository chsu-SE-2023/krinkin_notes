using System;
using System.Drawing;
using System.Windows.Forms;

namespace HowManyDingusesAreInYourNetwork
{
	public partial class MainForm : Form
	{
		private readonly NetworkModel _model;

		public MainForm()
		{
			InitializeComponent();
			_model = new NetworkModel();
		}

		private void UpdateTable()
		{
			var table = _model.GetAsTable();
			dataGridViewNet.DataSource = table;
		}
		
		private void buttonAdd_Click(object sender, EventArgs e)
		{
			var segment = new NetSegment
			{
				SegmentType = SegmentType.Type10Base5,
				Lenght = 10
			};
			_model.AddSegment(segment);
			UpdateTable();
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
			var rowToMove = dataGridViewNet.Rows[_dragRowIndex];
			dataGridViewNet.Rows.RemoveAt(_dragRowIndex);
			dataGridViewNet.Rows.Insert(targetIndex, rowToMove);
		}
	}
	#endregion
}
