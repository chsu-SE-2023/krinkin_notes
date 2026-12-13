using System;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

using static WhyPingIsAGuiAppNow.NativeIcmp;

namespace WhyPingIsAGuiAppNow
{
	public partial class Form1 : Form
	{
		private IntPtr _currentDescriptor = IntPtr.Zero;
		private bool _hangRequested;

		public Form1()
		{
			InitializeComponent();
		}

		~Form1()
		{
			IcmpCloseHandle(_currentDescriptor);
		}

		private static void Error(string message)
		{
			MessageBox.Show(message, @"Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
		}

		private void DoPing(uint ip, byte[] payload, byte[] replyBuffer)
		{
			var options = new IcmpOptions
			{
				Ttl = (byte)numericUpDownTTL.Value
			};
			var handle = GCHandle.Alloc(options, GCHandleType.Pinned);
            IcmpSendEcho(
                _currentDescriptor,
                ip,
                payload,
                (ushort)payload.Length,
                handle.AddrOfPinnedObject(),
                replyBuffer,
                (uint)replyBuffer.Length,
                (uint)numericUpDownTimeout.Value
            );
            handle.Free();
            var reply = Marshal.PtrToStructure<IcmpEchoReply>(Marshal.UnsafeAddrOfPinnedArrayElement(replyBuffer, 0));
            StringBuilder sb = new();
            if (reply.Status == 0)
            {
                sb.Append($"Ответ от {new IPAddress(ip)}: RTT={reply.RoundTripTime}мс, ");
                sb.Append($"Размер={reply.DataSize}, ");
                sb.Append($"TTL={reply.Options.Ttl}, ");
                sb.Append($"Статус={IcmpStatus[reply.Status]}\r\n");
            }
            else
            {
                sb.Append($"Ответот {new IPAddress(ip)}: Статус={IcmpStatus[reply.Status]}\r\n");
            }

            textBoxStatus.Invoke(() => {
                textBoxStatus.Text += sb.ToString();
                textBoxStatus.Update();
            });
        }

		private static IPAddress ResolveIp(string ipString)
		{
			if (ipString.Any(char.IsLetter))
			{
				var ips = Dns.GetHostAddresses(ipString);
				return ips.Length > 0 ? ips[0] : null;
			}

			try
			{
				return IPAddress.Parse(ipString);
			}
			catch (FormatException)
			{
				return null;
			}
		}

		private void pingButton_Click(object sender, EventArgs e)
		{
			pingButton.Enabled = false;
            buttonCancel.Enabled = true;
            _hangRequested = false;
            _currentDescriptor = IcmpCreateFile();
            var payload = new byte[(short)requestSizeBox.Value];
			new Random().NextBytes(payload);
			var ip = ResolveIp(textBoxAddress.Text);
			if (ip == null)
			{
				Error("Не удалось распознать IP адрес для " + textBoxAddress.Text);
				return;
			}
			var ipB = BitConverter.ToUInt32(ip.GetAddressBytes(), 0);
			var replyStructSize = Marshal.SizeOf<IcmpEchoReply>();
			var replyBuffer = new byte[replyStructSize + payload.Length + 8];

			if (checkBoxUntilEnd.Checked)
			{
				var task = new Task(() => {
                    while (!_hangRequested)
                    {
                        DoPing(ipB, payload, replyBuffer);
                        Thread.Sleep(1000);
                    }
                    pingButton.Invoke(() => { pingButton.Enabled = true; });
                    buttonCancel.Invoke(() => { buttonCancel.Enabled = false; });
                });
                task.Start();
			}
			else
			{
				var task = new Task(() => {
                    for (var i = 0; i < requestsCountBox.Value; i++)
                    {
                        if (_hangRequested) break;
                        DoPing(ipB, payload, replyBuffer);
                        Thread.Sleep(1000);
                    }
                    pingButton.Invoke(() => { pingButton.Enabled = true; });
                    buttonCancel.Invoke(() => { buttonCancel.Enabled = false; });
                });
                task.Start();
            }
        }

		private void buttonCancel_Click(object sender, EventArgs e)
		{
            _hangRequested = true;
            IcmpCloseHandle(_currentDescriptor);
		}

        private void checkBoxUntilEnd_CheckedChanged(object sender, EventArgs e)
        {
	        requestsCountBox.Enabled = !checkBoxUntilEnd.Checked;
        }
    }
}
