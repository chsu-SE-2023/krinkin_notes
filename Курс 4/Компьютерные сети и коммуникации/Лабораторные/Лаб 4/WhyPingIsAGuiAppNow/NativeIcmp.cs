using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace WhyPingIsAGuiAppNow
{
	public static class NativeIcmp
	{
		[StructLayout(LayoutKind.Sequential)]
		public struct IcmpEchoReply
		{
			public uint Address;
			public uint Status;
			public uint RoundTripTime;
			public ushort DataSize;
			public ushort Reserved;
			public IntPtr DataPointer;
			public IcmpOptions Options;
		}

		[StructLayout(LayoutKind.Sequential)]
		public struct IcmpOptions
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
