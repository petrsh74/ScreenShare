using System.Drawing.Imaging;
using System.Net.Sockets;

namespace ScreenClient;

public partial class Form1 : Form
{
    private TcpClient? client;
    private NetworkStream? stream;
    private BinaryWriter? writer;
    private readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
    private bool sending;

    public Form1()
    {
        InitializeComponent();
        timer.Tick += Timer_Tick;
    }

    private void btnConnect_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtPort.Text, out int port))
        {
            MessageBox.Show("Невірний номер порту.");
            return;
        }

        try
        {
            client = new TcpClient();
            client.Connect(txtHost.Text, port);
            stream = client.GetStream();
            writer = new BinaryWriter(stream);
            lblStatus.Text = "З'єднання встановлено";
            MessageBox.Show("Підключення до сервера успішне.");
        }
        catch (Exception ex)
        {
            client = null;
            lblStatus.Text = "Немає з'єднання";
            MessageBox.Show($"Не вдалося підключитися: {ex.Message}");
        }
    }

    private void btnStart_Click(object? sender, EventArgs e)
    {
        if (client == null || !client.Connected || writer == null)
        {
            MessageBox.Show("Спочатку підключіться до сервера.");
            return;
        }

        timer.Interval = (int)numInterval.Value;
        timer.Start();
        btnStart.Enabled = false;
        btnStop.Enabled = true;
        lblStatus.Text = "Трансляція триває...";
    }

    private void btnStop_Click(object? sender, EventArgs e)
    {
        timer.Stop();
        btnStart.Enabled = true;
        btnStop.Enabled = false;
        lblStatus.Text = "Трансляцію зупинено";
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        if (sending)
        {
            return;
        }
        sending = true;

        try
        {
            byte[] data = CaptureScreenAsJpeg();
            writer!.Write(data.Length);
            writer.Write(data);
            writer.Flush();
        }
        catch (Exception ex)
        {
            timer.Stop();
            btnStart.Enabled = true;
            btnStop.Enabled = false;
            lblStatus.Text = "З'єднання втрачено";
            MessageBox.Show($"Помилка передачі: {ex.Message}");
        }
        finally
        {
            sending = false;
        }
    }

    private static byte[] CaptureScreenAsJpeg()
    {
        var bounds = Screen.PrimaryScreen!.Bounds;
        using var bitmap = new Bitmap(bounds.Width, bounds.Height);
        using (var g = Graphics.FromImage(bitmap))
        {
            g.CopyFromScreen(bounds.Location, Point.Empty, bounds.Size);
        }

        using var ms = new MemoryStream();
        var encoder = ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);
        var encoderParams = new EncoderParameters(1);
        encoderParams.Param[0] = new EncoderParameter(Encoder.Quality, 50L);
        bitmap.Save(ms, encoder, encoderParams);
        return ms.ToArray();
    }
}
