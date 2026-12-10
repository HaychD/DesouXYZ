using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesouXYZ.AMF.Checksum
{
    public class TicketHeader
    {

        public string Ticket { get; set; }
        public string anyAttribute { get; set; }

        public TicketHeader(string ticket)
        {
            Ticket = ticket;
        }

    }
}
