using System.Drawing;
using System.Windows.Forms;

namespace KoClipCS;

public partial class SettingsForm
{
    private void ApplySettingsLayout()
    {
        Text = "KoClip の設定";
        ClientSize = new Size(720, 500);
        MinimumSize = new Size(720, 500);
        FormBorderStyle = FormBorderStyle.Sizable;
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Yu Gothic UI", 9F);
        BackColor = Color.FromArgb(247, 248, 250);

        var sidebar = new Panel { Dock = DockStyle.Left, Width = 165, BackColor = Color.FromArgb(235, 239, 245), Padding = new Padding(12, 16, 12, 12) };
        var brand = new Label { Text = "KoClip", Font = new Font(Font.FontFamily, 15F, FontStyle.Bold), ForeColor = Color.FromArgb(35, 47, 65), Dock = DockStyle.Top, Height = 48 };
        var nav = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false };
        var heading = new Label { AutoSize = false, Location = new Point(194, 22), Size = new Size(480, 36), Font = new Font(Font.FontFamily, 15F, FontStyle.Bold), ForeColor = Color.FromArgb(35, 47, 65), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
        var subtitle = new Label { AutoSize = false, Location = new Point(196, 58), Size = new Size(490, 26), ForeColor = Color.FromArgb(95, 105, 120), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
        string[] titles = { "保存先と動作", "ファイル名", "画像形式", "通知音" };
        string[] descriptions = { "保存場所とクリップボード監視の動作を設定します。", "保存する画像の名前を設定します。", "画像形式と画質を設定します。", "画像を保存したときの音を選びます。" };
        var buttons = new Button[titles.Length];
        for (int i = 0; i < titles.Length; i++)
        {
            int index = i;
            var button = new Button { Text = titles[i], Size = new Size(138, 40), Margin = new Padding(0, 0, 0, 5), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 0, 0, 0), FlatStyle = FlatStyle.Flat, TabStop = true };
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(225, 233, 244);
            button.FlatAppearance.MouseDownBackColor = Color.FromArgb(205, 221, 242);
            button.Click += (_, _) => tabControl.SelectedIndex = index;
            buttons[i] = button;
            nav.Controls.Add(button);
        }
        void UpdateSelection()
        {
            int selected = tabControl.SelectedIndex;
            if (selected < 0) return;
            heading.Text = titles[selected];
            subtitle.Text = descriptions[selected];
            for (int i = 0; i < buttons.Length; i++)
            {
                buttons[i].BackColor = i == selected ? Color.FromArgb(215, 228, 247) : sidebar.BackColor;
                buttons[i].ForeColor = i == selected ? Color.FromArgb(24, 75, 143) : Color.FromArgb(54, 65, 80);
            }
        }
        tabControl.Appearance = TabAppearance.FlatButtons;
        tabControl.ItemSize = new Size(0, 1);
        tabControl.SizeMode = TabSizeMode.Fixed;
        tabControl.Location = new Point(188, 91);
        tabControl.Size = new Size(500, 330);
        tabControl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        foreach (TabPage page in tabControl.TabPages) page.BackColor = Color.White;
        tabControl.SelectedIndexChanged += (_, _) => UpdateSelection();
        sidebar.Controls.Add(nav);
        sidebar.Controls.Add(brand);
        Controls.Add(sidebar);
        Controls.Add(heading);
        Controls.Add(subtitle);

        okButton.Text = "保存";
        okButton.Size = new Size(100, 34);
        okButton.Location = new Point(478, 448);
        okButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        okButton.FlatStyle = FlatStyle.Flat;
        okButton.FlatAppearance.BorderSize = 0;
        okButton.BackColor = Color.FromArgb(40, 103, 184);
        okButton.ForeColor = Color.White;
        cancelButton.Size = new Size(100, 34);
        cancelButton.Location = new Point(588, 448);
        cancelButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        cancelButton.FlatStyle = FlatStyle.Flat;
        cancelButton.FlatAppearance.BorderColor = Color.FromArgb(195, 202, 212);
        cancelButton.BackColor = Color.White;
        AcceptButton = okButton;
        CancelButton = cancelButton;
        ArrangeSettingsPages();
        UpdateSelection();
    }

