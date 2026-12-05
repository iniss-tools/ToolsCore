namespace ToolsCore.Forms.Compare
{
    partial class CompareView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CompareView));
            this.scCompare = new System.Windows.Forms.SplitContainer();
            this.dgvItems = new System.Windows.Forms.DataGridView();
            this.cKind = new System.Windows.Forms.DataGridViewImageColumn();
            this.cArea = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cStation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cSummary = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvChanges = new System.Windows.Forms.DataGridView();
            this.cField = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cOld = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cNew = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tsCompare = new System.Windows.Forms.ToolStrip();
            this.tsbCompare = new ToolsCore.Icons.IconToolStripButton();
            this.tsbRefresh = new ToolsCore.Icons.IconToolStripButton();
            this.tssCompare1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbAdded = new ToolsCore.Icons.IconToolStripButton();
            this.tsbRemoved = new ToolsCore.Icons.IconToolStripButton();
            this.tsbChanged = new ToolsCore.Icons.IconToolStripButton();
            this.tssCompare2 = new System.Windows.Forms.ToolStripSeparator();
            this.tslArea = new System.Windows.Forms.ToolStripLabel();
            this.tscbArea = new ExControls.ExToolStripComboBox();
            this.tslStation = new System.Windows.Forms.ToolStripLabel();
            this.tscbStation = new ExControls.ExToolStripComboBox();
            this.tssCompare3 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbSave = new ToolsCore.Icons.IconToolStripButton();
            this.tsbPrint = new ToolsCore.Icons.IconToolStripButton();
            this.tslStatus = new System.Windows.Forms.ToolStripLabel();
            ((System.ComponentModel.ISupportInitialize)(this.scCompare)).BeginInit();
            this.scCompare.Panel1.SuspendLayout();
            this.scCompare.Panel2.SuspendLayout();
            this.scCompare.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChanges)).BeginInit();
            this.tsCompare.SuspendLayout();
            this.SuspendLayout();
            // 
            // scCompare
            // 
            resources.ApplyResources(this.scCompare, "scCompare");
            this.scCompare.SplitterDistance = 600;
            this.scCompare.Name = "scCompare";
            // 
            // scCompare.Panel1
            // 
            this.scCompare.Panel1.Controls.Add(this.dgvItems);
            // 
            // scCompare.Panel2
            // 
            this.scCompare.Panel2.Controls.Add(this.dgvChanges);
            // 
            // dgvItems
            // 
            this.dgvItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.cKind,
            this.cArea,
            this.cTitle,
            this.cStation,
            this.cSummary});
            resources.ApplyResources(this.dgvItems, "dgvItems");
            this.dgvItems.AllowUserToAddRows = false;
            this.dgvItems.AllowUserToDeleteRows = false;
            this.dgvItems.AllowUserToResizeRows = false;
            this.dgvItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvItems.MultiSelect = false;
            this.dgvItems.ReadOnly = true;
            this.dgvItems.RowHeadersVisible = false;
            this.dgvItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvItems.Name = "dgvItems";
            this.dgvItems.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvItems_CellDoubleClick);
            this.dgvItems.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvItems_CellFormatting);
            this.dgvItems.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvItems_KeyDown);
            this.dgvItems.SelectionChanged += new System.EventHandler(this.dgvItems_SelectionChanged);
            // 
            // dgvChanges
            // 
            this.dgvChanges.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.cField,
            this.cOld,
            this.cNew});
            resources.ApplyResources(this.dgvChanges, "dgvChanges");
            this.dgvChanges.AllowUserToAddRows = false;
            this.dgvChanges.AllowUserToDeleteRows = false;
            this.dgvChanges.AllowUserToResizeRows = false;
            this.dgvChanges.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChanges.MultiSelect = false;
            this.dgvChanges.ReadOnly = true;
            this.dgvChanges.RowHeadersVisible = false;
            this.dgvChanges.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChanges.Name = "dgvChanges";
            // 
            // tsCompare
            // 
            this.tsCompare.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbCompare,
            this.tsbRefresh,
            this.tssCompare1,
            this.tsbAdded,
            this.tsbRemoved,
            this.tsbChanged,
            this.tssCompare2,
            this.tslArea,
            this.tscbArea,
            this.tslStation,
            this.tscbStation,
            this.tssCompare3,
            this.tsbSave,
            this.tsbPrint,
            this.tslStatus});
            resources.ApplyResources(this.tsCompare, "tsCompare");
            this.tsCompare.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tsCompare.ImageScalingSize = new System.Drawing.Size(16, 16);
            this.tsCompare.Padding = new System.Windows.Forms.Padding(3, 0, 1, 0);
            this.tsCompare.Name = "tsCompare";
            // 
            // tsbCompare
            // 
            resources.ApplyResources(this.tsbCompare, "tsbCompare");
            this.tsbCompare.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tsbCompare.IconName = "compare";
            this.tsbCompare.Name = "tsbCompare";
            this.tsbCompare.Click += new System.EventHandler(this.tsbCompare_Click);
            // 
            // tsbRefresh
            // 
            resources.ApplyResources(this.tsbRefresh, "tsbRefresh");
            this.tsbRefresh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbRefresh.IconName = "rerun";
            this.tsbRefresh.Name = "tsbRefresh";
            this.tsbRefresh.Click += new System.EventHandler(this.tsbRefresh_Click);
            // 
            // tssCompare1
            // 
            resources.ApplyResources(this.tssCompare1, "tssCompare1");
            this.tssCompare1.Name = "tssCompare1";
            // 
            // tsbAdded
            // 
            resources.ApplyResources(this.tsbAdded, "tsbAdded");
            this.tsbAdded.Checked = true;
            this.tsbAdded.CheckOnClick = true;
            this.tsbAdded.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsbAdded.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tsbAdded.IconName = "add";
            this.tsbAdded.Name = "tsbAdded";
            this.tsbAdded.CheckedChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // tsbRemoved
            // 
            resources.ApplyResources(this.tsbRemoved, "tsbRemoved");
            this.tsbRemoved.Checked = true;
            this.tsbRemoved.CheckOnClick = true;
            this.tsbRemoved.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsbRemoved.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tsbRemoved.IconName = "delete";
            this.tsbRemoved.Name = "tsbRemoved";
            this.tsbRemoved.CheckedChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // tsbChanged
            // 
            resources.ApplyResources(this.tsbChanged, "tsbChanged");
            this.tsbChanged.Checked = true;
            this.tsbChanged.CheckOnClick = true;
            this.tsbChanged.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsbChanged.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tsbChanged.IconName = "edit";
            this.tsbChanged.Name = "tsbChanged";
            this.tsbChanged.CheckedChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // tssCompare2
            // 
            resources.ApplyResources(this.tssCompare2, "tssCompare2");
            this.tssCompare2.Name = "tssCompare2";
            // 
            // tslArea
            // 
            resources.ApplyResources(this.tslArea, "tslArea");
            this.tslArea.Name = "tslArea";
            // 
            // tscbArea
            // 
            resources.ApplyResources(this.tscbArea, "tscbArea");
            this.tscbArea.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.tscbArea.Name = "tscbArea";
            this.tscbArea.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // tslStation
            // 
            resources.ApplyResources(this.tslStation, "tslStation");
            this.tslStation.Name = "tslStation";
            // 
            // tscbStation
            // 
            resources.ApplyResources(this.tscbStation, "tscbStation");
            this.tscbStation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.tscbStation.Name = "tscbStation";
            this.tscbStation.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // tssCompare3
            // 
            resources.ApplyResources(this.tssCompare3, "tssCompare3");
            this.tssCompare3.Name = "tssCompare3";
            // 
            // tsbSave
            // 
            resources.ApplyResources(this.tsbSave, "tsbSave");
            this.tsbSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbSave.IconName = "document-table";
            this.tsbSave.Name = "tsbSave";
            this.tsbSave.Click += new System.EventHandler(this.tsbSave_Click);
            // 
            // tsbPrint
            // 
            resources.ApplyResources(this.tsbPrint, "tsbPrint");
            this.tsbPrint.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbPrint.IconName = "print";
            this.tsbPrint.Name = "tsbPrint";
            this.tsbPrint.Click += new System.EventHandler(this.tsbPrint_Click);
            // 
            // tslStatus
            // 
            resources.ApplyResources(this.tslStatus, "tslStatus");
            this.tslStatus.Name = "tslStatus";
            // 
            // CompareView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.scCompare);
            this.Controls.Add(this.tsCompare);
            this.Name = "CompareView";
            resources.ApplyResources(this, "$this");
            // 
            // cKind
            // 
            resources.ApplyResources(this.cKind, "cKind");
            this.cKind.ReadOnly = true;
            this.cKind.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Normal;
            this.cKind.Name = "cKind";
            // 
            // cArea
            // 
            resources.ApplyResources(this.cArea, "cArea");
            this.cArea.DataPropertyName = "Area";
            this.cArea.ReadOnly = true;
            this.cArea.Name = "cArea";
            // 
            // cTitle
            // 
            resources.ApplyResources(this.cTitle, "cTitle");
            this.cTitle.DataPropertyName = "Title";
            this.cTitle.ReadOnly = true;
            this.cTitle.Name = "cTitle";
            // 
            // cStation
            // 
            resources.ApplyResources(this.cStation, "cStation");
            this.cStation.DataPropertyName = "Station";
            this.cStation.ReadOnly = true;
            this.cStation.Name = "cStation";
            // 
            // cSummary
            // 
            resources.ApplyResources(this.cSummary, "cSummary");
            this.cSummary.DataPropertyName = "Summary";
            this.cSummary.ReadOnly = true;
            this.cSummary.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.cSummary.MinimumWidth = 80;
            this.cSummary.Name = "cSummary";
            // 
            // cField
            // 
            resources.ApplyResources(this.cField, "cField");
            this.cField.DataPropertyName = "Field";
            this.cField.ReadOnly = true;
            this.cField.Name = "cField";
            // 
            // cOld
            // 
            resources.ApplyResources(this.cOld, "cOld");
            this.cOld.DataPropertyName = "Old";
            this.cOld.ReadOnly = true;
            this.cOld.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.cOld.MinimumWidth = 60;
            this.cOld.Name = "cOld";
            // 
            // cNew
            // 
            resources.ApplyResources(this.cNew, "cNew");
            this.cNew.DataPropertyName = "New";
            this.cNew.ReadOnly = true;
            this.cNew.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.cNew.MinimumWidth = 60;
            this.cNew.Name = "cNew";
            this.tsCompare.ResumeLayout(false);
            this.tsCompare.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChanges)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).EndInit();
            this.scCompare.Panel1.ResumeLayout(false);
            this.scCompare.Panel1.PerformLayout();
            this.scCompare.Panel2.ResumeLayout(false);
            this.scCompare.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.scCompare)).EndInit();
            this.scCompare.ResumeLayout(false);
            this.scCompare.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.SplitContainer scCompare;
        private System.Windows.Forms.DataGridView dgvItems;
        private System.Windows.Forms.DataGridViewImageColumn cKind;
        private System.Windows.Forms.DataGridViewTextBoxColumn cArea;
        private System.Windows.Forms.DataGridViewTextBoxColumn cTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn cStation;
        private System.Windows.Forms.DataGridViewTextBoxColumn cSummary;
        private System.Windows.Forms.DataGridView dgvChanges;
        private System.Windows.Forms.DataGridViewTextBoxColumn cField;
        private System.Windows.Forms.DataGridViewTextBoxColumn cOld;
        private System.Windows.Forms.DataGridViewTextBoxColumn cNew;
        private System.Windows.Forms.ToolStrip tsCompare;
        private ToolsCore.Icons.IconToolStripButton tsbCompare;
        private ToolsCore.Icons.IconToolStripButton tsbRefresh;
        private System.Windows.Forms.ToolStripSeparator tssCompare1;
        private ToolsCore.Icons.IconToolStripButton tsbAdded;
        private ToolsCore.Icons.IconToolStripButton tsbRemoved;
        private ToolsCore.Icons.IconToolStripButton tsbChanged;
        private System.Windows.Forms.ToolStripSeparator tssCompare2;
        private System.Windows.Forms.ToolStripLabel tslArea;
        private ExControls.ExToolStripComboBox tscbArea;
        private System.Windows.Forms.ToolStripLabel tslStation;
        private ExControls.ExToolStripComboBox tscbStation;
        private System.Windows.Forms.ToolStripSeparator tssCompare3;
        private ToolsCore.Icons.IconToolStripButton tsbSave;
        private ToolsCore.Icons.IconToolStripButton tsbPrint;
        private System.Windows.Forms.ToolStripLabel tslStatus;
    }
}
