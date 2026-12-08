using System;
using System.Net;
using System.Net.NetworkInformation;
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
		IntPtr currentDescriptor;
        bool hangRequested = false;

		public Form1()
		{
			InitializeComponent();
			currentDescriptor = IcmpCreateFile();
		}

		~Form1()
		{
			IcmpCloseHandle(currentDescriptor);
		}

		private void doPing(uint ip, byte[] payload, byte[] replyBuffer)
		{
            uint count = IcmpSendEcho(
                currentDescriptor,
                ip,
                payload,
                (ushort)payload.Length,
                IntPtr.Zero,
                replyBuffer,
                (uint)replyBuffer.Length,
                (uint)numericUpDownTimeout.Value
            );
            var reply = Marshal.PtrToStructure<ICMP_ECHO_REPLY>(Marshal.UnsafeAddrOfPinnedArrayElement(replyBuffer, 0));
            StringBuilder sb = new();
            if (reply.Status == 0)
            {
                sb.Append($"Ответ: RTT={reply.RoundTripTime}мс, ");
                sb.Append($"Размер={reply.DataSize}, ");
                sb.Append($"TTL={reply.Options.Ttl}, ");
                sb.Append($"Статус={IcmpStatus[reply.Status]}\r\n");
            }
            else
            {
                sb.Append($"Ответ: Статус={IcmpStatus[reply.Status]}\r\n");
            }

            textBoxStatus.Invoke(() => {
                textBoxStatus.Text += sb.ToString();
                textBoxStatus.Update();
            });
        }

		private void pingButton_Click(object sender, EventArgs e)
		{
			pingButton.Enabled = false;
            buttonCancel.Enabled = true;
            hangRequested = false;
            byte[] payload = new byte[(short)requestSizeBox.Value];
			new Random().NextBytes(payload);
			uint ip = BitConverter.ToUInt32(IPAddress.Parse(textBoxAddress.Text).GetAddressBytes(), 0);
			int replyStructSize = Marshal.SizeOf<ICMP_ECHO_REPLY>();
			byte[] replyBuffer = new byte[replyStructSize + payload.Length + 8];

			if (checkBoxUntilEnd.Checked)
			{
                Task task = new Task(() => {
                    while (!hangRequested)
                    {
                        doPing(ip, payload, replyBuffer);
                        Thread.Sleep(1000);
                    }
                    pingButton.Invoke(() => { pingButton.Enabled = true; });
                    buttonCancel.Invoke(() => { buttonCancel.Enabled = false; });
                });
                task.Start();
			}
			else
			{
                Task task = new Task(() => {
                    for (int i = 0; i < requestsCountBox.Value; i++)
                    {
                        if (hangRequested) break;
                        doPing(ip, payload, replyBuffer);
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
            hangRequested = true;
            IcmpCloseHandle(currentDescriptor);
		}

        private void checkBoxUntilEnd_CheckedChanged(object sender, EventArgs e)
        {
			if (checkBoxUntilEnd.Checked)
				requestsCountBox.Enabled = false;
			else
                requestsCountBox.Enabled = true;
        }
    }
}
