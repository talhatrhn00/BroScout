using BroScout.Data;
using BroScout.Data.Models;

namespace BroScout.Forms;

public class AddEditPlayerForm : Form
{
    private readonly DatabaseManager _db;
    private readonly Player? _existingPlayer;
    private bool _isEdit;

    // Controls
    private TextBox txtFullName = null!;
    private TextBox txtShortName = null!;
    private DateTimePicker dtpDob = null!;
    private CheckBox chkDob = null!;
    private TextBox txtNationality = null!;
    private TextBox txtSecondNationality = null!;
    private TextBox txtPlaceOfBirth = null!;
    private NumericUpDown nudHeight = null!;
    private NumericUpDown nudWeight = null!;
    private ComboBox cmbFoot = null!;
    private ComboBox cmbPosition = null!;
    private TextBox txtDetailedPosition = null!;
    private TextBox txtClub = null!;
    private TextBox txtClubSince = null!;
    private TextBox txtContractExpiry = null!;
    private NumericUpDown nudShirtNumber = null!;
    private TextBox txtMarketValue = null!;
    private TextBox txtAgent = null!;
    private TextBox txtTmUrl = null!;
    private TextBox txtNotes = null!;
    private PictureBox picPhoto = null!;
    private byte[]? _photoData;

    public AddEditPlayerForm(DatabaseManager db, Player? existingPlayer)
    {
        _db = db;
        _existingPlayer = existingPlayer;
        _isEdit = existingPlayer != null;
        _photoData = existingPlayer?.PhotoData;
        InitializeComponent();
        if (_isEdit) PopulateFields();
    }

