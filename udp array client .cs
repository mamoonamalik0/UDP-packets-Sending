using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
class UDPArraySender
{
    static void Main()
    {
        int[] numbers = { 10, 20, 30, 40, 50, 60, 70, 80, 90, 100 };
        var client = new UdpClient();
        var serverEP = new IPEndPoint(IPAddress.Parse("10.10.20.4"), 9005);
        Console.WriteLine("Sending integer array via UDP...");
        for (int i = 0; i < numbers.Length; i++)
        {
            byte[] packet = new byte[8];
            BitConverter.GetBytes(i).CopyTo(packet, 0);
            BitConverter.GetBytes(numbers[i]).CopyTo(packet, 4);
            client.Send(packet, packet.Length, serverEP);
            Console.WriteLine($"Sent index {i}, value {numbers[i]}");
        }
        byte[] endMessage = Encoding.UTF8.GetBytes("End");
        client.Send(endMessage, endMessage.Length, serverEP);
        Console.WriteLine("Array sent successfully!");
        client.Close();
    }
}

