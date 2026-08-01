using System.Net;
using System.Net.Sockets;

namespace ScreenServer;

public partial class Form1 : Form
{
    private TcpListener? listener;
    private Thread? listenerThread;
    private volatile bool running;

    public Form1()
    {
        InitializeComponent();
    }

    private void btnListen_Click(object? sender, EventArgs e)
    {
        if (running)
        {
            return;
        }

        if (!int.TryParse(txtPort.Text, out int port))
        {
            MessageBox.Show("Невірний номер порту.");
            return;
        }

        running = true;
        btnListen.Enabled = false;
        lblStatus.Text = "Очікування підключення...";

        listenerThread = new Thread(() => ListenLoop(port));
        listenerThread.IsBackground = true;
        listenerThread.Start();
    }

    private void ListenLoop(int port)
    {
        try
        {
            listener = new TcpListener(IPAddress.Any, port);
            listener.Start();

            using var client = listener.AcceptTcpClient();
            SetStatus("Клієнт підключений: " + client.Client.RemoteEndPoint);

            using var stream = client.GetStream();
            using var reader = new BinaryReader(stream);

            while (running)
            {
                int length = reader.ReadInt32();
                byte[] data = reader.ReadBytes(length);
                UpdateImage(data);
            }
        }
        catch (Exception ex)
        {
            SetStatus("З'єднання завершено: " + ex.Message);
        }
        finally
        {
            running = false;
            listener?.Stop();
            Invoke(new Action(() => btnListen.Enabled = true));
        }
    }

    private void UpdateImage(byte[] data)
    {
        using var ms = new MemoryStream(data);
        var image = Image.FromStream(ms);

        if (pictureBox1.InvokeRequired)
        {
            pictureBox1.Invoke(new Action(() =>
            {
                pictureBox1.Image?.Dispose();
                pictureBox1.Image = image;
            }));
        }
        else
        {
            pictureBox1.Image?.Dispose();
            pictureBox1.Image = image;
        }
    }

    private void SetStatus(string text)
    {
        if (lblStatus.InvokeRequired)
        {
            lblStatus.Invoke(new Action(() => lblStatus.Text = text));
        }
        else
        {
            lblStatus.Text = text;
        }
    }
}
