using AtmCrypto.WinForms.Algorithms;

namespace AtmCrypto.WinForms;

public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
        playfairTab.Controls.Add(new PlayfairView { Dock = DockStyle.Fill });
        rsaTab.Controls.Add(new RsaView { Dock = DockStyle.Fill });
        desTab.Controls.Add(new SymmetricView(
            "DES",
            "16 ký tự",
            DesCipher.GenerateKey,
            DesCipher.Encrypt,
            DesCipher.Decrypt,
            sampleKey: "133457799BBCDFF1",
            sampleCiphertext: "AAECAwQFBgeyI2rmu435v+Nm3UU7vCnJ")
            { Dock = DockStyle.Fill });
        aesTab.Controls.Add(new SymmetricView(
            "AES",
            "32, 48 hoặc 64 ký tự",
            AesCipher.GenerateKey,
            AesCipher.Encrypt,
            AesCipher.Decrypt,
            sampleKey: "000102030405060708090A0B0C0D0E0F",
            sampleCiphertext: "AAECAwQFBgcICQoLDA0OD3IHdk7pm7QNta4vtAmm208=")
            { Dock = DockStyle.Fill });
    }
}
