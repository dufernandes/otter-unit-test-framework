namespace OtterUnitTestFramework.Forms
{
    partial class OtterUnitTestFrameworkForm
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
            this._btnInitalizeTest = new System.Windows.Forms.Button();
            this._btnClose = new System.Windows.Forms.Button();
            this._btnUnselectAll = new System.Windows.Forms.Button();
            this._btnSelectAll = new System.Windows.Forms.Button();
            this._lblFilter = new System.Windows.Forms.Label();
            this._cbxClassfilter = new System.Windows.Forms.ComboBox();
            this._grbTests = new System.Windows.Forms.GroupBox();
            this._dgvTests = new System.Windows.Forms.DataGridView();
            this._grpTestLog = new System.Windows.Forms.GroupBox();
            this._rtbTests = new System.Windows.Forms.RichTextBox();
            this._grbTests.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._dgvTests)).BeginInit();
            this._grpTestLog.SuspendLayout();
            this.SuspendLayout();
            // 
            // _btnInitalizeTest
            // 
            this._btnInitalizeTest.Location = new System.Drawing.Point(15, 21);
            this._btnInitalizeTest.Name = "_btnInitalizeTest";
            this._btnInitalizeTest.Size = new System.Drawing.Size(90, 23);
            this._btnInitalizeTest.TabIndex = 0;
            this._btnInitalizeTest.Text = "Start Test";
            this._btnInitalizeTest.UseVisualStyleBackColor = true;
            this._btnInitalizeTest.Click += new System.EventHandler(this.BtnInitalizeTest_Click);
            // 
            // _btnClose
            // 
            this._btnClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this._btnClose.Location = new System.Drawing.Point(352, 539);
            this._btnClose.Name = "_btnClose";
            this._btnClose.Size = new System.Drawing.Size(75, 23);
            this._btnClose.TabIndex = 9;
            this._btnClose.Text = "Close";
            this._btnClose.UseVisualStyleBackColor = true;
            this._btnClose.Click += new System.EventHandler(this.BtnClose_Click);
            // 
            // _btnUnselectAll
            // 
            this._btnUnselectAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btnUnselectAll.Location = new System.Drawing.Point(696, 57);
            this._btnUnselectAll.Name = "_btnUnselectAll";
            this._btnUnselectAll.Size = new System.Drawing.Size(96, 23);
            this._btnUnselectAll.TabIndex = 5;
            this._btnUnselectAll.Text = "Unselect All";
            this._btnUnselectAll.UseVisualStyleBackColor = true;
            this._btnUnselectAll.Click += new System.EventHandler(this.BtnUnselectAll_Click);
            // 
            // _btnSelectAll
            // 
            this._btnSelectAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btnSelectAll.Location = new System.Drawing.Point(594, 57);
            this._btnSelectAll.Name = "_btnSelectAll";
            this._btnSelectAll.Size = new System.Drawing.Size(96, 23);
            this._btnSelectAll.TabIndex = 4;
            this._btnSelectAll.Text = "Select All";
            this._btnSelectAll.UseVisualStyleBackColor = true;
            this._btnSelectAll.Click += new System.EventHandler(this.BtnSelectAll_Click);
            // 
            // _lblFilter
            // 
            this._lblFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._lblFilter.AutoSize = true;
            this._lblFilter.Location = new System.Drawing.Point(199, 63);
            this._lblFilter.Name = "_lblFilter";
            this._lblFilter.Size = new System.Drawing.Size(96, 17);
            this._lblFilter.TabIndex = 2;
            this._lblFilter.Text = "Filter by Class";
            // 
            // _cbxClassfilter
            // 
            this._cbxClassfilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._cbxClassfilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cbxClassfilter.FormattingEnabled = true;
            this._cbxClassfilter.Location = new System.Drawing.Point(301, 57);
            this._cbxClassfilter.Name = "_cbxClassfilter";
            this._cbxClassfilter.Size = new System.Drawing.Size(262, 24);
            this._cbxClassfilter.TabIndex = 3;
            this._cbxClassfilter.SelectedIndexChanged += new System.EventHandler(this.CbxClassfilter_SelectedIndexChanged);
            // 
            // _grbTests
            // 
            this._grbTests.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this._grbTests.Controls.Add(this._dgvTests);
            this._grbTests.Location = new System.Drawing.Point(15, 86);
            this._grbTests.Name = "_grbTests";
            this._grbTests.Size = new System.Drawing.Size(777, 271);
            this._grbTests.TabIndex = 10;
            this._grbTests.TabStop = false;
            this._grbTests.Text = "Tests";
            // 
            // _dgvTests
            // 
            this._dgvTests.AllowUserToAddRows = false;
            this._dgvTests.AllowUserToDeleteRows = false;
            this._dgvTests.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this._dgvTests.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this._dgvTests.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this._dgvTests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this._dgvTests.Location = new System.Drawing.Point(6, 21);
            this._dgvTests.Name = "_dgvTests";
            this._dgvTests.RowTemplate.Height = 24;
            this._dgvTests.Size = new System.Drawing.Size(765, 244);
            this._dgvTests.TabIndex = 7;
            this._dgvTests.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.DgvTests_MouseDoubleClick);
            // 
            // _grpTestLog
            // 
            this._grpTestLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this._grpTestLog.Controls.Add(this._rtbTests);
            this._grpTestLog.Location = new System.Drawing.Point(21, 377);
            this._grpTestLog.Name = "_grpTestLog";
            this._grpTestLog.Size = new System.Drawing.Size(771, 156);
            this._grpTestLog.TabIndex = 11;
            this._grpTestLog.TabStop = false;
            this._grpTestLog.Text = "Tests Log";
            // 
            // _rtbTests
            // 
            this._rtbTests.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this._rtbTests.Location = new System.Drawing.Point(6, 21);
            this._rtbTests.Name = "_rtbTests";
            this._rtbTests.ReadOnly = true;
            this._rtbTests.Size = new System.Drawing.Size(759, 129);
            this._rtbTests.TabIndex = 9;
            this._rtbTests.Text = "";
            // 
            // OtterUnitTestFrameworkForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(804, 575);
            this.Controls.Add(this._grpTestLog);
            this.Controls.Add(this._grbTests);
            this.Controls.Add(this._cbxClassfilter);
            this.Controls.Add(this._lblFilter);
            this.Controls.Add(this._btnSelectAll);
            this.Controls.Add(this._btnUnselectAll);
            this.Controls.Add(this._btnClose);
            this.Controls.Add(this._btnInitalizeTest);
            this.Name = "OtterUnitTestFrameworkForm";
            this.Text = "Otter Unit Test Framework";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.OtterUnitTestFrameworkForm_FormClosing);
            this.Load += new System.EventHandler(this.OtterUnitTestFrameworkForm_Load);
            this._grbTests.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._dgvTests)).EndInit();
            this._grpTestLog.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button _btnInitalizeTest;
        private System.Windows.Forms.Button _btnClose;
        private System.Windows.Forms.Button _btnUnselectAll;
        private System.Windows.Forms.Button _btnSelectAll;
        private System.Windows.Forms.Label _lblFilter;
        private System.Windows.Forms.ComboBox _cbxClassfilter;
        private System.Windows.Forms.GroupBox _grbTests;
        private System.Windows.Forms.DataGridView _dgvTests;
        private System.Windows.Forms.GroupBox _grpTestLog;
        private System.Windows.Forms.RichTextBox _rtbTests;
    }
}

