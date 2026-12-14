using System.Collections.Generic;
using System.Linq;

namespace HowManyDingusesAreInYourNetwork;

public struct NodePdv(float start, float transit, float end)
{
	public float Start = start;
	public float Transit = transit;
	public float End = end;
}

public struct NodePvv(float emit, float transit)
{
	public readonly float Emit = emit;
	public readonly float Transit = transit;
}

public struct SegmentType(string name, float maxLenght, NodePdv nodePdv, float cablePdv, NodePvv nodePvv)
{
	public readonly string Name = name;
	public readonly float MaxLenght = maxLenght;
	public readonly NodePdv NodePdv = nodePdv;
	public readonly float CablePdv = cablePdv;
	public readonly NodePvv NodePvv = nodePvv;
}

public static class SegmentTypes
{
	public static readonly SegmentType[] Items = [
		new("AUI", 50, new NodePdv(0, 0, 0), 0.1026F, new NodePvv(0, 0)),
		new("FOIRL", 1000, new NodePdv(7.75F, 29.0F, 152.0F), 0.1000F, new NodePvv(10.5F, 8.0F)),
		new("1BASE5", 250, new NodePdv(0, 0, 0), 0.0113F, new NodePvv(0, 0)),
		new("10BROAD36", 1800, new NodePdv(0, 0, 0), 0.0866F, new NodePvv(0, 0)),
		new("10BASE5", 500, new NodePdv(11.75F, 46.5F, 169.5F), 0.0866F, new NodePvv(16.0F, 11.0F)),
		new("10BASE2", 185, new NodePdv(11.75F, 46.5F, 169.5F), 0.1026F, new NodePvv(16.0F, 11.0F)),
		new("10BASE-T", 100, new NodePdv(15.25F, 42.0F, 165.0F), 0.1130F, new NodePvv(10.5F, 8.0F)),
		new("10BASE-FL", 2000, new NodePdv(12.25F, 33.5F, 156.5F), 0.1000F, new NodePvv(10.5F, 8.0F)),
		new("10BASE-FB", 2000, new NodePdv(0, 24.0F, 0), 0.1000F, new NodePvv(0, 2.0F)),
		new("10BASE-FP", 1000, new NodePdv(11.25F, 61.0F, 183.5F), 0.1000F, new NodePvv(11.0F, 8.0F)),
		new("10BASE-T1L", 1000, new NodePdv(0, 0, 0), 0.1000F, new NodePvv(0, 0)),
		new("10BASE-T1S", 25, new NodePdv(0, 0, 0), 0.1000F, new NodePvv(0, 0))
	];

	public static string[] GetNames()
	{
		return [.. Items.Select(x => x.Name)];
	}

	public static SegmentType GetByName(string name)
	{
		return Items.First(x => x.Name == name);
	}
}
