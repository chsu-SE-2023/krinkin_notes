using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;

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
			table.Columns.Add(new DataColumn("Длина (м)"));

			for (var i = 0; i < _segments.Count; i++) {
				string position;
				if (i == 0) position = "Начальный";
				else if (i == _segments.Count - 1) position = "Конечный";
				else position = "Промежуточный";
				table.Rows.Add([position, _segments[i].SegmentType.Name, _segments[i].Lenght]);
			}

			return table;
		}

		public int AddSegment(NetSegment segment)
		{
			_segments.Add(segment);
			return _segments.IndexOf(segment);
		}

		public void EditSegment(int id, int newId, NetSegment segment = null)
		{
			(_segments[newId], _segments[id]) = (_segments[id], _segments[newId]);
			if (segment != null) _segments[newId] = segment;
		}

		public void RemoveSegments(int[] ids)
		{
			foreach (var id in ids)
				_segments.RemoveAt(id);
		}

		private float GetPdv()
		{
			float value = 0;
			for (var i = 0; i < _segments.Count; i++)
			{
				if (i == 0) value += _segments[i].SegmentType.NodePdv.Start;
				else if (i == _segments.Count - 1) value += _segments[i].SegmentType.NodePdv.End;
				else value += _segments[i].SegmentType.NodePdv.Transit;
				
				value += _segments[i].SegmentType.CablePdv * _segments[i].Lenght;
				
				if (_segments[i].SegmentType.Name == "AUI" && _segments[i].Lenght > 2)
					value += (_segments[i].Lenght - 2) * 0.1026F;
			}
			return value;
		}

		private float GetPvv()
		{
			float value = 0;
			for (var i = 0; i < _segments.Count; i++)
			{
				if (i == 0) value += _segments[i].SegmentType.NodePvv.Emit;
				else if (i == _segments.Count - 1) continue;
				else value += _segments[i].SegmentType.NodePvv.Transit;
			}
			return value;
		}

		public NetworkModelStatus GetStatus()
		{
			if (_segments.Count == 0) return new NetworkModelStatus("Нет сети", Color.Gray, 0, 0);
			if (_segments.Count < 2) return new NetworkModelStatus("Неполная сеть", Color.Red, 0, 0);
			
			var tooTall = _segments.FirstOrDefault(x => x.Lenght > x.SegmentType.MaxLenght);
			if (tooTall != null) return new NetworkModelStatus($"Превышена длина одного из {tooTall.SegmentType.Name} сегментов", Color.Red, 0, 0);
			
			var pdv = GetPdv();
			var pvv = GetPvv();
			if (pdv is > 450 and < 572 || pvv is > 30 and < 47) return new NetworkModelStatus("Неоптимальная сеть", Color.Yellow, pdv, pvv);
			if (pdv is >= 572 and <= 575 || pvv is >= 47 and <= 49) return new NetworkModelStatus("Нестабильная сеть", Color.DarkOrange, pdv, pvv);
			if (pdv > 575) return new NetworkModelStatus("Превышен допустимый PDV", Color.Red, pdv, pvv);
			if (pvv > 49) return new NetworkModelStatus("Превышен допустимый PVV", Color.Red, pdv, pvv);
			return new NetworkModelStatus("Стабильная сеть", Color.Lime, pdv, pvv);
		}
	}
	
	public struct NetworkModelStatus(string message, Color color, float pdv, float pvv)
	{
		public readonly string Message = message;
		public readonly Color Color = color;
		public readonly float Pdv = pdv;
		public readonly float Pvv = pvv;
	}
}