    private void InitializeComponent()
    {
        this.Text = _isEdit ? $"✏ Oyuncu Düzenle - {_existingPlayer?.ShortName}" : "➕ Yeni Oyuncu Ekle";
        this.Size = new Size(700, 680);
        this.MinimumSize = new Size(600, 600);
        this.StartPosition = FormStartPosition.CenterParent;
        this.Font = new Font("Segoe UI", 9F);
        this.BackColor = Color.FromArgb(240, 240, 240);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.KeyPreview = true;
        this.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) Close(); };

        var mainPanel = new Panel
        {
            Location = new Point(0, 0),
            Size = new Size(this.ClientSize.Width, this.ClientSize.Height - 55),
            AutoScroll = true,
            BackColor = Color.White
        };

        int y = 12;
        int x1 = 15, x2 = 150, w = 200;
        int x3 = 370, x4 = 480;

        // Photo on the right
        picPhoto = new PictureBox
        {
            Location = new Point(this.ClientSize.Width - 170, 12),
            Size = new Size(140, 165),
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.FromArgb(230, 230, 240),
            BorderStyle = BorderStyle.FixedSingle,
            Cursor = Cursors.Hand
        };
        picPhoto.Click += (s, e) => LoadPhoto();
        var lblPhotoHint = new Label
        {
            Text = "📷 Tıkla: Fotoğraf Yükle",
            Location = new Point(this.ClientSize.Width - 170, 180),
            Size = new Size(140, 15),
            Font = new Font("Segoe UI", 7.5F),
            ForeColor = Color.Gray,
            TextAlign = ContentAlignment.MiddleCenter
        };
        mainPanel.Controls.AddRange(new Control[] { picPhoto, lblPhotoHint });

        // ===== FIELDS =====
        AddLabel(mainPanel, "Tam Adı *:", x1, y);
        txtFullName = AddTextBox(mainPanel, x2, y, 330);
        y += 30;

        AddLabel(mainPanel, "Kısa Ad:", x1, y);
        txtShortName = AddTextBox(mainPanel, x2, y, w);
        y += 30;

        AddLabel(mainPanel, "Doğum Tarihi:", x1, y);
        chkDob = new CheckBox { Text = "", Location = new Point(x2, y + 2), AutoSize = true, Checked = _isEdit };
        dtpDob = new DateTimePicker { Location = new Point(x2 + 22, y), Size = new Size(170, 23), Format = DateTimePickerFormat.Short, Enabled = _isEdit };
        chkDob.CheckedChanged += (s, e) => dtpDob.Enabled = chkDob.Checked;
        mainPanel.Controls.AddRange(new Control[] { chkDob, dtpDob });
        y += 30;

        AddLabel(mainPanel, "Uyruk:", x1, y);
        txtNationality = AddTextBox(mainPanel, x2, y, 150);
        AddLabel(mainPanel, "2. Uyruk:", x3, y);
        txtSecondNationality = AddTextBox(mainPanel, x4, y, 150);
        y += 30;

        AddLabel(mainPanel, "Doğum Yeri:", x1, y);
        txtPlaceOfBirth = AddTextBox(mainPanel, x2, y, 330);
        y += 30;

        AddLabel(mainPanel, "Boy (cm):", x1, y);
        nudHeight = new NumericUpDown { Location = new Point(x2, y), Size = new Size(80, 23), Minimum = 0, Maximum = 250 };
        mainPanel.Controls.Add(nudHeight);
        AddLabel(mainPanel, "Kilo (kg):", x3, y);
        nudWeight = new NumericUpDown { Location = new Point(x4, y), Size = new Size(80, 23), Minimum = 0, Maximum = 200 };
        mainPanel.Controls.Add(nudWeight);
        y += 30;

        AddLabel(mainPanel, "Ayak:", x1, y);
        cmbFoot = new ComboBox { Location = new Point(x2, y), Size = new Size(120, 23), DropDownStyle = ComboBoxStyle.DropDownList };
        cmbFoot.Items.AddRange(new object[] { "", "Sağ", "Sol", "Her İkisi" });
        cmbFoot.SelectedIndex = 0;
        mainPanel.Controls.Add(cmbFoot);
        y += 30;

        AddLabel(mainPanel, "Pozisyon:", x1, y);
        cmbPosition = new ComboBox { Location = new Point(x2, y), Size = new Size(120, 23), DropDownStyle = ComboBoxStyle.DropDownList };
        cmbPosition.Items.AddRange(new object[] { "", "Kaleci", "Defans", "Orta Saha", "Forvet" });
        cmbPosition.SelectedIndex = 0;
        mainPanel.Controls.Add(cmbPosition);
        AddLabel(mainPanel, "Detay Poz:", x3, y);
        txtDetailedPosition = AddTextBox(mainPanel, x4, y, 150);
        y += 35;

        // Separator
        var separator = new Label { BorderStyle = BorderStyle.Fixed3D, Location = new Point(x1, y), Size = new Size(this.ClientSize.Width - 50, 2) };
        mainPanel.Controls.Add(separator);
        y += 10;

        AddLabel(mainPanel, "Kulüp:", x1, y);
        txtClub = AddTextBox(mainPanel, x2, y, 200);
        y += 30;

        AddLabel(mainPanel, "Kulübe Katılım:", x1, y);
        txtClubSince = AddTextBox(mainPanel, x2, y, 150);
        AddLabel(mainPanel, "Kontrat Bitiş:", x3, y);
        txtContractExpiry = AddTextBox(mainPanel, x4, y, 150);
        y += 30;

        AddLabel(mainPanel, "Forma No:", x1, y);
        nudShirtNumber = new NumericUpDown { Location = new Point(x2, y), Size = new Size(60, 23), Minimum = 0, Maximum = 99 };
        mainPanel.Controls.Add(nudShirtNumber);
        AddLabel(mainPanel, "Piyasa Değeri:", x3, y);
        txtMarketValue = AddTextBox(mainPanel, x4, y, 150);
        y += 30;

        AddLabel(mainPanel, "Menajer:", x1, y);
        txtAgent = AddTextBox(mainPanel, x2, y, 330);
        y += 30;

        AddLabel(mainPanel, "Transfermarkt:", x1, y);
        txtTmUrl = AddTextBox(mainPanel, x2, y, 430);
        y += 35;

        AddLabel(mainPanel, "Notlar:", x1, y);
        txtNotes = new TextBox
        {
            Location = new Point(x2, y),
            Size = new Size(430, 60),
            Multiline = true,
            ScrollBars = ScrollBars.Vertical
        };
        mainPanel.Controls.Add(txtNotes);

        this.Controls.Add(mainPanel);

        // ===== BOTTOM BUTTONS =====
        var btnSave = new Button
        {
            Text = _isEdit ? "💾 Güncelle" : "💾 Kaydet",
            Size = new Size(120, 35),
            Location = new Point(this.ClientSize.Width - 260, this.ClientSize.Height - 48),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
            BackColor = Color.FromArgb(0, 120, 215),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.Click += (s, e) => SavePlayer();

        var btnCancel = new Button
        {
            Text = "İptal",
            Size = new Size(90, 35),
            Location = new Point(this.ClientSize.Width - 130, this.ClientSize.Height - 48),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
            BackColor = Color.FromArgb(100, 100, 100),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F),
            Cursor = Cursors.Hand
        };
        btnCancel.FlatAppearance.BorderSize = 0;
        btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

        this.Controls.AddRange(new Control[] { btnSave, btnCancel });
    }

    private void PopulateFields()
    {
        if (_existingPlayer == null) return;

        txtFullName.Text = _existingPlayer.FullName;
        txtShortName.Text = _existingPlayer.ShortName;
        txtNationality.Text = _existingPlayer.Nationality;
        txtSecondNationality.Text = _existingPlayer.SecondNationality;
        txtPlaceOfBirth.Text = _existingPlayer.PlaceOfBirth;
        nudHeight.Value = _existingPlayer.Height ?? 0;
        nudWeight.Value = _existingPlayer.Weight ?? 0;
        txtClub.Text = _existingPlayer.CurrentClub;
        txtClubSince.Text = _existingPlayer.CurrentClubSince;
        txtContractExpiry.Text = _existingPlayer.ContractExpiry;
        nudShirtNumber.Value = _existingPlayer.ShirtNumber ?? 0;
        txtMarketValue.Text = _existingPlayer.MarketValue;
        txtAgent.Text = _existingPlayer.AgentName;
        txtTmUrl.Text = _existingPlayer.TransfermarktUrl;
        txtNotes.Text = _existingPlayer.Notes;
        txtDetailedPosition.Text = _existingPlayer.DetailedPosition;

        // Foot
        var footIdx = cmbFoot.Items.IndexOf(_existingPlayer.PreferredFoot ?? "");
        cmbFoot.SelectedIndex = footIdx >= 0 ? footIdx : 0;

        // Position
        var posIdx = cmbPosition.Items.IndexOf(_existingPlayer.Position ?? "");
        cmbPosition.SelectedIndex = posIdx >= 0 ? posIdx : 0;

        // DOB
        if (DateTime.TryParse(_existingPlayer.DateOfBirth, out var dob))
        {
            chkDob.Checked = true;
            dtpDob.Value = dob;
        }

        // Photo
        if (_photoData != null && _photoData.Length > 0)
        {
            try
            {
                using var ms = new MemoryStream(_photoData);
                picPhoto.Image = Image.FromStream(ms);
            }
            catch { }
        }
    }

    private void LoadPhoto()
    {
        using var ofd = new OpenFileDialog
        {
            Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp;*.gif",
            Title = "Oyuncu Fotoğrafı Seç"
        };

        if (ofd.ShowDialog() == DialogResult.OK)
        {
            try
            {
                _photoData = File.ReadAllBytes(ofd.FileName);
                using var ms = new MemoryStream(_photoData);
                picPhoto.Image = Image.FromStream(ms);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fotoğraf yüklenemedi:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void SavePlayer()
    {
        if (string.IsNullOrWhiteSpace(txtFullName.Text))
        {
            MessageBox.Show("Oyuncu adı zorunludur!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtFullName.Focus();
            return;
        }

        var player = _existingPlayer ?? new Player();
        player.FullName = txtFullName.Text.Trim();
        player.ShortName = string.IsNullOrWhiteSpace(txtShortName.Text) ? null : txtShortName.Text.Trim();
        player.DateOfBirth = chkDob.Checked ? dtpDob.Value.ToString("yyyy-MM-dd") : null;
        player.Nationality = string.IsNullOrWhiteSpace(txtNationality.Text) ? null : txtNationality.Text.Trim();
        player.SecondNationality = string.IsNullOrWhiteSpace(txtSecondNationality.Text) ? null : txtSecondNationality.Text.Trim();
        player.PlaceOfBirth = string.IsNullOrWhiteSpace(txtPlaceOfBirth.Text) ? null : txtPlaceOfBirth.Text.Trim();
        player.Height = nudHeight.Value > 0 ? (int)nudHeight.Value : null;
        player.Weight = nudWeight.Value > 0 ? (int)nudWeight.Value : null;
        player.PreferredFoot = cmbFoot.SelectedIndex > 0 ? cmbFoot.SelectedItem?.ToString() : null;
        player.Position = cmbPosition.SelectedIndex > 0 ? cmbPosition.SelectedItem?.ToString() : null;
        player.DetailedPosition = string.IsNullOrWhiteSpace(txtDetailedPosition.Text) ? null : txtDetailedPosition.Text.Trim();
        player.CurrentClub = string.IsNullOrWhiteSpace(txtClub.Text) ? null : txtClub.Text.Trim();
        player.CurrentClubSince = string.IsNullOrWhiteSpace(txtClubSince.Text) ? null : txtClubSince.Text.Trim();
        player.ContractExpiry = string.IsNullOrWhiteSpace(txtContractExpiry.Text) ? null : txtContractExpiry.Text.Trim();
        player.ShirtNumber = nudShirtNumber.Value > 0 ? (int)nudShirtNumber.Value : null;
        player.MarketValue = string.IsNullOrWhiteSpace(txtMarketValue.Text) ? null : txtMarketValue.Text.Trim();
        player.AgentName = string.IsNullOrWhiteSpace(txtAgent.Text) ? null : txtAgent.Text.Trim();
        player.TransfermarktUrl = string.IsNullOrWhiteSpace(txtTmUrl.Text) ? null : txtTmUrl.Text.Trim();
        player.Notes = string.IsNullOrWhiteSpace(txtNotes.Text) ? null : txtNotes.Text.Trim();
        player.PhotoData = _photoData;
        player.LastUpdated = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        try
        {
            if (_isEdit)
            {
                _db.UpdatePlayer(player);
            }
            else
            {
                _db.InsertPlayer(player);
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Kaydetme hatası:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void AddLabel(Panel panel, string text, int x, int y)
    {
        panel.Controls.Add(new Label
        {
            Text = text,
            Location = new Point(x, y + 3),
            AutoSize = true,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = Color.FromArgb(60, 60, 60)
        });
    }

    private TextBox AddTextBox(Panel panel, int x, int y, int width)
    {
        var txt = new TextBox { Location = new Point(x, y), Size = new Size(width, 23), Font = new Font("Segoe UI", 9F) };
        panel.Controls.Add(txt);
        return txt;
    }
}
