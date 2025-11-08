using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace DZ_UDP_chat_Client.Models
{
    public class Message
    {
        public string send_ip { get; set; }
        public string end_ip { get; set; }
        public string type { get; set; }
        public string msg { get; set; }
        public string user_name { get; set; }
        public DateTime timestamp { get; set; } = DateTime.Now;
    }
}
