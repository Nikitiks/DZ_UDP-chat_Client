namespace DZ_UDP_chat_Client
{
    partial class FormPrivateChat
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
            textBoxSend = new TextBox();
            textBoxChat = new TextBox();
            btnSend = new Button();
            SuspendLayout();
            // 
            // textBoxSend
            // 
            textBoxSend.Location = new Point(26, 406);
            textBoxSend.Multiline = true;
            textBoxSend.Name = "textBoxSend";
            textBoxSend.Size = new Size(447, 32);
            textBoxSend.TabIndex = 0;
            // 
            // textBoxChat
            // 
            textBoxChat.Location = new Point(26, 12);
            textBoxChat.Multiline = true;
            textBoxChat.Name = "textBoxChat";
            textBoxChat.ReadOnly = true;
            textBoxChat.Size = new Size(447, 388);
            textBoxChat.TabIndex = 1;
            // 
            // btnSend
            // 
            btnSend.Location = new Point(489, 406);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(75, 32);
            btnSend.TabIndex = 2;
            btnSend.Text = "Send";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // FormPrivateChat
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(585, 450);
            Controls.Add(btnSend);
            Controls.Add(textBoxChat);
            Controls.Add(textBoxSend);
            Name = "FormPrivateChat";
            Text = "FormPrivateChat";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxSend;
        private TextBox textBoxChat;
        private Button btnSend;
    }
}