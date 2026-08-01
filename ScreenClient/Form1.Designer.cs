namespace ScreenClient;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private Label lblHost;
    private TextBox txtHost;
    private Label lblPort;
    private TextBox txtPort;
    private Button btnConnect;
    private Label lblStatus;
    private Label lblInterval;
    private NumericUpDown numInterval;
    private Button btnStart;
    private Button btnStop;

    private void InitializeComponent()
    {
        lblHost = new Label();
        txtHost = new TextBox();
        lblPort = new Label();
        txtPort = new TextBox();
        btnConnect = new Button();
        lblStatus = new Label();
        lblInterval = new Label();
        numInterval = new NumericUpDown();
        btnStart = new Button();
        btnStop = new Button();
        ((System.ComponentModel.ISupportInitialize)numInterval).BeginInit();
        SuspendLayout();

        lblHost.AutoSize = true;
        lblHost.Location = new Point(12, 16);
        lblHost.Text = "Хост сервера:";

        txtHost.Location = new Point(105, 12);
        txtHost.Size = new Size(140, 23);
        txtHost.Text = "127.0.0.1";

        lblPort.AutoSize = true;
        lblPort.Location = new Point(255, 16);
        lblPort.Text = "Порт:";

        txtPort.Location = new Point(300, 12);
        txtPort.Size = new Size(60, 23);
        txtPort.Text = "6060";

        btnConnect.Location = new Point(370, 10);
        btnConnect.Size = new Size(110, 28);
        btnConnect.Text = "Підключитися";
        btnConnect.Click += btnConnect_Click;

        lblStatus.AutoSize = true;
        lblStatus.Location = new Point(12, 46);
        lblStatus.Text = "Немає з'єднання";

        lblInterval.AutoSize = true;
        lblInterval.Location = new Point(12, 82);
        lblInterval.Text = "Періодичність (мс):";

        numInterval.Location = new Point(150, 78);
        numInterval.Size = new Size(80, 23);
        numInterval.Minimum = 100;
        numInterval.Maximum = 10000;
        numInterval.Increment = 100;
        numInterval.Value = 500;

        btnStart.Location = new Point(250, 76);
        btnStart.Size = new Size(140, 28);
        btnStart.Text = "Почати трансляцію";
        btnStart.Click += btnStart_Click;

        btnStop.Location = new Point(400, 76);
        btnStop.Size = new Size(140, 28);
        btnStop.Text = "Зупинити";
        btnStop.Enabled = false;
        btnStop.Click += btnStop_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(560, 130);
        Controls.Add(lblHost);
        Controls.Add(txtHost);
        Controls.Add(lblPort);
        Controls.Add(txtPort);
        Controls.Add(btnConnect);
        Controls.Add(lblStatus);
        Controls.Add(lblInterval);
        Controls.Add(numInterval);
        Controls.Add(btnStart);
        Controls.Add(btnStop);
        Text = "Клієнт трансляції екрана";
        ((System.ComponentModel.ISupportInitialize)numInterval).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
