using System;
using System.Windows.Forms;
using System.Drawing;

namespace Project_4
{
    partial class Form1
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
            menuStrip1 = new MenuStrip();
            homeToolStripMenuItem = new ToolStripMenuItem();
            eventsToolStripMenuItem = new ToolStripMenuItem();
            musicToolStripMenuItem = new ToolStripMenuItem();
            platinumToolStripMenuItem = new ToolStripMenuItem();
            inventoryToolStripMenuItem = new ToolStripMenuItem();
            colorSettingsToolStripMenuItem = new ToolStripMenuItem();
            toggleThemeToolStripMenuItem = new ToolStripMenuItem();
            marketToolStripMenuItem = new ToolStripMenuItem();
            settingsToolStripMenuItem = new ToolStripMenuItem();
            lblTotal = new Label();
            textBox1 = new TextBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            panelMain = new Panel();
            lblTitle = new Label();
            lblContent = new Label();
            lblTotalValue = new Label();
            lblPlatinum = new Label();
            lblPlatinumValue = new Label();
            panelPlatinum = new Panel();
            textBoxPlatinum = new TextBox();
            buttonAddPlatinum = new Button();
            buttonSubPlatinum = new Button();
            buttonResetPlatinum = new Button();
            lblMods = new Label();
            listBoxMods = new ListBox();
            textBoxModName = new TextBox();
            buttonAddMod = new Button();
            buttonRemoveMod = new Button();
            lblWeapons = new Label();
            listBoxWeapons = new ListBox();
            textBoxWeaponName = new TextBox();
            buttonAddWeapon = new Button();
            buttonRemoveWeapon = new Button();
            lblWarframes = new Label();
            listBoxWarframes = new ListBox();
            textBoxWarframeName = new TextBox();
            buttonAddWarframe = new Button();
            buttonRemoveWarframe = new Button();
            menuStrip1.SuspendLayout();
            panelMain.SuspendLayout();
            panelPlatinum.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { homeToolStripMenuItem, eventsToolStripMenuItem, musicToolStripMenuItem, platinumToolStripMenuItem, inventoryToolStripMenuItem, colorSettingsToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(560, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // homeToolStripMenuItem
            // 
            homeToolStripMenuItem.Name = "homeToolStripMenuItem";
            homeToolStripMenuItem.Size = new Size(52, 20);
            homeToolStripMenuItem.Text = "Home";
            // 
            // eventsToolStripMenuItem
            // 
            eventsToolStripMenuItem.Name = "eventsToolStripMenuItem";
            eventsToolStripMenuItem.Size = new Size(53, 20);
            eventsToolStripMenuItem.Text = "Events";
            // 
            // musicToolStripMenuItem
            // 
            musicToolStripMenuItem.Name = "musicToolStripMenuItem";
            musicToolStripMenuItem.Size = new Size(51, 20);
            musicToolStripMenuItem.Text = "Music";
            // 
            // platinumToolStripMenuItem
            // 
            platinumToolStripMenuItem.Name = "platinumToolStripMenuItem";
            platinumToolStripMenuItem.Size = new Size(67, 20);
            platinumToolStripMenuItem.Text = "Platinum";
            // 
            // inventoryToolStripMenuItem
            // 
            inventoryToolStripMenuItem.Name = "inventoryToolStripMenuItem";
            inventoryToolStripMenuItem.Size = new Size(69, 20);
            inventoryToolStripMenuItem.Text = "Inventory";
            // 
            // colorSettingsToolStripMenuItem
            // 
            colorSettingsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { toggleThemeToolStripMenuItem });
            colorSettingsToolStripMenuItem.Name = "colorSettingsToolStripMenuItem";
            colorSettingsToolStripMenuItem.Size = new Size(112, 20);
            colorSettingsToolStripMenuItem.Text = "Customize Colors";
            colorSettingsToolStripMenuItem.Click += SettingsToolStripMenuItem_Click;
            // 
            // toggleThemeToolStripMenuItem
            // 
            toggleThemeToolStripMenuItem.Name = "toggleThemeToolStripMenuItem";
            toggleThemeToolStripMenuItem.Size = new Size(150, 22);
            toggleThemeToolStripMenuItem.Text = "Toggle Theme";
            // 
            // marketToolStripMenuItem
            // 
            marketToolStripMenuItem.Name = "marketToolStripMenuItem";
            marketToolStripMenuItem.Size = new Size(32, 19);
            // 
            // settingsToolStripMenuItem
            // 
            settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            settingsToolStripMenuItem.Size = new Size(32, 19);
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.ForeColor = Color.Cyan;
            lblTotal.Location = new Point(220, 12);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(47, 15);
            lblTotal.TabIndex = 2;
            lblTotal.Text = "Credits:";
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.FromArgb(24, 28, 32);
            textBox1.ForeColor = Color.WhiteSmoke;
            textBox1.Location = new Point(12, 80);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Amount";
            textBox1.Size = new Size(120, 23);
            textBox1.TabIndex = 3;
            // 
            // button1
            // 
            button1.Location = new Point(140, 80);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 4;
            button1.Text = "Add";
            button1.UseVisualStyleBackColor = true;
            button1.Visible = false;
            // 
            // button2
            // 
            button2.Location = new Point(220, 80);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 5;
            button2.Text = "Subtract";
            button2.UseVisualStyleBackColor = true;
            button2.Visible = false;
            // 
            // button3
            // 
            button3.Location = new Point(300, 80);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 6;
            button3.Text = "Reset";
            button3.UseVisualStyleBackColor = true;
            button3.Visible = false;
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.FromArgb(12, 18, 24);
            panelMain.Controls.Add(lblTitle);
            panelMain.Controls.Add(lblContent);
            panelMain.Controls.Add(lblTotal);
            panelMain.Controls.Add(lblTotalValue);
            panelMain.Controls.Add(lblPlatinum);
            panelMain.Controls.Add(lblPlatinumValue);
            panelMain.Controls.Add(textBox1);
            panelMain.Controls.Add(button1);
            panelMain.Controls.Add(button2);
            panelMain.Controls.Add(button3);
            panelMain.Controls.Add(panelPlatinum);
            // Fill available client area so layout scales when the form is maximized
            panelMain.Dock = DockStyle.Fill;
            panelMain.Name = "panelMain";
            panelMain.Padding = new Padding(8);
            panelMain.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.Cyan;
            lblTitle.Location = new Point(12, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(180, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "WARFRAME MENU";
            // 
            // lblContent
            // 
            lblContent.AutoSize = true;
            lblContent.ForeColor = Color.WhiteSmoke;
            lblContent.Location = new Point(12, 48);
            lblContent.Name = "lblContent";
            lblContent.Size = new Size(189, 15);
            lblContent.TabIndex = 1;
            lblContent.Text = "Select a menu item to view details.";
            // 
            // lblTotalValue
            // 
            lblTotalValue.AutoSize = true;
            lblTotalValue.ForeColor = Color.White;
            lblTotalValue.Location = new Point(280, 12);
            lblTotalValue.Name = "lblTotalValue";
            lblTotalValue.Size = new Size(13, 15);
            lblTotalValue.TabIndex = 3;
            lblTotalValue.Text = "0";
            // 
            // lblPlatinum
            // 
            lblPlatinum.AutoSize = true;
            lblPlatinum.ForeColor = Color.White;
            lblPlatinum.Location = new Point(308, 12);
            lblPlatinum.Name = "lblPlatinum";
            lblPlatinum.Size = new Size(58, 15);
            lblPlatinum.TabIndex = 7;
            lblPlatinum.Text = "Platinum:";
            // 
            // lblPlatinumValue
            // 
            lblPlatinumValue.AutoSize = true;
            lblPlatinumValue.ForeColor = Color.White;
            lblPlatinumValue.Location = new Point(375, 12);
            lblPlatinumValue.Name = "lblPlatinumValue";
            lblPlatinumValue.Size = new Size(13, 15);
            lblPlatinumValue.TabIndex = 8;
            lblPlatinumValue.Text = "0";
            // 
            // panelPlatinum
            // 
            panelPlatinum.BackColor = Color.Transparent;
            panelPlatinum.Controls.Add(textBoxPlatinum);
            panelPlatinum.Controls.Add(buttonAddPlatinum);
            panelPlatinum.Controls.Add(buttonSubPlatinum);
            panelPlatinum.Controls.Add(buttonResetPlatinum);
            panelPlatinum.Location = new Point(12, 80);
            panelPlatinum.Name = "panelPlatinum";
            panelPlatinum.Size = new Size(360, 60);
            panelPlatinum.TabIndex = 9;
            panelPlatinum.Visible = false;
            // 
            // textBoxPlatinum
            // 
            textBoxPlatinum.BackColor = Color.FromArgb(24, 28, 32);
            textBoxPlatinum.ForeColor = Color.WhiteSmoke;
            textBoxPlatinum.Location = new Point(0, 0);
            textBoxPlatinum.Name = "textBoxPlatinum";
            textBoxPlatinum.PlaceholderText = "Amount";
            textBoxPlatinum.Size = new Size(120, 23);
            textBoxPlatinum.TabIndex = 8;
            textBoxPlatinum.Visible = false;
            // 
            // buttonAddPlatinum
            // 
            buttonAddPlatinum.Location = new Point(128, 0);
            buttonAddPlatinum.Name = "buttonAddPlatinum";
            buttonAddPlatinum.Size = new Size(75, 23);
            buttonAddPlatinum.TabIndex = 9;
            buttonAddPlatinum.Text = "Add";
            buttonAddPlatinum.UseVisualStyleBackColor = true;
            buttonAddPlatinum.Visible = false;
            // 
            // buttonSubPlatinum
            // 
            buttonSubPlatinum.Location = new Point(208, 0);
            buttonSubPlatinum.Name = "buttonSubPlatinum";
            buttonSubPlatinum.Size = new Size(75, 23);
            buttonSubPlatinum.TabIndex = 10;
            buttonSubPlatinum.Text = "Subtract";
            buttonSubPlatinum.UseVisualStyleBackColor = true;
            buttonSubPlatinum.Visible = false;
            // 
            // buttonResetPlatinum
            // 
            buttonResetPlatinum.Location = new Point(288, 0);
            buttonResetPlatinum.Name = "buttonResetPlatinum";
            buttonResetPlatinum.Size = new Size(75, 23);
            buttonResetPlatinum.TabIndex = 11;
            buttonResetPlatinum.Text = "Reset";
            buttonResetPlatinum.UseVisualStyleBackColor = true;
            buttonResetPlatinum.Visible = false;
            // 
            // lblMods
            // 
            lblMods.AutoSize = true;
            lblMods.ForeColor = Color.WhiteSmoke;
            lblMods.Location = new Point(12, 160);
            lblMods.Name = "lblMods";
            lblMods.Size = new Size(36, 15);
            lblMods.TabIndex = 11;
            lblMods.Text = "Mods";
            // 
            // listBoxMods
            // 
            listBoxMods.BackColor = Color.FromArgb(20, 24, 28);
            listBoxMods.ForeColor = Color.WhiteSmoke;
            listBoxMods.Location = new Point(12, 180);
            listBoxMods.Name = "listBoxMods";
            listBoxMods.Size = new Size(200, 100);
            listBoxMods.TabIndex = 12;
            // 
            // textBoxModName
            // 
            textBoxModName.Location = new Point(220, 180);
            textBoxModName.Name = "textBoxModName";
            textBoxModName.PlaceholderText = "Mod name";
            textBoxModName.Size = new Size(140, 23);
            textBoxModName.TabIndex = 13;
            // 
            // buttonAddMod
            // 
            buttonAddMod.Location = new Point(220, 210);
            buttonAddMod.Name = "buttonAddMod";
            buttonAddMod.Size = new Size(65, 23);
            buttonAddMod.TabIndex = 14;
            buttonAddMod.Text = "Add";
            buttonAddMod.UseVisualStyleBackColor = true;
            buttonAddMod.Visible = false;
            // 
            // buttonRemoveMod
            // 
            buttonRemoveMod.Location = new Point(295, 210);
            buttonRemoveMod.Name = "buttonRemoveMod";
            buttonRemoveMod.Size = new Size(65, 23);
            buttonRemoveMod.TabIndex = 15;
            buttonRemoveMod.Text = "Remove";
            buttonRemoveMod.UseVisualStyleBackColor = true;
            buttonRemoveMod.Visible = false;
            // 
            // lblWeapons
            // 
            lblWeapons.AutoSize = true;
            lblWeapons.ForeColor = Color.WhiteSmoke;
            lblWeapons.Location = new Point(360, 160);
            lblWeapons.Name = "lblWeapons";
            lblWeapons.Size = new Size(54, 15);
            lblWeapons.TabIndex = 16;
            lblWeapons.Text = "Weapons";
            // 
            // listBoxWeapons
            // 
            listBoxWeapons.BackColor = Color.FromArgb(20, 24, 28);
            listBoxWeapons.ForeColor = Color.WhiteSmoke;
            listBoxWeapons.Location = new Point(360, 180);
            listBoxWeapons.Name = "listBoxWeapons";
            listBoxWeapons.Size = new Size(160, 100);
            listBoxWeapons.TabIndex = 17;
            // 
            // textBoxWeaponName
            // 
            textBoxWeaponName.Location = new Point(360, 290);
            textBoxWeaponName.Name = "textBoxWeaponName";
            textBoxWeaponName.PlaceholderText = "Weapon name";
            textBoxWeaponName.Size = new Size(100, 23);
            textBoxWeaponName.TabIndex = 18;
            // 
            // buttonAddWeapon
            // 
            buttonAddWeapon.Location = new Point(465, 290);
            buttonAddWeapon.Name = "buttonAddWeapon";
            buttonAddWeapon.Size = new Size(55, 23);
            buttonAddWeapon.TabIndex = 19;
            buttonAddWeapon.Text = "Add";
            buttonAddWeapon.UseVisualStyleBackColor = true;
            buttonAddWeapon.Visible = false;
            // 
            // buttonRemoveWeapon
            // 
            buttonRemoveWeapon.Location = new Point(360, 320);
            buttonRemoveWeapon.Name = "buttonRemoveWeapon";
            buttonRemoveWeapon.Size = new Size(75, 23);
            buttonRemoveWeapon.TabIndex = 20;
            buttonRemoveWeapon.Text = "Remove";
            buttonRemoveWeapon.UseVisualStyleBackColor = true;
            buttonRemoveWeapon.Visible = false;
            // 
            // lblWarframes
            // 
            lblWarframes.AutoSize = true;
            lblWarframes.ForeColor = Color.WhiteSmoke;
            lblWarframes.Location = new Point(220, 260);
            lblWarframes.Name = "lblWarframes";
            lblWarframes.Size = new Size(64, 15);
            lblWarframes.TabIndex = 21;
            lblWarframes.Text = "Warframes";
            // 
            // listBoxWarframes
            // 
            listBoxWarframes.BackColor = Color.FromArgb(20, 24, 28);
            listBoxWarframes.ForeColor = Color.WhiteSmoke;
            listBoxWarframes.Location = new Point(220, 280);
            listBoxWarframes.Name = "listBoxWarframes";
            listBoxWarframes.Size = new Size(120, 100);
            listBoxWarframes.TabIndex = 22;
            // 
            // textBoxWarframeName
            // 
            textBoxWarframeName.Location = new Point(350, 280);
            textBoxWarframeName.Name = "textBoxWarframeName";
            textBoxWarframeName.PlaceholderText = "Warframe name";
            textBoxWarframeName.Size = new Size(100, 23);
            textBoxWarframeName.TabIndex = 23;
            // 
            // buttonAddWarframe
            // 
            buttonAddWarframe.Location = new Point(350, 310);
            buttonAddWarframe.Name = "buttonAddWarframe";
            buttonAddWarframe.Size = new Size(55, 23);
            buttonAddWarframe.TabIndex = 24;
            buttonAddWarframe.Text = "Add";
            buttonAddWarframe.UseVisualStyleBackColor = true;
            buttonAddWarframe.Visible = false;
            // 
            // buttonRemoveWarframe
            // 
            buttonRemoveWarframe.Location = new Point(410, 310);
            buttonRemoveWarframe.Name = "buttonRemoveWarframe";
            buttonRemoveWarframe.Size = new Size(75, 23);
            buttonRemoveWarframe.TabIndex = 25;
            buttonRemoveWarframe.Text = "Remove";
            buttonRemoveWarframe.UseVisualStyleBackColor = true;
            buttonRemoveWarframe.Visible = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(560, 320);
            Controls.Add(panelMain);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            Name = "Form1";
            Text = "Warframe Menu";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panelMain.ResumeLayout(false);
            panelMain.PerformLayout();
            panelPlatinum.ResumeLayout(false);
            panelPlatinum.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem homeToolStripMenuItem;
        // clan menu removed
        private ToolStripMenuItem marketToolStripMenuItem;
        private ToolStripMenuItem eventsToolStripMenuItem;
        private ToolStripMenuItem settingsToolStripMenuItem;
        private ToolStripMenuItem colorSettingsToolStripMenuItem;
        private ToolStripMenuItem toggleThemeToolStripMenuItem;
        private Panel panelMain;
        private Label lblTitle;
        private Label lblContent;
        private Label lblTotal;
        private Label lblTotalValue;
        // color customization menu item added dynamically
        // pictureCredits removed
        private TextBox textBox1;
        private Button button1;
        private Button button2;
        private Button button3;
        private Label lblPlatinum;
        private Label lblPlatinumValue;
        private Panel panelPlatinum;
        private TextBox textBoxPlatinum;
        private Button buttonAddPlatinum;
        private Button buttonSubPlatinum;
        private Button buttonResetPlatinum;
        private Label lblMods;
        private ListBox listBoxMods;
        private TextBox textBoxModName;
        private Button buttonAddMod;
        private Button buttonRemoveMod;
        private Label lblWeapons;
        private ListBox listBoxWeapons;
        private TextBox textBoxWeaponName;
        private Button buttonAddWeapon;
        private Button buttonRemoveWeapon;
        private Label lblWarframes;
        private ListBox listBoxWarframes;
        private TextBox textBoxWarframeName;
        private Button buttonAddWarframe;
        private Button buttonRemoveWarframe;
        private ToolStripMenuItem musicToolStripMenuItem;
        private ToolStripMenuItem platinumToolStripMenuItem;
        private ToolStripMenuItem inventoryToolStripMenuItem;
    }
}
