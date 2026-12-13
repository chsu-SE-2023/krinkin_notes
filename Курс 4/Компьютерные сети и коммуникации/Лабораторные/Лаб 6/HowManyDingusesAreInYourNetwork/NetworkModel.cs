using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace HowManyDingusesAreInYourNetwork
{
	public class NetworkModel
	{
		private readonly List<NetSegment> _segments = [];

		public DataTable GetAsTable()
		{
			var table = new DataTable();
			table.Columns.Add(new DataColumn("Положение"));
			table.Columns.Add(new DataColumn("Тип"));
			table.Columns.Add(new DataColumn("Длина"));

			for (var i = 0; i < _segments.Count; i++) {
				string position;
				if (i == 0) position = "Начальный";
				else if (i == _segments.Count - 1) position = "Конечный";
				else position = "Промежуточный";
				table.Rows.Add([position, _segments[i].SegmentType, _segments[i].Lenght]);
			}

			return table;
		}

		public int AddSegment(NetSegment segment)
		{
			_segments.Add(segment);
			return _segments.IndexOf(segment);
		}

		public void EditSegment(int id, int newId, NetSegment segment)
		{
			(_segments[newId], _segments[id]) = (_segments[id], _segments[newId]);
			_segments[newId] = segment;
		}

		public void RemoveSegment(int id)
		{
			_segments.RemoveAt(id);
		}
	}
}
