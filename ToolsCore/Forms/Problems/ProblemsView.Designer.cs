namespace ToolsCore.Forms.Problems
{
    partial class ProblemsView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProblemsView));
            this.dgvProblems = new System.Windows.Forms.DataGridView();
            this.cSeverity = new System.Windows.Forms.DataGridViewImageColumn();
            this.cCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cDescription = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cSolution = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cLocation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tsProblems = new System.Windows.Forms.ToolStrip();
            this.tsbErrors = new ToolsCore.Icons.IconToolStripButton();
            this.tssProblems1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbWarnings = new ToolsCore.Icons.IconToolStripButton();
            this.tssProblems2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbInfos = new ToolsCore.Icons.IconToolStripButton();
            this.tssProblems3 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbNavigate = new ToolsCore.Icons.IconToolStripButton();
            this.tsbFix = new ToolsCore.Icons.IconToolStripButton();
            this.tspbProgress = new System.Windows.Forms.ToolStripProgressBar();
            this.tslStatus = new System.Windows.Forms.ToolStripLabel();
            this.tstbSearch = new ToolsCore.Forms.ToolStripSearchBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProblems)).BeginInit();
            this.tsProblems.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvProblems
            // 
            this.dgvProblems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.cSeverity,
            this.cCode,
            this.cDescription,
            this.cSolution,
            this.cLocation});
            resources.ApplyResources(this.dgvProblems, "dgvProblems");
            this.dgvProblems.AllowUserToAddRows = false;
            this.dgvProblems.AllowUserToDeleteRows = false;
            this.dgvProblems.AllowUserToResizeRows = false;
            this.dgvProblems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProblems.MultiSelect = false;
            this.dgvProblems.ReadOnly = true;
            this.dgvProblems.RowHeadersVisible = false;
            this.dgvProblems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProblems.Name = "dgvProblems";
            this.dgvProblems.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProblems_CellDoubleClick);
            this.dgvProblems.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvProblems_CellFormatting);
            this.dgvProblems.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvProblems_CellMouseDown);
            this.dgvProblems.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvProblems_KeyDown);
            this.dgvProblems.SelectionChanged += new System.EventHandler(this.dgvProblems_SelectionChanged);
            // 
            // tsProblems
            // 
            this.tsProblems.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbErrors,
            this.tssProblems1,
            this.tsbWarnings,
            this.tssProblems2,
            this.tsbInfos,
            this.tssProblems3,
            this.tsbNavigate,
            this.tsbFix,
            this.tspbProgress,
            this.tslStatus,
            this.tstbSearch});
            resources.ApplyResources(this.tsProblems, "tsProblems");
            this.tsProblems.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tsProblems.ImageScalingSize = new System.Drawing.Size(16, 16);
            this.tsProblems.Padding = new System.Windows.Forms.Padding(3, 0, 1, 0);
            this.tsProblems.Name = "tsProblems";
            // 
            // tsbErrors
            // 
            resources.ApplyResources(this.tsbErrors, "tsbErrors");
            this.tsbErrors.Checked = true;
            this.tsbErrors.CheckOnClick = true;
            this.tsbErrors.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsbErrors.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tsbErrors.IconName = "status-error";
            this.tsbErrors.Name = "tsbErrors";
            this.tsbErrors.CheckedChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // tssProblems1
            // 
            resources.ApplyResources(this.tssProblems1, "tssProblems1");
            this.tssProblems1.Name = "tssProblems1";
            // 
            // tsbWarnings
            // 
            resources.ApplyResources(this.tsbWarnings, "tsbWarnings");
            this.tsbWarnings.Checked = true;
            this.tsbWarnings.CheckOnClick = true;
            this.tsbWarnings.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsbWarnings.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tsbWarnings.IconName = "status-warning";
            this.tsbWarnings.Name = "tsbWarnings";
            this.tsbWarnings.CheckedChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // tssProblems2
            // 
            resources.ApplyResources(this.tssProblems2, "tssProblems2");
            this.tssProblems2.Name = "tssProblems2";
            // 
            // tsbInfos
            // 
            resources.ApplyResources(this.tsbInfos, "tsbInfos");
            this.tsbInfos.Checked = true;
            this.tsbInfos.CheckOnClick = true;
            this.tsbInfos.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsbInfos.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tsbInfos.IconName = "status-info";
            this.tsbInfos.Name = "tsbInfos";
            this.tsbInfos.CheckedChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // tssProblems3
            // 
            resources.ApplyResources(this.tssProblems3, "tssProblems3");
            this.tssProblems3.Name = "tssProblems3";
            // 
            // tsbNavigate
            // 
            resources.ApplyResources(this.tsbNavigate, "tsbNavigate");
            this.tsbNavigate.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tsbNavigate.IconName = "target";
            this.tsbNavigate.Visible = false;
            this.tsbNavigate.Name = "tsbNavigate";
            this.tsbNavigate.Click += new System.EventHandler(this.tsbNavigate_Click);
            // 
            // tsbFix
            // 
            resources.ApplyResources(this.tsbFix, "tsbFix");
            this.tsbFix.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tsbFix.IconName = "wrench";
            this.tsbFix.Visible = false;
            this.tsbFix.Name = "tsbFix";
            this.tsbFix.Click += new System.EventHandler(this.tsbFix_Click);
            // 
            // tspbProgress
            // 
            resources.ApplyResources(this.tspbProgress, "tspbProgress");
            this.tspbProgress.Visible = false;
            this.tspbProgress.Name = "tspbProgress";
            // 
            // tslStatus
            // 
            resources.ApplyResources(this.tslStatus, "tslStatus");
            this.tslStatus.Name = "tslStatus";
            // 
            // tstbSearch
            // 
            resources.ApplyResources(this.tstbSearch, "tstbSearch");
            this.tstbSearch.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tstbSearch.AutoSize = false;
            this.tstbSearch.Name = "tstbSearch";
            this.tstbSearch.TextChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // ProblemsView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dgvProblems);
            this.Controls.Add(this.tsProblems);
            this.Name = "ProblemsView";
            resources.ApplyResources(this, "$this");
            // 
            // cSeverity
            // 
            resources.ApplyResources(this.cSeverity, "cSeverity");
            this.cSeverity.ReadOnly = true;
            this.cSeverity.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Normal;
            this.cSeverity.Name = "cSeverity";
            // 
            // cCode
            // 
            resources.ApplyResources(this.cCode, "cCode");
            this.cCode.DataPropertyName = "Code";
            this.cCode.ReadOnly = true;
            this.cCode.Name = "cCode";
            // 
            // cDescription
            // 
            resources.ApplyResources(this.cDescription, "cDescription");
            this.cDescription.DataPropertyName = "Description";
            this.cDescription.ReadOnly = true;
            this.cDescription.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.cDescription.MinimumWidth = 150;
            this.cDescription.Name = "cDescription";
            // 
            // cSolution
            // 
            resources.ApplyResources(this.cSolution, "cSolution");
            this.cSolution.DataPropertyName = "Solution";
            this.cSolution.ReadOnly = true;
            this.cSolution.Name = "cSolution";
            // 
            // cLocation
            // 
            resources.ApplyResources(this.cLocation, "cLocation");
            this.cLocation.DataPropertyName = "Location";
            this.cLocation.ReadOnly = true;
            this.cLocation.Name = "cLocation";
            this.tsProblems.ResumeLayout(false);
            this.tsProblems.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProblems)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvProblems;
        private System.Windows.Forms.DataGridViewImageColumn cSeverity;
        private System.Windows.Forms.DataGridViewTextBoxColumn cCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn cDescription;
        private System.Windows.Forms.DataGridViewTextBoxColumn cSolution;
        private System.Windows.Forms.DataGridViewTextBoxColumn cLocation;
        private System.Windows.Forms.ToolStrip tsProblems;
        private ToolsCore.Icons.IconToolStripButton tsbErrors;
        private System.Windows.Forms.ToolStripSeparator tssProblems1;
        private ToolsCore.Icons.IconToolStripButton tsbWarnings;
        private System.Windows.Forms.ToolStripSeparator tssProblems2;
        private ToolsCore.Icons.IconToolStripButton tsbInfos;
        private System.Windows.Forms.ToolStripSeparator tssProblems3;
        private ToolsCore.Icons.IconToolStripButton tsbNavigate;
        private ToolsCore.Icons.IconToolStripButton tsbFix;
        private System.Windows.Forms.ToolStripProgressBar tspbProgress;
        private System.Windows.Forms.ToolStripLabel tslStatus;
        private ToolsCore.Forms.ToolStripSearchBox tstbSearch;
    }
}
