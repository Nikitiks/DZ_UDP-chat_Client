using DZ_UDP_chat_Client.Controller;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DZ_UDP_chat_Client
{
    public partial class FormPrivateChat : Form
    {
        SynchronizationContext ctx;
        CancellationTokenSource cts = new CancellationTokenSource();
        static string recipient;
        public FormPrivateChat(string rec)
        {
            InitializeComponent();
            ctx = SynchronizationContext.Current;
            FormClosing += Stop;
            recipient = rec;
            UpdateCtxAsync();
        }
        private void Stop(object sender, EventArgs e)
        {
            ClientControllAsync.StopPrivate(cts);
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            
            if (!string.IsNullOrWhiteSpace(textBoxSend.Text))
            {
                cts = new CancellationTokenSource();
                ClientControllAsync.SendPrivateAsync(ctx, cts, textBoxSend.Text, recipient);
                textBoxSend.Clear();
            }
        }
        private async void UpdateCtxAsync()
        {
            ClientControllAsync.ReceivePrivateAsync(ctx, cts,textBoxChat);
        }
    }
}
