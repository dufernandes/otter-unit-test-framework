namespace OtterUnitTestFramework.Forms
{
    partial class TestMessageForm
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
            this._lblClass = new System.Windows.Forms.Label();
            this._lblMethod = new System.Windows.Forms.Label();
            this._txbClass = new System.Windows.Forms.TextBox();
            this._txbMethod = new System.Windows.Forms.TextBox();
            this._btnClose = new System.Windows.Forms.Button();
            this._grbMessage = new System.Windows.Forms.GroupBox();
            this._rtbMessage = new System.Windows.Forms.RichTextBox();
            this._grbMessage.SuspendLayout();
            this.SuspendLayout();
            // 
            // _lblClass
            // 
            this._lblClass.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this._lblClass.AutoSize = true;
            this._lblClass.Location = new System.Drawing.Point(85, 35);
            this._lblClass.Name = "_lblClass";
            this._lblClass.Size = new System.Drawing.Size(74, 17);
            this._lblClass.TabIndex = 0;
            this._lblClass.Text = "Test Class";
            // 
            // _lblMethod
            // 
            this._lblMethod.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this._lblMethod.AutoSize = true;
            this._lblMethod.Location = new System.Drawing.Point(72, 58);
            this._lblMethod.Name = "_lblMethod";
            this._lblMethod.Size = new System.Drawing.Size(87, 17);
            this._lblMethod.TabIndex = 2;
            this._lblMethod.Text = "Test Method";
            // 
            // _txbClass
            // 
            this._txbClass.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this._txbClass.Location = new System.Drawing.Point(165, 30);
            this._txbClass.Name = "_txbClass";
            this._txbClass.ReadOnly = true;
            this._txbClass.Size = new System.Drawing.Size(414, 22);
            this._txbClass.TabIndex = 1;
            // 
            // _txbMethod
            // 
            this._txbMethod.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this._txbMethod.Location = new System.Drawing.Point(165, 58);
            this._txbMethod.Name = "_txbMethod";
            this._txbMethod.ReadOnly = true;
            this._txbMethod.Size = new System.Drawing.Size(414, 22);
            this._txbMethod.TabIndex = 3;
            // 
            // _btnClose
            // 
            this._btnClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this._btnClose.Location = new System.Drawing.Point(275, 340);
            this._btnClose.Name = "_btnClose";
            this._btnClose.Size = new System.Drawing.Size(75, 23);
            this._btnClose.TabIndex = 6;
            this._btnClose.Text = "Close";
            this._btnClose.UseVisualStyleBackColor = true;
            this._btnClose.Click += new System.EventHandler(this.BtnClose_Click);
            // 
            // _grbMessage
            // 
            this._grbMessage.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this._grbMessage.Controls.Add(this._rtbMessage);
            this._grbMessage.Location = new System.Drawing.Point(75, 128);
            this._grbMessage.Name = "_grbMessage";
            this._grbMessage.Size = new System.Drawing.Size(504, 206);
            this._grbMessage.TabIndex = 7;
            this._grbMessage.TabStop = false;
            this._grbMessage.Text = "Test Execution Message";
            // 
            // _rtbMessage
            // 
            this._rtbMessage.AcceptsTab = true;
            this._rtbMessage.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this._rtbMessage.Location = new System.Drawing.Point(6, 21);
            this._rtbMessage.Name = "_rtbMessage";
            this._rtbMessage.ReadOnly = true;
            this._rtbMessage.Size = new System.Drawing.Size(492, 179);
            this._rtbMessage.TabIndex = 6;
            this._rtbMessage.Text = "";
            // 
            // TestMessageForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(642, 368);
            this.Controls.Add(this._grbMessage);
            this.Controls.Add(this._btnClose);
            this.Controls.Add(this._txbMethod);
            this.Controls.Add(this._txbClass);
            this.Controls.Add(this._lblMethod);
            this.Controls.Add(this._lblClass);
            this.Name = "TestMessageForm";
            this.Text = "Test Message";
            this._grbMessage.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label _lblClass;
        private System.Windows.Forms.Label _lblMethod;
        private System.Windows.Forms.TextBox _txbClass;
        private System.Windows.Forms.TextBox _txbMethod;
        private System.Windows.Forms.Button _btnClose;
        private System.Windows.Forms.GroupBox _grbMessage;
        private System.Windows.Forms.RichTextBox _rtbMessage;
    }
}