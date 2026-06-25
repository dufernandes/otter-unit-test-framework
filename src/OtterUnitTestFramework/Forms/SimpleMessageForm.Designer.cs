namespace OtterUnitTestFramework.Forms
{
    partial class SimpleMessageForm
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
            this._grpMessage = new System.Windows.Forms.GroupBox();
            this._rtbMessage = new System.Windows.Forms.RichTextBox();
            this._btnClose = new System.Windows.Forms.Button();
            this._grpMessage.SuspendLayout();
            this.SuspendLayout();
            // 
            // _grpMessage
            // 
            this._grpMessage.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this._grpMessage.Controls.Add(this._rtbMessage);
            this._grpMessage.Location = new System.Drawing.Point(12, 12);
            this._grpMessage.Name = "_grpMessage";
            this._grpMessage.Size = new System.Drawing.Size(530, 274);
            this._grpMessage.TabIndex = 0;
            this._grpMessage.TabStop = false;
            this._grpMessage.Text = "Message";
            // 
            // _rtbMessage
            // 
            this._rtbMessage.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this._rtbMessage.Location = new System.Drawing.Point(6, 21);
            this._rtbMessage.Name = "_rtbMessage";
            this._rtbMessage.ReadOnly = true;
            this._rtbMessage.Size = new System.Drawing.Size(518, 247);
            this._rtbMessage.TabIndex = 0;
            this._rtbMessage.Text = "";
            // 
            // _btnClose
            // 
            this._btnClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this._btnClose.Location = new System.Drawing.Point(240, 296);
            this._btnClose.Name = "_btnClose";
            this._btnClose.Size = new System.Drawing.Size(75, 23);
            this._btnClose.TabIndex = 1;
            this._btnClose.Text = "Close";
            this._btnClose.UseVisualStyleBackColor = true;
            this._btnClose.Click += new System.EventHandler(this.BtnClose_Click);
            // 
            // SimpleMessageForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(554, 331);
            this.Controls.Add(this._btnClose);
            this.Controls.Add(this._grpMessage);
            this.Name = "SimpleMessageForm";
            this.Text = "Otter Unit Test Framework";
            this._grpMessage.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox _grpMessage;
        private System.Windows.Forms.RichTextBox _rtbMessage;
        private System.Windows.Forms.Button _btnClose;
    }
}