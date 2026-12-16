using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace PlcLedControl
{
    /// <summary>
    /// Sends JSON commands to the PLC over a short-lived TCP connection.
    /// Message format: {"command":"LED","durum":"ON"} or {"command":"LED","durum":"OFF"}.
    /// </summary>
    public static class PlcClient
    {
        public static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(3);

        public static string BuildLedCommand(bool on) =>
            JsonSerializer.Serialize(new { command = "LED", durum = on ? "ON" : "OFF" });

        public static async Task SendAsync(string host, int port, string json, TimeSpan timeout)
        {
            using var cts = new CancellationTokenSource(timeout);
            using var client = new TcpClient();
            try
            {
                await client.ConnectAsync(host, port, cts.Token);
                NetworkStream stream = client.GetStream();
                byte[] data = Encoding.UTF8.GetBytes(json);
                await stream.WriteAsync(data, cts.Token);
                await stream.FlushAsync(cts.Token);
            }
            catch (OperationCanceledException)
            {
                throw new TimeoutException($"No answer from {host}:{port} within {timeout.TotalSeconds:0} s.");
            }
        }
    }
}
