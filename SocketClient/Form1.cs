using System.Net;
using System.Net.Sockets;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SocketClient
{
    public partial class Form1 : Form
    {
        private Socket? _socket;
        public Form1()
        {
            InitializeComponent();
        }

        private async void btnConnect_Click(object sender, EventArgs e)
        {
            // 1. Create
            _socket = new Socket(
                AddressFamily.InterNetwork,
                SocketType.Stream,
                ProtocolType.Tcp);

            try
            {
                // 2. Connect Async
                await _socket.ConnectAsync(IPAddress.Loopback, 9090);

                // 3. Send and Receive
                byte[] buffer = new byte[1024];
                int bytesRead = 0;
                do
                {
                    bytesRead = await _socket.ReceiveAsync(buffer);

                    if (bytesRead == 0)
                        break;

                    string data = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    txtServerMessage.AppendText(data);
                } while (bytesRead > 0);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void btnDisconnect_Click(object sender, EventArgs e)
        {
            try
            {
                // 4. Close
                if (_socket != null && _socket.Connected)
                {
                    _socket.Shutdown(SocketShutdown.Both);
                    _socket.Close();
                    _socket = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            string msg = txtClientMessage.Text;
            byte[] data = Encoding.UTF8.GetBytes(msg);

            if (_socket == null || !_socket.Connected)
                return;
            // 5. Send Async
            await _socket.SendAsync(data);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtServerMessage.Clear();
            txtClientMessage.Clear();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_socket == null || !_socket.Connected)
                return;

            _socket.Shutdown(SocketShutdown.Both);
            _socket.Close();
        }
    }
}
