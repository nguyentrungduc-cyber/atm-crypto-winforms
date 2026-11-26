namespace AtmCrypto.WinForms;

partial class MainForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        algorithmTabs = new TabControl();
        playfairTab = new TabPage();
        rsaTab = new TabPage();
        desTab = new TabPage();
        aesTab = new TabPage();
        statusBar = new StatusStrip();
        statusMessage = new ToolStripStatusLabel();
        algorithmTabs.SuspendLayout();
        statusBar.SuspendLayout();
        SuspendLayout();

        algorithmTabs.Controls.Add(playfairTab);
        algorithmTabs.Controls.Add(rsaTab);
        algorithmTabs.Controls.Add(desTab);
        algorithmTabs.Controls.Add(aesTab);
        algorithmTabs.Dock = DockStyle.Fill;
        algorithmTabs.Name = "algorithmTabs";
        algorithmTabs.SelectedIndex = 0;

        playfairTab.Name = "playfairTab";
        playfairTab.Text = "Playfair";
        playfairTab.UseVisualStyleBackColor = true;

        rsaTab.Name = "rsaTab";
        rsaTab.Text = "RSA";
        rsaTab.UseVisualStyleBackColor = true;

        desTab.Name = "desTab";
        desTab.Text = "DES";
        desTab.UseVisualStyleBackColor = true;

        aesTab.Name = "aesTab";
        aesTab.Text = "AES";
        aesTab.UseVisualStyleBackColor = true;

        statusBar.Items.Add(statusMessage);
        statusBar.Name = "statusBar";
        statusMessage.Name = "statusMessage";
        statusMessage.Text = "Khung đồ án phần A · Các thuật toán đang chờ triển khai";

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 560);
        Controls.Add(algorithmTabs);
        Controls.Add(statusBar);
        MinimumSize = new Size(640, 440);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "ATM Crypto — Minh họa mã hóa và giải mã";
        algorithmTabs.ResumeLayout(false);
        statusBar.ResumeLayout(false);
        statusBar.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TabControl algorithmTabs;
    private TabPage playfairTab;
    private TabPage rsaTab;
    private TabPage desTab;
    private TabPage aesTab;
    private StatusStrip statusBar;
    private ToolStripStatusLabel statusMessage;
}
