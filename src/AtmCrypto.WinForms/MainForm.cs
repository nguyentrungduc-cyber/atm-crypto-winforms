namespace AtmCrypto.WinForms;

public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
        playfairTab.Controls.Add(new PlayfairView { Dock = DockStyle.Fill });
        rsaTab.Controls.Add(new RsaView { Dock = DockStyle.Fill });
    }
}
