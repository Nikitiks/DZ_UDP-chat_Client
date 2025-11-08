using DZ_UDP_chat_Client.Controller;
using DZ_UDP_chat_Client.Models;
using System.Diagnostics;
using System.Windows.Forms;
using Message = DZ_UDP_chat_Client.Models.Message;

namespace DZ_UDP_chat_Client
{
    public partial class Form1 : Form
    {
        SynchronizationContext ctx;
        CancellationTokenSource cts = new CancellationTokenSource();
        bool isJoin = false;
        Dictionary<string, FormPrivateChat> dictionary_privateChat = new Dictionary<string, FormPrivateChat>();
        public Form1()
        {
            InitializeComponent();
            ctx = SynchronizationContext.Current;
            ClientControllAsync.Start();
            ClientControllAsync.StartPrivate();
            UpdateCtxAsync();
            FormClosing += Stop;
            ClientControllAsync.NewPrivateMessage += NewMessage;
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBoxTXT.Text) && !string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                cts = new CancellationTokenSource();
                string type = " ";

                if (isJoin)
                {
                    type = "public";
                }

                ClientControllAsync.SendAsync(ctx, cts, textBoxTXT.Text, textBoxName.Text, type);


            }
        }
        private void NewMessage(Message ms)
        {
            string reciv = ms.user_name;
            if ( !dictionary_privateChat.Keys.Any(k => k == reciv))
            {
                FormPrivateChat privateChat = new FormPrivateChat(reciv);
                privateChat.Text = reciv;
                privateChat.Show();

                dictionary_privateChat.Add(reciv, privateChat);
            }
        }
        private void listBoxUsers_DoubleClick(object sender, EventArgs e)
        {
            string reciv = listBoxUsers.SelectedItem.ToString();
            if (listBoxUsers.SelectedItem != null && !dictionary_privateChat.Keys.Any(k => k == reciv))
            {
                FormPrivateChat privateChat = new FormPrivateChat(reciv);
                privateChat.Text = listBoxUsers.SelectedItem.ToString();
                privateChat.Show();

                dictionary_privateChat.Add(reciv, privateChat);
            }
                

        }
        private async void UpdateCtxAsync()
        {
            ClientControllAsync.ReceiveAsync(ctx, cts, listBoxChat, listBoxUsers);
        }

        private void Stop(object sender, EventArgs ar)
        {
            ClientControllAsync.SendAsync(ctx, cts, textBoxTXT.Text, textBoxName.Text, "disconnect");
            ClientControllAsync.Stop(cts);
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                if (!isJoin)
                {
                    ClientControllAsync.SendAsync(ctx, cts, textBoxTXT.Text, textBoxName.Text, "join");
                    isJoin = true;
                }

            }
        }
    }
}
