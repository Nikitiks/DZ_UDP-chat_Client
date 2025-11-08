namespace DZ_UDP_chat_Client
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
            listBoxChat = new ListBox();
            textBoxName = new TextBox();
            textBoxTXT = new TextBox();
            label1 = new Label();
            label2 = new Label();
            btnSend = new Button();
            listBoxUsers = new ListBox();
            btnConnect = new Button();
            SuspendLayout();
            // 
            // listBoxChat
            // 
            listBoxChat.FormattingEnabled = true;
            listBoxChat.Location = new Point(30, 287);
            listBoxChat.Name = "listBoxChat";
            listBoxChat.Size = new Size(303, 319);
            listBoxChat.TabIndex = 0;
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(30, 43);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(140, 23);
            textBoxName.TabIndex = 1;
            // 
            // textBoxTXT
            // 
            textBoxTXT.Location = new Point(30, 115);
            textBoxTXT.Multiline = true;
            textBoxTXT.Name = "textBoxTXT";
            textBoxTXT.Size = new Size(448, 70);
            textBoxTXT.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 25);
            label1.Name = "label1";
            label1.Size = new Size(39, 15);
            label1.TabIndex = 3;
            label1.Text = "Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(34, 97);
            label2.Name = "label2";
            label2.Size = new Size(53, 15);
            label2.TabIndex = 4;
            label2.Text = "Message";
            // 
            // btnSend
            // 
            btnSend.Location = new Point(34, 217);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(87, 35);
            btnSend.TabIndex = 7;
            btnSend.Text = "Send";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // listBoxUsers
            // 
            listBoxUsers.FormattingEnabled = true;
            listBoxUsers.Location = new Point(356, 287);
            listBoxUsers.Name = "listBoxUsers";
            listBoxUsers.Size = new Size(122, 319);
            listBoxUsers.TabIndex = 8;
            listBoxUsers.MouseDoubleClick += listBoxUsers_DoubleClick;
            // 
            // btnConnect
            // 
            btnConnect.Location = new Point(223, 43);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(87, 23);
            btnConnect.TabIndex = 9;
            btnConnect.Text = "Connect";
            btnConnect.UseVisualStyleBackColor = true;
            btnConnect.Click += btnConnect_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(505, 618);
            Controls.Add(btnConnect);
            Controls.Add(listBoxUsers);
            Controls.Add(btnSend);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBoxTXT);
            Controls.Add(textBoxName);
            Controls.Add(listBoxChat);
            Name = "Form1";
            Text = "Client";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBoxChat;
        private TextBox textBoxName;
        private TextBox textBoxTXT;
        private Label label1;
        private Label label2;
        private Button btnSend;
        private ListBox listBoxUsers;
        private Button btnConnect;
    }
}
