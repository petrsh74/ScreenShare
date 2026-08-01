namespace ScreenServer;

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

    private Label lblPort;
    private TextBox txtPort;
    private Button btnListen;
    private Label lblStatus;
    private PictureBox pictureBox1;

    private void InitializeComponent()
    {
        lblPort = new Label();
        txtPort = new TextBox();
        btnListen = new Button();
        lblStatus = new Label();
        pictureBox1 = new PictureBox();
        ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
        SuspendLayout();

        lblPort.AutoSize = true;
        lblPort.Location = new Point(12, 16);
        lblPort.Text = "Порт:";

        txtPort.Location = new Point(55, 12);
        txtPort.Size = new Size(70, 23);
        txtPort.Text = "6060";

        btnListen.Location = new Point(140, 10);
        btnListen.Size = new Size(160, 28);
        btnListen.Text = "Очікувати підключення";
        btnListen.Click += btnListen_Click;

        lblStatus.AutoSize = true;
        lblStatus.Location = new Point(310, 16);
        lblStatus.Text = "Немає з'єднання";

        pictureBox1.Location = new Point(12, 48);
        pictureBox1.Size = new Size(860, 500);
        pictureBox1.BorderStyle = BorderStyle.FixedSingle;
        pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
        pictureBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        pictureBox1.BackColor = Color.Black;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(884, 560);
        Controls.Add(lblPort);
        Controls.Add(txtPort);
        Controls.Add(btnListen);
        Controls.Add(lblStatus);
        Controls.Add(pictureBox1);
        Text = "Сервер трансляції екрана";
        ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
