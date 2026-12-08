using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace WhyPingIsAGuiAppNow
{
	public class IPAddr(byte s_b1, byte s_b2, byte s_b3, byte s_b4)
	{
		public Int32 AsInt32()
		{
			return BitConverter.ToInt32([s_b1, s_b2, s_b3, s_b4], 0);
		}
	}

	public static class NativeIcmp
	{
		[StructLayout(LayoutKind.Sequential)]
		public struct ICMP_ECHO_REPLY
		{
			public uint Address;
			public uint Status;
			public uint RoundTripTime;
			public ushort DataSize;
			public ushort Reserved;
			public IntPtr DataPointer;
			public ICMP_OPTIONS Options;
		}

		[StructLayout(LayoutKind.Sequential)]
		public struct ICMP_OPTIONS
		{
			public byte Ttl;
			public byte Tos;
			public byte Flags;
			public byte OptionsSize;
			public IntPtr OptionsData;
		}

		public static readonly Dictionary<uint, string> IcmpStatus = new()
		{
			{ 0, "Успешно" },
			{ 8, "Не достаточно памяти" },
			{ 50, "Не поддерживается" },
			{ 87, "Невалидный параметр" },
			{ 122, "Недостаточный буфер" },
			{ 997, "Ошибка ввода/вывода " },
			{ 11002, "Сеть назначения не доступна" },
			{ 11003, "Хост назначения не доступен" },
			{ 11005, "Порт назначения не доступен" },
			{ 11009, "Пакет слишком велик" },
			{ 11013, "Закончился TTL пакета" },
			{ 11006, "Недостаточно ресурсов" },
			{ 11008, "Ошибка оборудования" },
			{ 11018, "Недопустимый адрес назначения" },
			{ 11050, "Непредвиденная ошибка" },
			{ 11001, "Буфер ответа слишком мал" },
			{ 11010, "Превышено время ожидания" },
		};

		[DllImport("icmp.dll", SetLastError = true)]
		public static extern IntPtr IcmpCreateFile();

		[DllImport("icmp.dll", SetLastError = true)]
		public static extern uint IcmpSendEcho(
			IntPtr icmpHandle,
			uint destinationAddress,
			byte[] requestData,
			ushort requestSize,
			IntPtr requestOptions,
			byte[] replyBuffer,
			uint replySize,
			uint timeout
		);

		[DllImport("icmp.dll", SetLastError = true)]
		public static extern bool IcmpCloseHandle(IntPtr icmpHandle);
	}
}
