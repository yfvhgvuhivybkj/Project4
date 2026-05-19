using System;
using System.Windows.Forms;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Project_4
{
    public partial class Form1 : Form
    {
        private MusicManager musicManager = new MusicManager();
        int totalCredits = 0;
        int totalPlatinum = 0;
        bool platinumMode = false;
        private Label lblMelee = new Label();
        private ListBox listBoxMelee = new ListBox();
        private TextBox textBoxMeleeName = new TextBox();
        private Button buttonAddMelee = new Button();
        private Button buttonRemoveMelee = new Button();
        private ListBox listBoxPrimaryMods = new ListBox();
        private ListBox listBoxSecondaryMods = new ListBox();
        private ListBox listBoxMeleeMods = new ListBox();
        private ListBox listBoxWarframeMods = new ListBox();
        private TextBox textBoxPrimaryModName = new TextBox();
        private TextBox textBoxSecondaryModName = new TextBox();
        private TextBox textBoxMeleeModName = new TextBox();
        private TextBox textBoxWarframeModName = new TextBox();
        private Button buttonAddPrimaryMod = new Button();
        private Button buttonAddSecondaryMod = new Button();
        private Button buttonAddMeleeMod = new Button();
        private Button buttonAddWarframeMod = new Button();
        private Button buttonRemovePrimaryMod = new Button();
        private Button buttonRemoveSecondaryMod = new Button();
        private Button buttonRemoveMeleeMod = new Button();
        private Button buttonRemoveWarframeMod = new Button();
        private string inventorySavePath = string.Empty;
        private ScreenView currentView = ScreenView.Title;
        // minimal credit tracking

        private enum ScreenView
        {
            Title,
            Home,
            Events,
            Music,
            Platinum,
            Inventory,
            Settings
        }

        public Form1()
        {
            InitializeComponent();
            InitializeInventoryExtras();
            inventorySavePath = Path.Combine(Application.UserAppDataPath, "inventory.json");
            LoadInventory();

            // wire up button events
            button1.Click += Button1_Click; // add
            button2.Click += Button2_Click; // subtract
            button3.Click += Button3_Click; // reset
            // platinum buttons hidden by design; wire up though
            buttonAddPlatinum.Click += ButtonAddPlatinum_Click;
            buttonSubPlatinum.Click += ButtonSubPlatinum_Click;
            buttonResetPlatinum.Click += ButtonResetPlatinum_Click;
            // other add/remove buttons hidden by design; still wired
            buttonAddMod.Click += ButtonAddMod_Click;
            buttonRemoveMod.Click += ButtonRemoveMod_Click;
            buttonAddWeapon.Click += ButtonAddWeapon_Click;
            buttonRemoveWeapon.Click += ButtonRemoveWeapon_Click;
            buttonAddMelee.Click += ButtonAddMelee_Click;
            buttonRemoveMelee.Click += ButtonRemoveMelee_Click;
            buttonAddWarframe.Click += ButtonAddWarframe_Click;
            buttonRemoveWarframe.Click += ButtonRemoveWarframe_Click;
            // wire up menu events
            homeToolStripMenuItem.Click += HomeToolStripMenuItem_Click;
            eventsToolStripMenuItem.Click += EventsToolStripMenuItem_Click;
            toggleThemeToolStripMenuItem.Click += ToggleThemeToolStripMenuItem_Click;
            settingsToolStripMenuItem.Click += SettingsToolStripMenuItem_Click;
            inventoryToolStripMenuItem.Click += InventoryToolStripMenuItem_Click;
            // wire a music toggle if the menu exists
            var musicMenu = menuStrip1.Items.Cast<ToolStripItem>().FirstOrDefault(i => i.Name == "musicToolStripMenuItem");
            if (musicMenu != null) musicMenu.Click += MusicMenu_Click;
            // find the platinum menu item we added in designer by name and wire it
            var platinumMenu = menuStrip1.Items.Cast<ToolStripItem>().FirstOrDefault(i => i.Name == "platinumToolStripMenuItem");
            if (platinumMenu != null)
                platinumMenu.Click += PlatinumToolStripMenuItem_Click;

            Resize += (s, e) => ApplyResponsiveLayout();
            UpdateTotalLabel();
            ShowTitleScreen();
        }

        private void InitializeInventoryExtras()
        {
            lblMelee.AutoSize = true;
            lblMelee.ForeColor = Color.WhiteSmoke;
            lblMelee.Name = "lblMelee";
            lblMelee.Text = "Melee";

            listBoxMelee.BackColor = Color.FromArgb(20, 24, 28);
            listBoxMelee.ForeColor = Color.WhiteSmoke;
            listBoxMelee.Name = "listBoxMelee";

            textBoxMeleeName.Name = "textBoxMeleeName";

            buttonAddMelee.Name = "buttonAddMelee";
            buttonAddMelee.Text = "Add";
            buttonAddMelee.UseVisualStyleBackColor = true;

            buttonRemoveMelee.Name = "buttonRemoveMelee";
            buttonRemoveMelee.Text = "Remove";
            buttonRemoveMelee.UseVisualStyleBackColor = true;

            InitializeModControls(listBoxPrimaryMods, textBoxPrimaryModName, buttonAddPrimaryMod, buttonRemovePrimaryMod, "Primary mod");
            InitializeModControls(listBoxSecondaryMods, textBoxSecondaryModName, buttonAddSecondaryMod, buttonRemoveSecondaryMod, "Secondary mod");
            InitializeModControls(listBoxMeleeMods, textBoxMeleeModName, buttonAddMeleeMod, buttonRemoveMeleeMod, "Melee mod");
            InitializeModControls(listBoxWarframeMods, textBoxWarframeModName, buttonAddWarframeMod, buttonRemoveWarframeMod, "Warframe mod");
        }

        private void InitializeModControls(ListBox listBox, TextBox textBox, Button addButton, Button removeButton, string placeholder)
        {
            listBox.BackColor = Color.FromArgb(20, 24, 28);
            listBox.ForeColor = Color.WhiteSmoke;
            listBox.BorderStyle = BorderStyle.FixedSingle;
            listBox.IntegralHeight = false;

            textBox.PlaceholderText = placeholder;
            textBox.BackColor = Color.FromArgb(24, 28, 32);
            textBox.ForeColor = Color.WhiteSmoke;
            textBox.BorderStyle = BorderStyle.FixedSingle;

            addButton.Text = "Add";
            addButton.UseVisualStyleBackColor = true;
            addButton.Click += (s, ev) => AddModToList(listBox, textBox);
            ConfigureInventoryButton(addButton);

            removeButton.Text = "Remove";
            removeButton.UseVisualStyleBackColor = true;
            removeButton.Click += (s, ev) => RemoveSelectedMod(listBox);
            ConfigureInventoryButton(removeButton);
        }

        private void MusicMenu_Click(object? sender, EventArgs e)
        {
            currentView = ScreenView.Music;
            ClearDynamicControls();
            ShowCreditsControls(false);
            if (lblPlatinum != null) lblPlatinum.Visible = false;
            if (lblPlatinumValue != null) lblPlatinumValue.Visible = false;

            lblTitle.Text = "MUSIC";
            lblContent.Text = "Opening music from YouTube.";
            AddMusicCreditLabel();
            ApplyResponsiveLayout();

            try
            {
                // Open the YouTube link in the user's default browser to stream music.
                // We do not download copyrighted audio. Streaming via the browser is allowed.
                var url = "https://www.youtube.com/watch?v=mPTCq3LiZSE";
                try
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = url,
                        UseShellExecute = true
                    });
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Unable to open browser: {ex.Message}", "Music Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error playing music: {ex.Message}", "Music Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddMusicCreditLabel()
        {
            var label = new Label();
            label.Tag = "dynamic";
            label.AutoSize = true;
            label.BackColor = Color.Transparent;
            label.ForeColor = GetReadableTextColor(panelMain.BackColor, Color.WhiteSmoke);
            label.Text = "Credits to PlayWarframe YouTube channel";
            label.Location = new Point(
                panelMain.Width - label.PreferredWidth - 12,
                panelMain.Height - label.PreferredHeight - 12);

            panelMain.Controls.Add(label);
        }

        private void PlatinumToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            currentView = ScreenView.Platinum;
            // switch to platinum mode using the same controls as credits so layout is identical
            ClearDynamicControls();
            platinumMode = true;
            lblTitle.Text = "Platinum Manager";
            lblContent.Text = "Enter an amount and use Add/Subtract/Reset.";
            // show the credits controls but repurpose them for platinum
            ShowCreditsControls(true);
            // hide the credits total label and show platinum total label
            if (lblTotal != null) lblTotal.Visible = false;
            if (lblTotalValue != null) lblTotalValue.Visible = false;
            if (lblPlatinum != null)
            {
                lblPlatinum.Visible = true;
                if (lblPlatinumValue != null)
                {
                    lblPlatinumValue.Visible = true;
                    lblPlatinumValue.Text = totalPlatinum.ToString();
                }
            }
            // ensure any platinum panel is hidden
            if (panelPlatinum != null) panelPlatinum.Visible = false;
            // ensure the main add/sub/reset buttons show platinum labels
            if (button1 != null) button1.Text = "Add";
            if (button2 != null) button2.Text = "Subtract";
            if (button3 != null) button3.Text = "Reset";
            // clear input
            if (textBox1 != null) textBox1.Text = string.Empty;
            ApplyResponsiveLayout();
        }

        private void Button1_Click(object? sender, EventArgs e)
        {
            if (TryGetAmount(out int amount))
            {
                if (platinumMode)
                {
                    totalPlatinum += amount;
                    if (lblPlatinumValue != null) lblPlatinumValue.Text = totalPlatinum.ToString();
                }
                else
                {
                    totalCredits += amount;
                    UpdateTotalLabel();
                }
            }
        }

        private void Button2_Click(object? sender, EventArgs e)
        {
            if (TryGetAmount(out int amount))
            {
                if (platinumMode)
                {
                    if (amount <= totalPlatinum)
                    {
                        totalPlatinum -= amount;
                        if (lblPlatinumValue != null) lblPlatinumValue.Text = totalPlatinum.ToString();
                    }
                    else
                    {
                        MessageBox.Show("Not enough platinum to subtract.", "Insufficient", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    if (amount <= totalCredits)
                    {
                        totalCredits -= amount;
                        UpdateTotalLabel();
                    }
                    else
                    {
                        MessageBox.Show("Not enough credits to subtract.", "Insufficient Credits", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

        private void Button3_Click(object? sender, EventArgs e)
        {
            if (platinumMode)
            {
                totalPlatinum = 0;
                if (lblPlatinumValue != null) lblPlatinumValue.Text = totalPlatinum.ToString();
            }
            else
            {
                totalCredits = 0;
                UpdateTotalLabel();
            }
        }

        // minimal UI: no menus or neon effects

        private void ShowTitleScreen()
        {
            currentView = ScreenView.Title;
            SetPreferredClientSize(new Size(560, 320));
            ClearDynamicControls();
            ShowCreditsControls(false);
            menuStrip1.Visible = false;
            platinumMode = false;

            if (lblPlatinum != null) lblPlatinum.Visible = false;
            if (lblPlatinumValue != null) lblPlatinumValue.Visible = false;

            Color chosenText = lblTitle.ForeColor;
            Color chosenBack = panelMain.BackColor;

            lblTitle.Text = "WARFRAME MENU";
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.Cyan;
            lblTitle.Location = new Point(145, 55);

            lblContent.Text = "";
            lblContent.ForeColor = Color.WhiteSmoke;
            lblContent.MaximumSize = Size.Empty;
            lblContent.Location = new Point(12, 48);

            var enterButton = new Button();
            enterButton.Tag = "dynamic";
            enterButton.Text = "Enter";
            enterButton.Size = new Size(110, 34);
            enterButton.Location = new Point((panelMain.Width - enterButton.Width) / 2, 135);
            ConfigureColorSettingsButton(enterButton);
            enterButton.Click += (s, ev) =>
            {
                menuStrip1.Visible = true;
                lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
                lblTitle.Location = new Point(12, 12);
                lblContent.MaximumSize = Size.Empty;
                lblContent.Location = new Point(12, 48);
                HomeToolStripMenuItem_Click(this, EventArgs.Empty);
            };

            var customizeButton = new Button();
            customizeButton.Tag = "dynamic";
            customizeButton.Text = "Customize Colors";
            customizeButton.Size = new Size(130, 28);
            customizeButton.Location = new Point((panelMain.Width - customizeButton.Width) / 2, 180);
            ConfigureColorSettingsButton(customizeButton);

            var textColorButton = new Button();
            textColorButton.Tag = "dynamic";
            textColorButton.Text = "Text Color";
            textColorButton.Size = new Size(95, 25);
            textColorButton.Location = new Point(172, 220);
            textColorButton.Visible = false;
            ConfigureColorSettingsButton(textColorButton);
            textColorButton.Click += (s, ev) =>
            {
                using (var dlg = new ColorDialog())
                {
                    dlg.Color = chosenText;
                    if (dlg.ShowDialog() == DialogResult.OK)
                    {
                        chosenText = dlg.Color;
                        lblTitle.ForeColor = GetReadableTextColor(chosenBack, chosenText);
                        ApplyColorSettingsButtonColors(lblTitle.ForeColor);
                    }
                }
            };

            var backgroundColorButton = new Button();
            backgroundColorButton.Tag = "dynamic";
            backgroundColorButton.Text = "Background";
            backgroundColorButton.Size = new Size(105, 25);
            backgroundColorButton.Location = new Point(277, 220);
            backgroundColorButton.Visible = false;
            ConfigureColorSettingsButton(backgroundColorButton);
            backgroundColorButton.Click += (s, ev) =>
            {
                using (var dlg = new ColorDialog())
                {
                    dlg.Color = chosenBack;
                    if (dlg.ShowDialog() == DialogResult.OK)
                    {
                        chosenBack = dlg.Color;
                        panelMain.BackColor = chosenBack;
                        lblTitle.ForeColor = GetReadableTextColor(chosenBack, chosenText);
                        foreach (var label in panelMain.Controls.OfType<Label>().Where(l => l.Tag?.ToString() == "dynamic"))
                            label.ForeColor = GetReadableTextColor(chosenBack, Color.Gainsboro);
                        ApplyColorSettingsButtonColors(lblTitle.ForeColor);
                    }
                }
            };

            var titleInstructionLabel = new Label();
            titleInstructionLabel.Tag = "dynamic";
            titleInstructionLabel.Name = "lblTitleInstruction";
            titleInstructionLabel.AutoSize = true;
            titleInstructionLabel.BackColor = Color.Transparent;
            titleInstructionLabel.ForeColor = GetReadableTextColor(panelMain.BackColor, Color.Gainsboro);
            titleInstructionLabel.MaximumSize = new Size(260, 0);
            titleInstructionLabel.Text = "This is not meant to be full screen. Drag it on your screen when you want to put credits or plat in.";

            customizeButton.Click += (s, ev) =>
            {
                textColorButton.Visible = true;
                backgroundColorButton.Visible = true;
            };

            panelMain.Controls.Add(enterButton);
            panelMain.Controls.Add(customizeButton);
            panelMain.Controls.Add(textColorButton);
            panelMain.Controls.Add(backgroundColorButton);
            panelMain.Controls.Add(titleInstructionLabel);
            ApplyColorSettingsButtonColors(lblTitle.ForeColor);
            ApplyResponsiveLayout();
        }

        private void HomeToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            currentView = ScreenView.Home;
            SetPreferredClientSize(new Size(560, 320));
            ClearDynamicControls();
            menuStrip1.Visible = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(12, 12);
            lblContent.MaximumSize = Size.Empty;
            lblContent.Location = new Point(12, 48);
            lblTitle.Text = "WARFRAME MENU";
            lblContent.Text = "Manage credits below. Enter an amount and click Add/Subtract. Use Reset to zero.";
            platinumMode = false;
            ShowCreditsControls(true);
            // ensure credit totals are visible and platinum value hidden
            if (lblTotal != null) lblTotal.Visible = true;
            if (lblTotalValue != null) lblTotalValue.Visible = true;
            // hide any platinum labels when showing the home/credits view
            if (lblPlatinum != null) lblPlatinum.Visible = false;
            if (lblPlatinumValue != null) lblPlatinumValue.Visible = false;
            ApplyResponsiveLayout();
        }


        // Market removed

        private void EventsToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            currentView = ScreenView.Events;
            // Create a simple events view similar in layout to in-game event panels
            ClearDynamicControls();
            lblTitle.Text = "EVENTS";
            lblContent.Text = "Active/Upcoming events:";
            ShowCreditsControls(false);

            var lv = new ListView();
            lv.Tag = "dynamic";
            lv.Location = new Point(12, 80);
            lv.Size = new Size(520, 150);
            lv.View = View.Details;
            lv.FullRowSelect = true;
            lv.BackColor = Color.FromArgb(20, 24, 28);
            lv.ForeColor = Color.WhiteSmoke;
            lv.Columns.Add("Event", 220);
            lv.Columns.Add("Ends In", 120);
            lv.Columns.Add("Description", 180);

            // sample events similar to typical game events
            var events = new[] {
                new { Name = "Belly of the Beast", Ends = "28d", Desc = "A dangerous operation — high risk, high reward." },
                new { Name = "Double Affinity Weekend", Ends = "2d 5h", Desc = "Earn double Affinity for all missions." },
                new { Name = "Nightwave: Series", Ends = "7d 12h", Desc = "Weekly challenges and rewards." },
                new { Name = "Operation: Void Echoes", Ends = "3d 1h", Desc = "Limited-time operation with special rewards." },
                new { Name = "Syndicate Offering", Ends = "12h", Desc = "Syndicate items on special sale." }
            };

            foreach (var ev in events)
            {
                var lvi = new ListViewItem(ev.Name);
                lvi.SubItems.Add(ev.Ends);
                lvi.SubItems.Add(ev.Desc);
                lv.Items.Add(lvi);
            }

            var btnDetails = new Button();
            btnDetails.Tag = "dynamic";
            btnDetails.Text = "View Details";
            btnDetails.Location = new Point(12, 240);
            btnDetails.Size = new Size(90, 25);

            var btnJoin = new Button();
            btnJoin.Tag = "dynamic";
            btnJoin.Text = "Join";
            btnJoin.Location = new Point(110, 240);
            btnJoin.Size = new Size(75, 25);

            btnDetails.Click += (s, ev) =>
            {
                if (lv.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Select an event to view details.", "Events", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                var sel = lv.SelectedItems[0];
                MessageBox.Show($"{sel.Text}\n\nEnds In: {sel.SubItems[1].Text}\n\n{sel.SubItems[2].Text}", "Event Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            btnJoin.Click += (s, ev) =>
            {
                if (lv.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Select an event to join.", "Events", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                var sel = lv.SelectedItems[0];
                MessageBox.Show($"Joining {sel.Text}... (mock)", "Join Event", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            panelMain.Controls.Add(lv);
            panelMain.Controls.Add(btnDetails);
            panelMain.Controls.Add(btnJoin);
            ApplyResponsiveLayout();
        }

        private void InventoryToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            currentView = ScreenView.Inventory;
            ClearDynamicControls();
            platinumMode = false;
            SetPreferredClientSize(new Size(980, 440));
            lblTitle.Text = "INVENTORY";
            lblContent.Text = "Track collected Primary, Secondary, Melee, and Warframes.";
            ShowCreditsControls(false);

            if (lblPlatinum != null) lblPlatinum.Visible = false;
            if (lblPlatinumValue != null) lblPlatinumValue.Visible = false;

            lblMods.Text = "Primary";
            lblWeapons.Text = "Secondary";

            ConfigureInventorySection(
                lblMods,
                listBoxMods,
                textBoxModName,
                buttonAddMod,
                buttonRemoveMod,
                new Point(12, 80),
                new Size(110, 112),
                "Primary weapon");
            AddInventoryModsBox(new Point(128, 80), listBoxPrimaryMods, textBoxPrimaryModName, buttonAddPrimaryMod, buttonRemovePrimaryMod);

            ConfigureInventorySection(
                lblWeapons,
                listBoxWeapons,
                textBoxWeaponName,
                buttonAddWeapon,
                buttonRemoveWeapon,
                new Point(202, 80),
                new Size(110, 112),
                "Secondary weapon");
            AddInventoryModsBox(new Point(318, 80), listBoxSecondaryMods, textBoxSecondaryModName, buttonAddSecondaryMod, buttonRemoveSecondaryMod);

            ConfigureInventorySection(
                lblMelee,
                listBoxMelee,
                textBoxMeleeName,
                buttonAddMelee,
                buttonRemoveMelee,
                new Point(392, 80),
                new Size(110, 112),
                "Melee weapon");
            AddInventoryModsBox(new Point(508, 80), listBoxMeleeMods, textBoxMeleeModName, buttonAddMeleeMod, buttonRemoveMeleeMod);

            ConfigureInventorySection(
                lblWarframes,
                listBoxWarframes,
                textBoxWarframeName,
                buttonAddWarframe,
                buttonRemoveWarframe,
                new Point(582, 80),
                new Size(110, 112),
                "Warframe name");
            AddInventoryModsBox(new Point(698, 80), listBoxWarframeMods, textBoxWarframeModName, buttonAddWarframeMod, buttonRemoveWarframeMod);
            ApplyResponsiveLayout();
        }

        private void AddInventoryModsBox(Point origin, ListBox listBox, TextBox textBox, Button addButton, Button removeButton)
        {
            var label = new Label();
            label.Tag = "dynamic";
            label.AutoSize = true;
            label.Text = "Mods";
            label.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label.ForeColor = Color.FromArgb(112, 231, 255);
            label.Location = origin;

            listBox.Tag = "dynamic";
            listBox.BackColor = Color.FromArgb(20, 24, 28);
            listBox.ForeColor = Color.WhiteSmoke;
            listBox.BorderStyle = BorderStyle.FixedSingle;
            listBox.IntegralHeight = false;
            listBox.Location = new Point(origin.X, origin.Y + 22);
            listBox.Size = new Size(70, 112);
            listBox.Visible = true;

            textBox.Tag = "dynamic";
            textBox.Location = new Point(origin.X, origin.Y + 142);
            textBox.Size = new Size(70, 23);
            textBox.Visible = true;

            addButton.Tag = "dynamic";
            addButton.Location = new Point(origin.X, origin.Y + 172);
            addButton.Size = new Size(34, 25);
            addButton.Visible = true;

            removeButton.Tag = "dynamic";
            removeButton.Location = new Point(origin.X + 36, origin.Y + 172);
            removeButton.Size = new Size(56, 25);
            removeButton.Visible = true;

            panelMain.Controls.Add(label);
            panelMain.Controls.Add(listBox);
            panelMain.Controls.Add(textBox);
            panelMain.Controls.Add(addButton);
            panelMain.Controls.Add(removeButton);
        }

        private void ConfigureInventorySection(Label label, ListBox listBox, TextBox textBox, Button addButton, Button removeButton, Point origin, Size listSize, string placeholder)
        {
            label.Tag = "dynamic";
            label.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label.ForeColor = Color.FromArgb(112, 231, 255);
            label.Location = origin;
            label.Visible = true;

            listBox.Tag = "dynamic";
            listBox.BackColor = Color.FromArgb(20, 24, 28);
            listBox.ForeColor = Color.WhiteSmoke;
            listBox.BorderStyle = BorderStyle.FixedSingle;
            listBox.IntegralHeight = false;
            listBox.Location = new Point(origin.X, origin.Y + 22);
            listBox.Size = listSize;
            listBox.Visible = true;

            textBox.Tag = "dynamic";
            textBox.Location = new Point(origin.X, origin.Y + 142);
            textBox.Size = new Size(listSize.Width, 23);
            textBox.PlaceholderText = placeholder;
            textBox.BackColor = Color.FromArgb(24, 28, 32);
            textBox.ForeColor = Color.WhiteSmoke;
            textBox.Visible = true;

            addButton.Tag = "dynamic";
            addButton.Location = new Point(origin.X, origin.Y + 172);
            addButton.Size = new Size(56, 25);
            addButton.Visible = true;
            ConfigureInventoryButton(addButton);

            removeButton.Tag = "dynamic";
            removeButton.Location = new Point(origin.X + 58, origin.Y + 172);
            removeButton.Size = new Size(listSize.Width - 58, 25);
            removeButton.Visible = true;
            ConfigureInventoryButton(removeButton);

            panelMain.Controls.Add(label);
            panelMain.Controls.Add(listBox);
            panelMain.Controls.Add(textBox);
            panelMain.Controls.Add(addButton);
            panelMain.Controls.Add(removeButton);
        }

        private void SettingsToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            currentView = ScreenView.Settings;
            ClearDynamicControls();
            lblTitle.Text = "COLOR SETTINGS";
            lblContent.Text = "Pick colors for menu text and background.";
            ShowCreditsControls(false);

            var btnMenuText = new Button();
            btnMenuText.Tag = "dynamic";
            btnMenuText.Text = "Menu Text Color";
            btnMenuText.Location = new Point(12, 80);
            btnMenuText.Size = new Size(120, 25);
            ConfigureColorSettingsButton(btnMenuText);

            var btnMenuBack = new Button();
            btnMenuBack.Tag = "dynamic";
            btnMenuBack.Text = "Menu Background";
            btnMenuBack.Location = new Point(140, 80);
            btnMenuBack.Size = new Size(120, 25);
            ConfigureColorSettingsButton(btnMenuBack);

            var btnApply = new Button();
            btnApply.Tag = "dynamic";
            btnApply.Text = "Apply";
            btnApply.Location = new Point(12, 115);
            btnApply.Size = new Size(75, 25);
            ConfigureColorSettingsButton(btnApply);

            Color chosenText = lblTitle.ForeColor;
            Color chosenBack = panelMain.BackColor;

            btnMenuText.Click += (s, ev) =>
            {
                using (var dlg = new ColorDialog())
                {
                    dlg.Color = chosenText;
                    if (dlg.ShowDialog() == DialogResult.OK)
                    {
                        chosenText = dlg.Color;
                    }
                }
            };

            btnMenuBack.Click += (s, ev) =>
            {
                using (var dlg = new ColorDialog())
                {
                    dlg.Color = chosenBack;
                    if (dlg.ShowDialog() == DialogResult.OK)
                    {
                        chosenBack = dlg.Color;
                    }
                }
            };

            btnApply.Click += (s, ev) =>
            {
                var textColor = GetReadableTextColor(chosenBack, chosenText);

                panelMain.BackColor = chosenBack;
                ApplyMenuTextColor(textColor);
                lblTitle.ForeColor = Color.Cyan;
                ApplyColorSettingsButtonColors(textColor);
            };

            panelMain.Controls.Add(btnMenuText);
            panelMain.Controls.Add(btnMenuBack);
            panelMain.Controls.Add(btnApply);

            ApplyMenuTextColor(GetReadableTextColor(panelMain.BackColor, chosenText));
            lblTitle.ForeColor = Color.Cyan;
            ApplyColorSettingsButtonColors(lblTitle.ForeColor);
            ApplyResponsiveLayout();
        }

        private void SetPreferredClientSize(Size size)
        {
            if (WindowState == FormWindowState.Normal)
                ClientSize = size;
        }

        private Rectangle GetContentBounds(int preferredWidth)
        {
            var width = Math.Min(Math.Max(320, panelMain.ClientSize.Width - 48), preferredWidth);
            var left = Math.Max(12, (panelMain.ClientSize.Width - width) / 2);
            return new Rectangle(left, 28, width, Math.Max(220, panelMain.ClientSize.Height - 48));
        }

        private void LayoutHeader(Rectangle bounds)
        {
            lblTitle.Location = new Point(bounds.Left, bounds.Top);
            lblContent.Location = new Point(bounds.Left, bounds.Top + 36);
            lblContent.MaximumSize = new Size(bounds.Width, 0);
        }

        private void LayoutCreditControls(Rectangle bounds)
        {
            LayoutHeader(bounds);
            lblTotal.Location = new Point(bounds.Right - 150, bounds.Top + 4);
            lblTotalValue.Location = new Point(lblTotal.Right + 8, lblTotal.Top);
            lblPlatinum.Location = new Point(bounds.Right - 170, bounds.Top + 4);
            lblPlatinumValue.Location = new Point(lblPlatinum.Right + 8, lblPlatinum.Top);

            textBox1.Location = new Point(bounds.Left, bounds.Top + 74);
            textBox1.Width = Math.Min(180, Math.Max(120, bounds.Width - 270));
            button1.Location = new Point(textBox1.Right + 8, textBox1.Top);
            button2.Location = new Point(button1.Right + 8, textBox1.Top);
            button3.Location = new Point(button2.Right + 8, textBox1.Top);
        }

        private void ApplyResponsiveLayout()
        {
            if (panelMain.ClientSize.Width <= 0 || panelMain.ClientSize.Height <= 0)
                return;

            switch (currentView)
            {
                case ScreenView.Title:
                    LayoutTitleScreen();
                    break;
                case ScreenView.Inventory:
                    LayoutInventoryScreen();
                    break;
                case ScreenView.Events:
                    LayoutEventsScreen();
                    break;
                case ScreenView.Home:
                case ScreenView.Platinum:
                    LayoutCreditControls(GetContentBounds(720));
                    break;
                case ScreenView.Music:
                    LayoutHeader(GetContentBounds(720));
                    foreach (var label in panelMain.Controls.OfType<Label>().Where(c => c.Tag?.ToString() == "dynamic"))
                    {
                        label.Location = new Point(
                            panelMain.ClientSize.Width - label.PreferredWidth - 18,
                            panelMain.ClientSize.Height - label.PreferredHeight - 18);
                    }
                    break;
                case ScreenView.Settings:
                    LayoutSettingsScreen();
                    break;
            }
        }

        private void LayoutTitleScreen()
        {
            var bounds = GetContentBounds(560);
            var centerX = bounds.Left + bounds.Width / 2;
            var startY = Math.Max(48, (panelMain.ClientSize.Height - 210) / 2);

            lblTitle.Location = new Point(centerX - lblTitle.PreferredWidth / 2, startY);
            lblContent.Location = new Point(bounds.Left, startY + 54);

            var buttons = panelMain.Controls.OfType<Button>().Where(b => b.Tag?.ToString() == "dynamic").ToList();
            var enterButton = buttons.FirstOrDefault(b => b.Text == "Enter");
            var customizeButton = buttons.FirstOrDefault(b => b.Text == "Customize Colors");
            var textColorButton = buttons.FirstOrDefault(b => b.Text == "Text Color");
            var backgroundColorButton = buttons.FirstOrDefault(b => b.Text == "Background");

            if (enterButton != null)
                enterButton.Location = new Point(centerX - enterButton.Width / 2, startY + 82);
            if (customizeButton != null)
                customizeButton.Location = new Point(centerX - customizeButton.Width / 2, startY + 128);
            if (textColorButton != null && backgroundColorButton != null)
            {
                var totalWidth = textColorButton.Width + 10 + backgroundColorButton.Width;
                textColorButton.Location = new Point(centerX - totalWidth / 2, startY + 170);
                backgroundColorButton.Location = new Point(textColorButton.Right + 10, textColorButton.Top);
            }

            var titleInstructionLabel = panelMain.Controls.OfType<Label>()
                .FirstOrDefault(l => l.Name == "lblTitleInstruction");
            if (titleInstructionLabel != null)
            {
                titleInstructionLabel.MaximumSize = new Size(Math.Min(260, Math.Max(120, panelMain.ClientSize.Width - 24)), 0);
                titleInstructionLabel.Location = new Point(
                    panelMain.ClientSize.Width - titleInstructionLabel.PreferredWidth - 12,
                    panelMain.ClientSize.Height - titleInstructionLabel.PreferredHeight - 12);
            }
        }

        private void LayoutEventsScreen()
        {
            var bounds = GetContentBounds(860);
            LayoutHeader(bounds);

            var listView = panelMain.Controls.OfType<ListView>().FirstOrDefault(c => c.Tag?.ToString() == "dynamic");
            if (listView != null)
            {
                listView.Location = new Point(bounds.Left, bounds.Top + 76);
                listView.Size = new Size(bounds.Width, Math.Min(360, Math.Max(150, panelMain.ClientSize.Height - bounds.Top - 150)));
                if (listView.Columns.Count >= 3)
                {
                    listView.Columns[0].Width = Math.Max(220, bounds.Width / 3);
                    listView.Columns[1].Width = 120;
                    listView.Columns[2].Width = Math.Max(220, bounds.Width - listView.Columns[0].Width - listView.Columns[1].Width - 8);
                }
            }

            var buttons = panelMain.Controls.OfType<Button>().Where(b => b.Tag?.ToString() == "dynamic").ToList();
            var detailsButton = buttons.FirstOrDefault(b => b.Text == "View Details");
            var joinButton = buttons.FirstOrDefault(b => b.Text == "Join");
            var buttonY = (listView?.Bottom ?? bounds.Top + 230) + 12;

            if (detailsButton != null)
                detailsButton.Location = new Point(bounds.Left, buttonY);
            if (joinButton != null && detailsButton != null)
                joinButton.Location = new Point(detailsButton.Right + 8, buttonY);
        }

        private void LayoutInventoryScreen()
        {
            var bounds = GetContentBounds(980);
            LayoutHeader(bounds);

            var gap = 16;
            var columnWidth = Math.Max(150, (bounds.Width - gap * 3) / 4);
            var listHeight = Math.Min(230, Math.Max(112, panelMain.ClientSize.Height - bounds.Top - 210));
            var modsWidth = Math.Max(96, Math.Min(112, columnWidth / 2));
            var itemListWidth = Math.Max(104, columnWidth - modsWidth - 10);
            var top = bounds.Top + 76;

            LayoutInventorySection(lblMods, listBoxMods, textBoxModName, buttonAddMod, buttonRemoveMod, new Point(bounds.Left, top), itemListWidth, listHeight);
            LayoutInventorySection(lblWeapons, listBoxWeapons, textBoxWeaponName, buttonAddWeapon, buttonRemoveWeapon, new Point(bounds.Left + (columnWidth + gap), top), itemListWidth, listHeight);
            LayoutInventorySection(lblMelee, listBoxMelee, textBoxMeleeName, buttonAddMelee, buttonRemoveMelee, new Point(bounds.Left + (columnWidth + gap) * 2, top), itemListWidth, listHeight);
            LayoutInventorySection(lblWarframes, listBoxWarframes, textBoxWarframeName, buttonAddWarframe, buttonRemoveWarframe, new Point(bounds.Left + (columnWidth + gap) * 3, top), itemListWidth, listHeight);

            var modLabels = panelMain.Controls.OfType<Label>()
                .Where(c => c.Tag?.ToString() == "dynamic" && c.Text == "Mods")
                .ToList();
            var modLists = panelMain.Controls.OfType<ListBox>()
                .Where(c => c.Tag?.ToString() == "dynamic" && c != listBoxMods && c != listBoxWeapons && c != listBoxMelee && c != listBoxWarframes)
                .ToList();

            for (var i = 0; i < Math.Min(4, Math.Min(modLabels.Count, modLists.Count)); i++)
            {
                var x = bounds.Left + (columnWidth + gap) * i + itemListWidth + 10;
                var textBox = new[] { textBoxPrimaryModName, textBoxSecondaryModName, textBoxMeleeModName, textBoxWarframeModName }[i];
                var addButton = new[] { buttonAddPrimaryMod, buttonAddSecondaryMod, buttonAddMeleeMod, buttonAddWarframeMod }[i];
                var removeButton = new[] { buttonRemovePrimaryMod, buttonRemoveSecondaryMod, buttonRemoveMeleeMod, buttonRemoveWarframeMod }[i];
                LayoutModSection(modLabels[i], modLists[i], textBox, addButton, removeButton, new Point(x, top), modsWidth, listHeight);
            }
        }

        private void LayoutInventorySection(Label label, ListBox listBox, TextBox textBox, Button addButton, Button removeButton, Point origin, int listWidth, int listHeight)
        {
            label.Location = origin;
            listBox.Location = new Point(origin.X, origin.Y + 22);
            listBox.Size = new Size(listWidth, listHeight);
            textBox.Location = new Point(origin.X, listBox.Bottom + 8);
            textBox.Width = listWidth;
            LayoutButtonPair(addButton, removeButton, origin.X, textBox.Bottom + 8, listWidth);
        }

        private void LayoutModSection(Label label, ListBox listBox, TextBox textBox, Button addButton, Button removeButton, Point origin, int listWidth, int listHeight)
        {
            label.Location = origin;
            listBox.Location = new Point(origin.X, origin.Y + 22);
            listBox.Size = new Size(listWidth, listHeight);
            textBox.Location = new Point(origin.X, listBox.Bottom + 8);
            textBox.Width = listWidth;
            LayoutButtonPair(addButton, removeButton, origin.X, textBox.Bottom + 8, listWidth);
        }

        private void LayoutButtonPair(Button addButton, Button removeButton, int x, int y, int totalWidth)
        {
            var gap = 8;
            var buttonWidth = (totalWidth - gap) / 2;

            addButton.Location = new Point(x, y);
            addButton.Width = buttonWidth;
            removeButton.Location = new Point(x + buttonWidth + gap, y);
            removeButton.Width = totalWidth - buttonWidth - gap;
        }

        private void LayoutSettingsScreen()
        {
            var bounds = GetContentBounds(720);
            LayoutHeader(bounds);

            var buttons = panelMain.Controls.OfType<Button>().Where(b => b.Tag?.ToString() == "dynamic").ToList();
            var menuTextButton = buttons.FirstOrDefault(b => b.Text == "Menu Text Color");
            var menuBackButton = buttons.FirstOrDefault(b => b.Text == "Menu Background");
            var applyButton = buttons.FirstOrDefault(b => b.Text == "Apply");

            if (menuTextButton != null)
                menuTextButton.Location = new Point(bounds.Left, bounds.Top + 76);
            if (menuBackButton != null && menuTextButton != null)
                menuBackButton.Location = new Point(menuTextButton.Right + 8, menuTextButton.Top);
            if (applyButton != null)
                applyButton.Location = new Point(bounds.Left, bounds.Top + 112);
        }

        private void ToggleThemeToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            if (panelMain.BackColor.R < 30)
            {
                panelMain.BackColor = Color.WhiteSmoke;
                ApplyMenuTextColor(Color.Black);
            }
            else
            {
                panelMain.BackColor = Color.Black;
                ApplyMenuTextColor(Color.White);
            }
        }

        private Color GetReadableTextColor(Color backgroundColor, Color selectedTextColor)
        {
            if (backgroundColor.R <= 5 && backgroundColor.G <= 5 && backgroundColor.B <= 5)
                return Color.White;

            if (backgroundColor.R >= 250 && backgroundColor.G >= 250 && backgroundColor.B >= 250)
                return Color.Black;

            return selectedTextColor;
        }

        private void ApplyMenuTextColor(Color textColor)
        {
            lblTitle.BackColor = Color.Transparent;
            lblContent.BackColor = Color.Transparent;
            lblTotal.BackColor = Color.Transparent;

            lblTitle.ForeColor = textColor;
            lblContent.ForeColor = textColor;
            lblTotal.ForeColor = textColor;

            if (lblTotalValue != null) lblTotalValue.ForeColor = textColor;
            if (lblPlatinum != null) lblPlatinum.ForeColor = textColor;
            if (lblPlatinumValue != null) lblPlatinumValue.ForeColor = textColor;
        }

        private void ConfigureColorSettingsButton(Button button)
        {
            button.UseVisualStyleBackColor = false;
            button.FlatStyle = FlatStyle.Standard;
            button.BackColor = Color.WhiteSmoke;
            button.ForeColor = Color.Black;
        }

        private void ConfigureInventoryButton(Button button)
        {
            button.UseVisualStyleBackColor = false;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = Color.FromArgb(60, 190, 210);
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(31, 56, 66);
            button.FlatAppearance.MouseDownBackColor = Color.FromArgb(47, 91, 104);
            button.BackColor = Color.FromArgb(18, 34, 42);
            button.ForeColor = Color.WhiteSmoke;
        }

        private void ApplyColorSettingsButtonColors(Color pageTextColor)
        {
            foreach (var button in panelMain.Controls.OfType<Button>().Where(b => b.Tag?.ToString() == "dynamic"))
            {
                button.UseVisualStyleBackColor = false;
                button.BackColor = pageTextColor == Color.Black ? Color.WhiteSmoke : Color.FromArgb(35, 35, 35);
                button.ForeColor = pageTextColor == Color.Black ? Color.Black : Color.White;
            }
        }

        private void ClearDynamicControls()
        {
            var toRemove = panelMain.Controls.Cast<Control>().Where(c => c.Tag?.ToString() == "dynamic").ToList();
            foreach (var c in toRemove) panelMain.Controls.Remove(c);
        }

        private void ShowCreditsControls(bool show)
        {
            textBox1.Visible = show;
            button1.Visible = show;
            button2.Visible = show;
            button3.Visible = show;
            lblTotal.Visible = show;
            if (lblTotalValue != null) lblTotalValue.Visible = show;
            // when showing credit controls, ensure platinum controls are hidden
            if (panelPlatinum != null) panelPlatinum.Visible = false;
            if (show) UpdateTotalLabel();
        }

        private void ButtonAddPlatinum_Click(object? sender, EventArgs e)
        {
            if (int.TryParse(textBoxPlatinum.Text.Trim(), out int p) && p >= 0)
            {
                totalPlatinum += p;
                if (lblPlatinumValue != null) lblPlatinumValue.Text = totalPlatinum.ToString();
            }
            else
            {
                MessageBox.Show("Enter a valid platinum amount.", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ButtonSubPlatinum_Click(object? sender, EventArgs e)
        {
            if (int.TryParse(textBoxPlatinum.Text.Trim(), out int p) && p >= 0)
            {
                if (p <= totalPlatinum)
                {
                    totalPlatinum -= p;
                    if (lblPlatinumValue != null) lblPlatinumValue.Text = totalPlatinum.ToString();
                }
                else
                {
                    MessageBox.Show("Not enough platinum.", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Enter a valid platinum amount.", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ButtonResetPlatinum_Click(object? sender, EventArgs e)
        {
            totalPlatinum = 0;
            if (lblPlatinumValue != null) lblPlatinumValue.Text = totalPlatinum.ToString();
        }

        private void ButtonAddMod_Click(object? sender, EventArgs e)
        {
            var name = textBoxModName.Text.Trim();
            if (!string.IsNullOrEmpty(name))
            {
                listBoxMods.Items.Add(name);
                textBoxModName.Clear();
                SaveInventory();
            }
        }

        private void ButtonRemoveMod_Click(object? sender, EventArgs e)
        {
            if (listBoxMods.SelectedItem != null)
            {
                listBoxMods.Items.Remove(listBoxMods.SelectedItem);
                SaveInventory();
            }
        }

        private void ButtonAddWeapon_Click(object? sender, EventArgs e)
        {
            var name = textBoxWeaponName.Text.Trim();
            if (!string.IsNullOrEmpty(name))
            {
                listBoxWeapons.Items.Add(name);
                textBoxWeaponName.Clear();
                SaveInventory();
            }
        }

        private void ButtonRemoveWeapon_Click(object? sender, EventArgs e)
        {
            if (listBoxWeapons.SelectedItem != null)
            {
                listBoxWeapons.Items.Remove(listBoxWeapons.SelectedItem);
                SaveInventory();
            }
        }

        private void ButtonAddMelee_Click(object? sender, EventArgs e)
        {
            var name = textBoxMeleeName.Text.Trim();
            if (!string.IsNullOrEmpty(name))
            {
                listBoxMelee.Items.Add(name);
                textBoxMeleeName.Clear();
                SaveInventory();
            }
        }

        private void ButtonRemoveMelee_Click(object? sender, EventArgs e)
        {
            if (listBoxMelee.SelectedItem != null)
            {
                listBoxMelee.Items.Remove(listBoxMelee.SelectedItem);
                SaveInventory();
            }
        }

        private void ButtonAddWarframe_Click(object? sender, EventArgs e)
        {
            var name = textBoxWarframeName.Text.Trim();
            if (!string.IsNullOrEmpty(name))
            {
                listBoxWarframes.Items.Add(name);
                textBoxWarframeName.Clear();
                SaveInventory();
            }
        }

        private void ButtonRemoveWarframe_Click(object? sender, EventArgs e)
        {
            if (listBoxWarframes.SelectedItem != null)
            {
                listBoxWarframes.Items.Remove(listBoxWarframes.SelectedItem);
                SaveInventory();
            }
        }

        private void AddModToList(ListBox listBox, TextBox textBox)
        {
            var name = textBox.Text.Trim();
            if (string.IsNullOrEmpty(name))
                return;

            listBox.Items.Add(name);
            textBox.Clear();
            SaveInventory();
        }

        private void RemoveSelectedMod(ListBox listBox)
        {
            if (listBox.SelectedItem == null)
                return;

            listBox.Items.Remove(listBox.SelectedItem);
            SaveInventory();
        }

        private void LoadInventory()
        {
            if (!File.Exists(inventorySavePath))
            {
                SaveInventory();
                return;
            }

            try
            {
                var json = File.ReadAllText(inventorySavePath);
                var inventory = JsonSerializer.Deserialize<InventorySaveData>(json);
                if (inventory == null) return;

                LoadListBoxItems(listBoxMods, inventory.Primary);
                LoadListBoxItems(listBoxWeapons, inventory.Secondary);
                LoadListBoxItems(listBoxMelee, inventory.Melee);
                LoadListBoxItems(listBoxWarframes, inventory.Warframes);
                LoadListBoxItems(listBoxPrimaryMods, inventory.PrimaryMods);
                LoadListBoxItems(listBoxSecondaryMods, inventory.SecondaryMods);
                LoadListBoxItems(listBoxMeleeMods, inventory.MeleeMods);
                LoadListBoxItems(listBoxWarframeMods, inventory.WarframeMods);
            }
            catch
            {
                MessageBox.Show("Inventory save could not be loaded.", "Inventory Save", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void SaveInventory()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(inventorySavePath)!);

                var inventory = new InventorySaveData
                {
                    Primary = GetListBoxItems(listBoxMods),
                    Secondary = GetListBoxItems(listBoxWeapons),
                    Melee = GetListBoxItems(listBoxMelee),
                    Warframes = GetListBoxItems(listBoxWarframes),
                    PrimaryMods = GetListBoxItems(listBoxPrimaryMods),
                    SecondaryMods = GetListBoxItems(listBoxSecondaryMods),
                    MeleeMods = GetListBoxItems(listBoxMeleeMods),
                    WarframeMods = GetListBoxItems(listBoxWarframeMods)
                };

                var json = JsonSerializer.Serialize(inventory, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(inventorySavePath, json);
            }
            catch
            {
                MessageBox.Show("Inventory save could not be updated.", "Inventory Save", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadListBoxItems(ListBox listBox, List<string>? items)
        {
            listBox.Items.Clear();

            if (items == null) return;

            foreach (var item in items.Where(i => !string.IsNullOrWhiteSpace(i)))
                listBox.Items.Add(item);
        }

        private List<string> GetListBoxItems(ListBox listBox)
        {
            return listBox.Items.Cast<object>().Select(item => item.ToString() ?? string.Empty).ToList();
        }

        private class InventorySaveData
        {
            public List<string> Primary { get; set; } = new List<string>();
            public List<string> Secondary { get; set; } = new List<string>();
            public List<string> Melee { get; set; } = new List<string>();
            public List<string> Warframes { get; set; } = new List<string>();
            public List<string> PrimaryMods { get; set; } = new List<string>();
            public List<string> SecondaryMods { get; set; } = new List<string>();
            public List<string> MeleeMods { get; set; } = new List<string>();
            public List<string> WarframeMods { get; set; } = new List<string>();
        }

        private bool TryGetAmount(out int amount)
        {
            amount = 0;
            var text = textBox1?.Text?.Trim();
            if (string.IsNullOrEmpty(text))
            {
                MessageBox.Show("Enter an amount first.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            if (!int.TryParse(text, out amount) || amount < 0)
            {
                MessageBox.Show("Please enter a valid non-negative whole number.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void UpdateTotalLabel()
        {
            if (lblTotalValue != null)
                lblTotalValue.Text = totalCredits.ToString();
        }

        private void Form1_Load(object sender, EventArgs e)
        {





        }
    }
}
