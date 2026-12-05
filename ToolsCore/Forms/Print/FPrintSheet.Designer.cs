namespace ToolsCore.Forms.Print
{
    partial class FPrintSheet
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FPrintSheet));
            this.pPreview = new System.Windows.Forms.Panel();
            this.ppcPreview = new System.Windows.Forms.PrintPreviewControl();
            this.tsPreview = new System.Windows.Forms.ToolStrip();
            this.tsbPrev = new ToolsCore.Icons.IconToolStripButton();
            this.tslPage = new System.Windows.Forms.ToolStripLabel();
            this.tsbNext = new ToolsCore.Icons.IconToolStripButton();
            this.tssPreview1 = new System.Windows.Forms.ToolStripSeparator();
            this.tslZoom = new System.Windows.Forms.ToolStripLabel();
            this.tscbZoom = new ExControls.ExToolStripComboBox();
            this.pOptions = new System.Windows.Forms.Panel();
            this.nudFontSize = new ExControls.ExNumericUpDown();
            this.lFontSize = new System.Windows.Forms.Label();
            this.rbLandscape = new ExControls.ExRadioButton();
            this.rbPortrait = new ExControls.ExRadioButton();
            this.lOrientation = new System.Windows.Forms.Label();
            this.cboxDescending = new ExControls.ExCheckBox();
            this.cboSort = new ExControls.ExComboBox();
            this.lSort = new System.Windows.Forms.Label();
            this.bDown = new ExControls.ExButton();
            this.bUp = new ExControls.ExButton();
            this.clbColumns = new ExControls.ExCheckedListBox();
            this.lColumns = new System.Windows.Forms.Label();
            this.dtpDay = new ExControls.ExDateTimePicker();
            this.cboxDay = new ExControls.ExCheckBox();
            this.cboLayout = new ExControls.ExComboBox();
            this.lLayout = new System.Windows.Forms.Label();
            this.tbTitle = new ExControls.ExTextBox();
            this.lTitle = new System.Windows.Forms.Label();
            this.flpButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.bClose = new ExControls.ExButton();
            this.bPrint = new ExControls.ExButton();
            this.bPdf = new ExControls.ExButton();
            this.bExport = new ExControls.ExButton();
            this.pPreview.SuspendLayout();
            this.tsPreview.SuspendLayout();
            this.pOptions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudFontSize)).BeginInit();
            this.flpButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // pPreview
            // 
            this.pPreview.Controls.Add(this.ppcPreview);
            this.pPreview.Controls.Add(this.tsPreview);
            resources.ApplyResources(this.pPreview, "pPreview");
            this.pPreview.Name = "pPreview";
            // 
            // ppcPreview
            // 
            resources.ApplyResources(this.ppcPreview, "ppcPreview");
            this.ppcPreview.AutoZoom = true;
            this.ppcPreview.UseAntiAlias = true;
            this.ppcPreview.Name = "ppcPreview";
            this.ppcPreview.StartPageChanged += new System.EventHandler(this.ppcPreview_StartPageChanged);
            // 
            // tsPreview
            // 
            this.tsPreview.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbPrev,
            this.tslPage,
            this.tsbNext,
            this.tssPreview1,
            this.tslZoom,
            this.tscbZoom});
            resources.ApplyResources(this.tsPreview, "tsPreview");
            this.tsPreview.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tsPreview.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.tsPreview.Name = "tsPreview";
            // 
            // tsbPrev
            // 
            resources.ApplyResources(this.tsbPrev, "tsbPrev");
            this.tsbPrev.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbPrev.IconName = "back";
            this.tsbPrev.Name = "tsbPrev";
            this.tsbPrev.Click += new System.EventHandler(this.tsbPrev_Click);
            // 
            // tslPage
            // 
            resources.ApplyResources(this.tslPage, "tslPage");
            this.tslPage.Name = "tslPage";
            // 
            // tsbNext
            // 
            resources.ApplyResources(this.tsbNext, "tsbNext");
            this.tsbNext.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbNext.IconName = "forward";
            this.tsbNext.Name = "tsbNext";
            this.tsbNext.Click += new System.EventHandler(this.tsbNext_Click);
            // 
            // tssPreview1
            // 
            resources.ApplyResources(this.tssPreview1, "tssPreview1");
            this.tssPreview1.Name = "tssPreview1";
            // 
            // tslZoom
            // 
            resources.ApplyResources(this.tslZoom, "tslZoom");
            this.tslZoom.Name = "tslZoom";
            // 
            // tscbZoom
            // 
            resources.ApplyResources(this.tscbZoom, "tscbZoom");
            this.tscbZoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.tscbZoom.Name = "tscbZoom";
            this.tscbZoom.SelectedIndexChanged += new System.EventHandler(this.tscbZoom_SelectedIndexChanged);
            // 
            // pOptions
            // 
            this.pOptions.Controls.Add(this.nudFontSize);
            this.pOptions.Controls.Add(this.lFontSize);
            this.pOptions.Controls.Add(this.rbLandscape);
            this.pOptions.Controls.Add(this.rbPortrait);
            this.pOptions.Controls.Add(this.lOrientation);
            this.pOptions.Controls.Add(this.cboxDescending);
            this.pOptions.Controls.Add(this.cboSort);
            this.pOptions.Controls.Add(this.lSort);
            this.pOptions.Controls.Add(this.bDown);
            this.pOptions.Controls.Add(this.bUp);
            this.pOptions.Controls.Add(this.clbColumns);
            this.pOptions.Controls.Add(this.lColumns);
            this.pOptions.Controls.Add(this.dtpDay);
            this.pOptions.Controls.Add(this.cboxDay);
            this.pOptions.Controls.Add(this.cboLayout);
            this.pOptions.Controls.Add(this.lLayout);
            this.pOptions.Controls.Add(this.tbTitle);
            this.pOptions.Controls.Add(this.lTitle);
            resources.ApplyResources(this.pOptions, "pOptions");
            this.pOptions.Name = "pOptions";
            // 
            // nudFontSize
            // 
            resources.ApplyResources(this.nudFontSize, "nudFontSize");
            this.nudFontSize.DecimalPlaces = 1;
            this.nudFontSize.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            this.nudFontSize.Maximum = new decimal(new int[] { 14, 0, 0, 0 });
            this.nudFontSize.Minimum = new decimal(new int[] { 6, 0, 0, 0 });
            this.nudFontSize.Value = new decimal(new int[] { 85, 0, 0, 65536 });
            this.nudFontSize.Name = "nudFontSize";
            this.nudFontSize.ValueChanged += new System.EventHandler(this.Option_Changed);
            // 
            // lFontSize
            // 
            resources.ApplyResources(this.lFontSize, "lFontSize");
            this.lFontSize.Name = "lFontSize";
            // 
            // rbLandscape
            // 
            resources.ApplyResources(this.rbLandscape, "rbLandscape");
            this.rbLandscape.Name = "rbLandscape";
            this.rbLandscape.CheckedChanged += new System.EventHandler(this.Option_Changed);
            // 
            // rbPortrait
            // 
            resources.ApplyResources(this.rbPortrait, "rbPortrait");
            this.rbPortrait.Checked = true;
            this.rbPortrait.TabStop = true;
            this.rbPortrait.Name = "rbPortrait";
            this.rbPortrait.CheckedChanged += new System.EventHandler(this.Option_Changed);
            // 
            // lOrientation
            // 
            resources.ApplyResources(this.lOrientation, "lOrientation");
            this.lOrientation.Name = "lOrientation";
            // 
            // cboxDescending
            // 
            resources.ApplyResources(this.cboxDescending, "cboxDescending");
            this.cboxDescending.Name = "cboxDescending";
            this.cboxDescending.CheckedChanged += new System.EventHandler(this.Option_Changed);
            // 
            // cboSort
            // 
            resources.ApplyResources(this.cboSort, "cboSort");
            this.cboSort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSort.FormattingEnabled = true;
            this.cboSort.Name = "cboSort";
            this.cboSort.SelectedIndexChanged += new System.EventHandler(this.Option_Changed);
            // 
            // lSort
            // 
            resources.ApplyResources(this.lSort, "lSort");
            this.lSort.Name = "lSort";
            // 
            // bDown
            // 
            resources.ApplyResources(this.bDown, "bDown");
            this.bDown.Name = "bDown";
            this.bDown.Click += new System.EventHandler(this.bDown_Click);
            // 
            // bUp
            // 
            resources.ApplyResources(this.bUp, "bUp");
            this.bUp.Name = "bUp";
            this.bUp.Click += new System.EventHandler(this.bUp_Click);
            // 
            // clbColumns
            // 
            resources.ApplyResources(this.clbColumns, "clbColumns");
            this.clbColumns.CheckOnClick = true;
            this.clbColumns.FormattingEnabled = true;
            this.clbColumns.IntegralHeight = false;
            this.clbColumns.Name = "clbColumns";
            this.clbColumns.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.clbColumns_ItemCheck);
            // 
            // lColumns
            // 
            resources.ApplyResources(this.lColumns, "lColumns");
            this.lColumns.Name = "lColumns";
            // 
            // dtpDay
            // 
            resources.ApplyResources(this.dtpDay, "dtpDay");
            this.dtpDay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDay.Name = "dtpDay";
            this.dtpDay.ValueChanged += new System.EventHandler(this.Option_Changed);
            // 
            // cboxDay
            // 
            resources.ApplyResources(this.cboxDay, "cboxDay");
            this.cboxDay.Name = "cboxDay";
            this.cboxDay.CheckedChanged += new System.EventHandler(this.cboxDay_CheckedChanged);
            // 
            // cboLayout
            // 
            resources.ApplyResources(this.cboLayout, "cboLayout");
            this.cboLayout.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLayout.FormattingEnabled = true;
            this.cboLayout.Name = "cboLayout";
            this.cboLayout.SelectedIndexChanged += new System.EventHandler(this.Option_Changed);
            // 
            // lLayout
            // 
            resources.ApplyResources(this.lLayout, "lLayout");
            this.lLayout.Name = "lLayout";
            // 
            // tbTitle
            // 
            resources.ApplyResources(this.tbTitle, "tbTitle");
            this.tbTitle.Name = "tbTitle";
            this.tbTitle.TextChanged += new System.EventHandler(this.Option_Changed);
            // 
            // lTitle
            // 
            resources.ApplyResources(this.lTitle, "lTitle");
            this.lTitle.Name = "lTitle";
            // 
            // flpButtons
            // 
            this.flpButtons.Controls.Add(this.bClose);
            this.flpButtons.Controls.Add(this.bPrint);
            this.flpButtons.Controls.Add(this.bPdf);
            this.flpButtons.Controls.Add(this.bExport);
            resources.ApplyResources(this.flpButtons, "flpButtons");
            this.flpButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpButtons.Name = "flpButtons";
            // 
            // bClose
            // 
            resources.ApplyResources(this.bClose, "bClose");
            this.bClose.MinimumSize = new System.Drawing.Size(88, 27);
            this.bClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.bClose.Name = "bClose";
            // 
            // bPrint
            // 
            resources.ApplyResources(this.bPrint, "bPrint");
            this.bPrint.MinimumSize = new System.Drawing.Size(88, 27);
            this.bPrint.Name = "bPrint";
            this.bPrint.Click += new System.EventHandler(this.bPrint_Click);
            // 
            // bPdf
            // 
            resources.ApplyResources(this.bPdf, "bPdf");
            this.bPdf.MinimumSize = new System.Drawing.Size(88, 27);
            this.bPdf.Name = "bPdf";
            this.bPdf.Click += new System.EventHandler(this.bPdf_Click);
            // 
            // bExport
            // 
            resources.ApplyResources(this.bExport, "bExport");
            this.bExport.MinimumSize = new System.Drawing.Size(88, 27);
            this.bExport.Name = "bExport";
            this.bExport.Click += new System.EventHandler(this.bExport_Click);
            // 
            // FPrintSheet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.bClose;
            this.ClientSize = new System.Drawing.Size(1040, 700);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(760, 560);
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Controls.Add(this.pPreview);
            this.Controls.Add(this.pOptions);
            this.Controls.Add(this.flpButtons);
            this.Name = "FPrintSheet";
            resources.ApplyResources(this, "$this");
            this.Load += new System.EventHandler(this.FPrintSheet_Load);
            this.flpButtons.ResumeLayout(false);
            this.flpButtons.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudFontSize)).EndInit();
            this.pOptions.ResumeLayout(false);
            this.pOptions.PerformLayout();
            this.tsPreview.ResumeLayout(false);
            this.tsPreview.PerformLayout();
            this.pPreview.ResumeLayout(false);
            this.pPreview.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pPreview;
        private System.Windows.Forms.PrintPreviewControl ppcPreview;
        private System.Windows.Forms.ToolStrip tsPreview;
        private ToolsCore.Icons.IconToolStripButton tsbPrev;
        private System.Windows.Forms.ToolStripLabel tslPage;
        private ToolsCore.Icons.IconToolStripButton tsbNext;
        private System.Windows.Forms.ToolStripSeparator tssPreview1;
        private System.Windows.Forms.ToolStripLabel tslZoom;
        private ExControls.ExToolStripComboBox tscbZoom;
        private System.Windows.Forms.Panel pOptions;
        private ExControls.ExNumericUpDown nudFontSize;
        private System.Windows.Forms.Label lFontSize;
        private ExControls.ExRadioButton rbLandscape;
        private ExControls.ExRadioButton rbPortrait;
        private System.Windows.Forms.Label lOrientation;
        private ExControls.ExCheckBox cboxDescending;
        private ExControls.ExComboBox cboSort;
        private System.Windows.Forms.Label lSort;
        private ExControls.ExButton bDown;
        private ExControls.ExButton bUp;
        private ExControls.ExCheckedListBox clbColumns;
        private System.Windows.Forms.Label lColumns;
        private ExControls.ExDateTimePicker dtpDay;
        private ExControls.ExCheckBox cboxDay;
        private ExControls.ExComboBox cboLayout;
        private System.Windows.Forms.Label lLayout;
        private ExControls.ExTextBox tbTitle;
        private System.Windows.Forms.Label lTitle;
        private System.Windows.Forms.FlowLayoutPanel flpButtons;
        private ExControls.ExButton bClose;
        private ExControls.ExButton bPrint;
        private ExControls.ExButton bPdf;
        private ExControls.ExButton bExport;
    }
}
