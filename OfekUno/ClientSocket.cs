using System;
using System.IO;
using System.Net.Sockets;
using System.Windows.Forms;

namespace OfekUno
{
    public static class ClientSocket
    {
        public static TcpClient Client;
        public static StreamReader Reader;
        public static StreamWriter Writer;

        public static void Connect(string ip)
        {
            if (Client != null && Client.Connected) return;

            try
            {
                Client = new TcpClient(ip, 8888);
                NetworkStream stream = Client.GetStream();

                Reader = new StreamReader(stream);
                Writer = new StreamWriter(stream) { AutoFlush = true };
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection failed: " + ex.Message);
            }
        }

        public static void Send(string message)
        {
            if (Writer != null)
            {
                Writer.WriteLine(message);
            }
        }
    }
}