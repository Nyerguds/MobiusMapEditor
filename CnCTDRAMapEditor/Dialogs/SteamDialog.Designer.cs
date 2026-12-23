//
// Copyright 2020 Electronic Arts Inc.
//
// The Command & Conquer Map Editor and corresponding source code is free
// software: you can redistribute it and/or modify it under the terms of
// the GNU General Public License as published by the Free Software Foundation,
// either version 3 of the License, or (at your option) any later version.
//
// The Command & Conquer Map Editor and corresponding source code is distributed
// in the hope that it will be useful, but with permitted additional restrictions
// under Section 7 of the GPL. See the GNU General Public License in LICENSE.TXT
// distributed with this program. You should have received a copy of the
// GNU General Public License along with permitted additional restrictions
// with this program. If not, see https://github.com/electronicarts/CnC_Remastered_Collection
namespace MobiusEditor.Dialogs
{
    partial class SteamDialog
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SteamDialog));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.label2 = new System.Windows.Forms.Label();
            this.lblMapTitle = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnCopyFromMap = new System.Windows.Forms.Button();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.lblMapTitleData = new System.Windows.Forms.Label();
            this.lblSteamTitle = new System.Windows.Forms.Label();
            this.lblVisibility = new System.Windows.Forms.Label();
            this.lblPreview = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.panel4 = new System.Windows.Forms.Panel();
            this.lblvisibilityWarningImage = new System.Windows.Forms.Label();
            this.lblvisibilityWarning = new System.Windows.Forms.Label();
            this.cmbVisibility = new System.Windows.Forms.ComboBox();
            this.btnFromBriefing = new System.Windows.Forms.Button();
            this.lbExtraTags = new System.Windows.Forms.ListBox();
            this.pnlImage = new System.Windows.Forms.Panel();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.btnDefaultPreview = new System.Windows.Forms.Button();
            this.btnPreview = new MobiusEditor.Controls.MenuButton();
            this.previewContextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnGoToSteam = new System.Windows.Forms.Button();
            this.btnPublishMap = new MobiusEditor.Controls.MenuButton();
            this.publicMapContextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.publishAsNewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.linkLabelAgreement = new System.Windows.Forms.LinkLabel();
            this.lblLegal = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.publicMapContextMenuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel2, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.linkLabelAgreement, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.lblLegal, 0, 2);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(734, 484);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel2.ColumnCount = 3;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 67F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.label2, 0, 5);
            this.tableLayoutPanel2.Controls.Add(this.lblMapTitle, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.panel3, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this.lblMapTitleData, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.lblSteamTitle, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.lblVisibility, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.lblPreview, 2, 0);
            this.tableLayoutPanel2.Controls.Add(this.lblDescription, 0, 3);
            this.tableLayoutPanel2.Controls.Add(this.txtDescription, 0, 4);
            this.tableLayoutPanel2.Controls.Add(this.panel4, 1, 2);
            this.tableLayoutPanel2.Controls.Add(this.btnFromBriefing, 1, 3);
            this.tableLayoutPanel2.Controls.Add(this.lbExtraTags, 0, 6);
            this.tableLayoutPanel2.Controls.Add(this.pnlImage, 2, 1);
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel3, 2, 7);
            this.tableLayoutPanel2.Location = new System.Drawing.Point(2, 2);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 7;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(730, 338);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // label2
            // 
            this.tableLayoutPanel2.SetColumnSpan(this.label2, 2);
            this.label2.Location = new System.Drawing.Point(3, 240);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(157, 20);
            this.label2.TabIndex = 52;
            this.label2.Text = "Additional tags:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMapTitle
            // 
            this.lblMapTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMapTitle.Location = new System.Drawing.Point(2, 0);
            this.lblMapTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMapTitle.Name = "lblMapTitle";
            this.lblMapTitle.Size = new System.Drawing.Size(63, 26);
            this.lblMapTitle.TabIndex = 0;
            this.lblMapTitle.Text = "Map Title";
            this.lblMapTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.btnCopyFromMap);
            this.panel3.Controls.Add(this.txtTitle);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(69, 28);
            this.panel3.Margin = new System.Windows.Forms.Padding(2);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(327, 22);
            this.panel3.TabIndex = 11;
            // 
            // btnCopyFromMap
            // 
            this.btnCopyFromMap.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCopyFromMap.AutoSize = true;
            this.btnCopyFromMap.Location = new System.Drawing.Point(239, 0);
            this.btnCopyFromMap.Margin = new System.Windows.Forms.Padding(2);
            this.btnCopyFromMap.Name = "btnCopyFromMap";
            this.btnCopyFromMap.Size = new System.Drawing.Size(87, 23);
            this.btnCopyFromMap.TabIndex = 1;
            this.btnCopyFromMap.Text = "Copy from map";
            this.btnCopyFromMap.UseVisualStyleBackColor = true;
            this.btnCopyFromMap.Click += new System.EventHandler(this.BtnCopyFromMap_Click);
            // 
            // txtTitle
            // 
            this.txtTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTitle.Location = new System.Drawing.Point(0, 2);
            this.txtTitle.Margin = new System.Windows.Forms.Padding(2);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(235, 20);
            this.txtTitle.TabIndex = 0;
            // 
            // lblMapTitleData
            // 
            this.lblMapTitleData.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMapTitleData.Location = new System.Drawing.Point(69, 0);
            this.lblMapTitleData.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMapTitleData.Name = "lblMapTitleData";
            this.lblMapTitleData.Size = new System.Drawing.Size(327, 26);
            this.lblMapTitleData.TabIndex = 1;
            this.lblMapTitleData.Text = "[MAPTITLE]";
            this.lblMapTitleData.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSteamTitle
            // 
            this.lblSteamTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSteamTitle.Location = new System.Drawing.Point(2, 26);
            this.lblSteamTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSteamTitle.Name = "lblSteamTitle";
            this.lblSteamTitle.Size = new System.Drawing.Size(63, 26);
            this.lblSteamTitle.TabIndex = 10;
            this.lblSteamTitle.Text = "Steam Title";
            this.lblSteamTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblVisibility
            // 
            this.lblVisibility.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblVisibility.Location = new System.Drawing.Point(2, 52);
            this.lblVisibility.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblVisibility.Name = "lblVisibility";
            this.lblVisibility.Size = new System.Drawing.Size(63, 26);
            this.lblVisibility.TabIndex = 20;
            this.lblVisibility.Text = "Visibility";
            this.lblVisibility.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPreview
            // 
            this.lblPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPreview.Location = new System.Drawing.Point(400, 0);
            this.lblPreview.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPreview.Name = "lblPreview";
            this.lblPreview.Size = new System.Drawing.Size(328, 26);
            this.lblPreview.TabIndex = 30;
            this.lblPreview.Text = "Preview";
            this.lblPreview.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDescription
            // 
            this.lblDescription.Location = new System.Drawing.Point(2, 78);
            this.lblDescription.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(63, 26);
            this.lblDescription.TabIndex = 40;
            this.lblDescription.Text = "Description";
            this.lblDescription.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtDescription
            // 
            this.txtDescription.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel2.SetColumnSpan(this.txtDescription, 2);
            this.txtDescription.Location = new System.Drawing.Point(2, 106);
            this.txtDescription.Margin = new System.Windows.Forms.Padding(2);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.Size = new System.Drawing.Size(394, 132);
            this.txtDescription.TabIndex = 50;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.lblvisibilityWarningImage);
            this.panel4.Controls.Add(this.lblvisibilityWarning);
            this.panel4.Controls.Add(this.cmbVisibility);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(69, 54);
            this.panel4.Margin = new System.Windows.Forms.Padding(2);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(327, 22);
            this.panel4.TabIndex = 11;
            // 
            // lblvisibilityWarningImage
            // 
            this.lblvisibilityWarningImage.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblvisibilityWarningImage.Location = new System.Drawing.Point(105, 1);
            this.lblvisibilityWarningImage.Name = "lblvisibilityWarningImage";
            this.lblvisibilityWarningImage.Size = new System.Drawing.Size(20, 20);
            this.lblvisibilityWarningImage.TabIndex = 22;
            this.lblvisibilityWarningImage.Text = "!";
            this.lblvisibilityWarningImage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblvisibilityWarningImage.MouseEnter += new System.EventHandler(this.WarningToolTipItem_MouseEnter);
            this.lblvisibilityWarningImage.MouseLeave += new System.EventHandler(this.HideToolTip);
            this.lblvisibilityWarningImage.MouseMove += new System.Windows.Forms.MouseEventHandler(this.WarningToolTipItem_MouseMove);
            // 
            // lblvisibilityWarning
            // 
            this.lblvisibilityWarning.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblvisibilityWarning.Location = new System.Drawing.Point(131, 0);
            this.lblvisibilityWarning.Name = "lblvisibilityWarning";
            this.lblvisibilityWarning.Size = new System.Drawing.Size(196, 21);
            this.lblvisibilityWarning.TabIndex = 23;
            this.lblvisibilityWarning.Text = "Maps need to be visible to work online!";
            this.lblvisibilityWarning.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblvisibilityWarning.MouseEnter += new System.EventHandler(this.WarningToolTipItem_MouseEnter);
            this.lblvisibilityWarning.MouseLeave += new System.EventHandler(this.HideToolTip);
            this.lblvisibilityWarning.MouseMove += new System.Windows.Forms.MouseEventHandler(this.WarningToolTipItem_MouseMove);
            // 
            // cmbVisibility
            // 
            this.cmbVisibility.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbVisibility.DisplayMember = "Label";
            this.cmbVisibility.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVisibility.FormattingEnabled = true;
            this.cmbVisibility.Location = new System.Drawing.Point(0, 0);
            this.cmbVisibility.Margin = new System.Windows.Forms.Padding(2);
            this.cmbVisibility.Name = "cmbVisibility";
            this.cmbVisibility.Size = new System.Drawing.Size(100, 21);
            this.cmbVisibility.TabIndex = 21;
            this.cmbVisibility.SelectedIndexChanged += new System.EventHandler(this.CmbVisibility_SelectedIndexChanged);
            this.cmbVisibility.MouseEnter += new System.EventHandler(this.WarningToolTipItem_MouseEnter);
            this.cmbVisibility.MouseLeave += new System.EventHandler(this.HideToolTip);
            this.cmbVisibility.MouseMove += new System.Windows.Forms.MouseEventHandler(this.WarningToolTipItem_MouseMove);
            // 
            // btnFromBriefing
            // 
            this.btnFromBriefing.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnFromBriefing.Location = new System.Drawing.Point(237, 80);
            this.btnFromBriefing.Margin = new System.Windows.Forms.Padding(2);
            this.btnFromBriefing.Name = "btnFromBriefing";
            this.btnFromBriefing.Size = new System.Drawing.Size(159, 22);
            this.btnFromBriefing.TabIndex = 41;
            this.btnFromBriefing.Text = "Copy from briefing";
            this.btnFromBriefing.UseVisualStyleBackColor = true;
            this.btnFromBriefing.Click += new System.EventHandler(this.BtnFromBriefing_Click);
            // 
            // lbExtraTags
            // 
            this.lbExtraTags.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel2.SetColumnSpan(this.lbExtraTags, 2);
            this.lbExtraTags.FormattingEnabled = true;
            this.lbExtraTags.Location = new System.Drawing.Point(3, 263);
            this.lbExtraTags.Name = "lbExtraTags";
            this.tableLayoutPanel2.SetRowSpan(this.lbExtraTags, 2);
            this.lbExtraTags.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
            this.lbExtraTags.Size = new System.Drawing.Size(392, 69);
            this.lbExtraTags.TabIndex = 1;
            // 
            // pnlImage
            // 
            this.pnlImage.BackColor = System.Drawing.Color.Black;
            this.pnlImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlImage.Location = new System.Drawing.Point(401, 29);
            this.pnlImage.Name = "pnlImage";
            this.tableLayoutPanel2.SetRowSpan(this.pnlImage, 6);
            this.pnlImage.Size = new System.Drawing.Size(326, 272);
            this.pnlImage.TabIndex = 54;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.tableLayoutPanel3.ColumnCount = 2;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Controls.Add(this.btnDefaultPreview, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.btnPreview, 0, 0);
            this.tableLayoutPanel3.Location = new System.Drawing.Point(435, 304);
            this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 1;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(258, 28);
            this.tableLayoutPanel3.TabIndex = 53;
            // 
            // btnDefaultPreview
            // 
            this.btnDefaultPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDefaultPreview.AutoSize = true;
            this.btnDefaultPreview.Location = new System.Drawing.Point(131, 2);
            this.btnDefaultPreview.Margin = new System.Windows.Forms.Padding(2);
            this.btnDefaultPreview.Name = "btnDefaultPreview";
            this.btnDefaultPreview.Size = new System.Drawing.Size(125, 24);
            this.btnDefaultPreview.TabIndex = 2;
            this.btnDefaultPreview.Text = "Restore default preview";
            this.btnDefaultPreview.UseVisualStyleBackColor = true;
            this.btnDefaultPreview.Click += new System.EventHandler(this.btnDefaultPreview_Click);
            // 
            // btnPreview
            // 
            this.btnPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPreview.AutoSize = true;
            this.btnPreview.Location = new System.Drawing.Point(2, 2);
            this.btnPreview.Margin = new System.Windows.Forms.Padding(2);
            this.btnPreview.Menu = this.previewContextMenuStrip;
            this.btnPreview.Name = "btnPreview";
            this.btnPreview.Size = new System.Drawing.Size(125, 24);
            this.btnPreview.TabIndex = 1;
            this.btnPreview.Text = "Custom preview";
            this.btnPreview.UseVisualStyleBackColor = true;
            this.btnPreview.Click += new System.EventHandler(this.previewBtn_Click);
            // 
            // previewContextMenuStrip
            // 
            this.previewContextMenuStrip.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.previewContextMenuStrip.Name = "previewContextMenuStrip";
            this.previewContextMenuStrip.Size = new System.Drawing.Size(61, 4);
            // 
            // panel2
            // 
            this.panel2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panel2.Controls.Add(this.btnClose);
            this.panel2.Controls.Add(this.btnGoToSteam);
            this.panel2.Controls.Add(this.btnPublishMap);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.lblStatus);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(2, 344);
            this.panel2.Margin = new System.Windows.Forms.Padding(2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(730, 34);
            this.panel2.TabIndex = 60;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.AutoSize = true;
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Location = new System.Drawing.Point(660, 2);
            this.btnClose.Margin = new System.Windows.Forms.Padding(2);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(68, 30);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "&Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnGoToSteam
            // 
            this.btnGoToSteam.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGoToSteam.Location = new System.Drawing.Point(528, 2);
            this.btnGoToSteam.Margin = new System.Windows.Forms.Padding(2);
            this.btnGoToSteam.Name = "btnGoToSteam";
            this.btnGoToSteam.Size = new System.Drawing.Size(128, 30);
            this.btnGoToSteam.TabIndex = 3;
            this.btnGoToSteam.Text = "Go to &Steam Workshop";
            this.btnGoToSteam.UseVisualStyleBackColor = true;
            this.btnGoToSteam.Click += new System.EventHandler(this.btnGoToSteam_Click);
            // 
            // btnPublishMap
            // 
            this.btnPublishMap.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPublishMap.AutoSize = true;
            this.btnPublishMap.Location = new System.Drawing.Point(360, 2);
            this.btnPublishMap.Margin = new System.Windows.Forms.Padding(2);
            this.btnPublishMap.Menu = this.publicMapContextMenuStrip;
            this.btnPublishMap.Name = "btnPublishMap";
            this.btnPublishMap.Size = new System.Drawing.Size(164, 30);
            this.btnPublishMap.TabIndex = 2;
            this.btnPublishMap.Text = "&Publish Map";
            this.btnPublishMap.UseVisualStyleBackColor = true;
            this.btnPublishMap.Click += new System.EventHandler(this.btnPublishMap_Click);
            // 
            // publicMapContextMenuStrip
            // 
            this.publicMapContextMenuStrip.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.publicMapContextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.publishAsNewToolStripMenuItem});
            this.publicMapContextMenuStrip.Name = "publicMapContextMenuStrip";
            this.publicMapContextMenuStrip.Size = new System.Drawing.Size(157, 26);
            // 
            // publishAsNewToolStripMenuItem
            // 
            this.publishAsNewToolStripMenuItem.Name = "publishAsNewToolStripMenuItem";
            this.publishAsNewToolStripMenuItem.Size = new System.Drawing.Size(156, 22);
            this.publishAsNewToolStripMenuItem.Text = "Publish As New";
            this.publishAsNewToolStripMenuItem.Click += new System.EventHandler(this.publishAsNewToolStripMenuItem_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(2, 10);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(40, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Status:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStatus
            // 
            this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatus.ForeColor = System.Drawing.Color.Red;
            this.lblStatus.Location = new System.Drawing.Point(46, 1);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(311, 31);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // linkLabel1
            // 
            this.linkLabelAgreement.AutoSize = true;
            this.linkLabelAgreement.LinkArea = new System.Windows.Forms.LinkArea(48, 74);
            this.linkLabelAgreement.Location = new System.Drawing.Point(3, 464);
            this.linkLabelAgreement.Name = "linkLabelAgreement";
            this.linkLabelAgreement.Size = new System.Drawing.Size(406, 17);
            this.linkLabelAgreement.TabIndex = 71;
            this.linkLabelAgreement.TabStop = true;
            this.linkLabelAgreement.Text = "To upload workshop items, you must agree to the Steam Subscriber Agreement.";
            this.linkLabelAgreement.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.linkLabelAgreement.UseCompatibleTextRendering = true;
            this.linkLabelAgreement.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabelAgreement_LinkClicked);
            // 
            // lblLegal
            // 
            this.lblLegal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLegal.Location = new System.Drawing.Point(3, 380);
            this.lblLegal.Name = "lblLegal";
            this.lblLegal.Size = new System.Drawing.Size(728, 84);
            this.lblLegal.TabIndex = 70;
            this.lblLegal.Text = resources.GetString("lblLegal.Text");
            // 
            // SteamDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(734, 484);
            this.ControlBox = false;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Icon = global::MobiusEditor.Properties.Resources.GameIcon00;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(750, 500);
            this.Name = "SteamDialog";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Steam Workshop: Publish Custom Map";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SteamDialog_FormClosing);
            this.Shown += new System.EventHandler(this.SteamDialog_Shown);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.publicMapContextMenuStrip.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label lblSteamTitle;
        private System.Windows.Forms.Label lblVisibility;
        private System.Windows.Forms.Label lblPreview;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.ComboBox cmbVisibility;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnGoToSteam;
        private MobiusEditor.Controls.MenuButton btnPublishMap;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ContextMenuStrip publicMapContextMenuStrip;
        private System.Windows.Forms.ContextMenuStrip previewContextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem publishAsNewToolStripMenuItem;
        private System.Windows.Forms.Label lblLegal;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button btnCopyFromMap;
        private System.Windows.Forms.Label lblMapTitle;
        private System.Windows.Forms.Label lblMapTitleData;
        private System.Windows.Forms.Button btnFromBriefing;
        private System.Windows.Forms.Button btnDefaultPreview;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox lbExtraTags;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.LinkLabel linkLabelAgreement;
        private MobiusEditor.Controls.MenuButton btnPreview;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Panel pnlImage;
        private System.Windows.Forms.Label lblvisibilityWarning;
        private System.Windows.Forms.Label lblvisibilityWarningImage;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}