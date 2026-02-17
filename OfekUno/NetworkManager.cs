using System;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using System.Windows.Forms;

public static class NetworkManager
{
    public static TcpClient Client { get; set; }
    public static StreamReader Reader { get; set; }
    public static StreamWriter Writer { get; set; }

    // Check if we are the host (Server) or just a client
    public static bool IsHost { get; set; } = false;

    // Connect to a server
    public static void ConnectToServer(string ipAddress)
    {
        try
        {
            Client = new TcpClient(ipAddress, 8888); // Port 8888
            NetworkStream stream = Client.GetStream();
            Reader = new StreamReader(stream);
            Writer = new StreamWriter(stream) { AutoFlush = true };
        }
        catch (Exception ex)
        {
            MessageBox.Show("Connection failed: " + ex.Message);
        }
    }

    // Send a message to the other computer
    public static void Send(string message)
    {
        if (Writer != null)
        {
            Writer.WriteLine(message);
        }
    }
}