    private void ArrangeSettingsPages()
    {
        // Keep the original controls and their event handlers; give each page the same margins.
        autoStartCheckBox.SetBounds(24, 20, 420, 26);
        showSaveDialogCheckBox.SetBounds(24, 53, 420, 26);
        var saveGroup = (GroupBox)currentDirRadio.Parent!;
        saveGroup.SetBounds(24, 90, 420, 150);
        currentDirRadio.SetBounds(18, 25, 280, 24);
        myPicturesRadio.SetBounds(18, 54, 280, 24);
        customDirRadio.SetBounds(18, 83, 280, 24);
        customDirTextBox.SetBounds(40, 115, 280, 25);
        browseDirButton.SetBounds(330, 113, 72, 29);
        intervalLabel.SetBounds(24, 259, 200, 25);
        intervalNumeric.SetBounds(224, 256, 95, 25);

        var namingGroup = (GroupBox)timestampRadio.Parent!;
        namingGroup.SetBounds(24, 18, 420, 85);
        timestampRadio.SetBounds(18, 24, 340, 24);
        customNameRadio.SetBounds(18, 52, 300, 24);
        var customGroup = (GroupBox)prefixTextBox.Parent!;
        customGroup.SetBounds(24, 113, 420, 145);
        prefixLabel.SetBounds(18, 27, 70, 24);
        prefixTextBox.SetBounds(92, 24, 160, 25);
        sequenceLabel.SetBounds(18, 58, 70, 24);
        sequenceNumeric.SetBounds(92, 55, 90, 25);
        suffixLabel.SetBounds(215, 58, 70, 24);
        suffixTextBox.SetBounds(280, 55, 110, 25);
        digitsLabel.SetBounds(18, 91, 70, 24);
        digitsNumeric.SetBounds(92, 88, 90, 25);
        previewLabel.SetBounds(24, 275, 90, 24);
        previewValueLabel.SetBounds(114, 272, 330, 25);
        previewValueLabel.TabStop = false;

        var formatLabel = formatTab.Controls.OfType<Label>().First(label => label != qualityLabel);
        formatLabel.SetBounds(24, 29, 120, 25);
        formatComboBox.SetBounds(160, 26, 170, 25);
        qualityLabel.SetBounds(24, 81, 120, 25);
        qualityNumeric.SetBounds(160, 78, 95, 25);
        void ArrangeFormatOptions()
        {
            bool hasQuality = formatComboBox.SelectedIndex == (int)FileType.JPEG || formatComboBox.SelectedIndex == (int)FileType.WEBP;
            grayscaleCheckBox.SetBounds(24, hasQuality ? 130 : 81, 220, 26);
        }
        formatComboBox.SelectedIndexChanged += (_, _) => ArrangeFormatOptions();
        ArrangeFormatOptions();

        var soundGroup = (GroupBox)beepRadio.Parent!;
        soundGroup.SetBounds(24, 18, 420, 142);
        beepRadio.SetBounds(18, 26, 300, 24);
        defaultWavRadio.SetBounds(18, 62, 300, 24);
        noSoundRadio.SetBounds(18, 98, 300, 24);

        void ResizePages()
        {
            saveGroup.Width = Math.Max(380, generalTab.ClientSize.Width - 48);
            browseDirButton.Left = saveGroup.ClientSize.Width - browseDirButton.Width - 18;
            customDirTextBox.Width = Math.Max(100, browseDirButton.Left - customDirTextBox.Left - 10);
            namingGroup.Width = Math.Max(380, fileTab.ClientSize.Width - 48);
            customGroup.Width = namingGroup.Width;
            previewValueLabel.Width = Math.Max(100, fileTab.ClientSize.Width - previewValueLabel.Left - 24);
            soundGroup.Width = Math.Max(380, soundTab.ClientSize.Width - 48);
        }
        generalTab.Resize += (_, _) => ResizePages();
        fileTab.Resize += (_, _) => ResizePages();
        soundTab.Resize += (_, _) => ResizePages();
        ResizePages();
    }
}
