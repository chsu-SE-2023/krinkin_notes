
namespace HowManyDingusesAreInYourNetwork
{
	public class NetSegment
	{
		public SegmentType SegmentType;
		public float Lenght;

		public object[] ToArray()
		{
			return [SegmentType, Lenght];
		}

		public static NetSegment FromArray(object[] array)
		{
			return new NetSegment()
			{
				SegmentType = (SegmentType)array[0],
				Lenght = (float)array[1]
			};
		}
	}
}
