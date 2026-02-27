using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Novadeci
{
    public partial class FrmPassengerTicket : Form
    {
        FrmTicketingSystem f1 = new FrmTicketingSystem();

        public FrmPassengerTicket()
        {
            InitializeComponent();
        }

        private void FrmPassengerTicket_Load(object sender, EventArgs e)
        {
            lblOriginTicket.Text = Origin;
            lblDestinationTicket.Text = Destination;
            lblQuantityTicket.Text = Quantity.ToString();
            lblTotalTicket.Text = Total;
            lblAmountPaidTicket.Text = AmountPaid;
            lblChangeTicket.Text = Change;
        }

        private String origin;
        private String destination;
        private String quantity;
        private String total;
        private String amountPaid;
        private String change;

        public String Origin
        {
            get { return origin; }
            set { origin = value; }
        }
        public String Destination
        {
            get { return destination; }
            set { destination = value; }
        }


        public String Quantity
        {
            get { return quantity; }
            set { quantity = value; }
        }

        public String Total
        {
            get { return total; }
            set { total = value; }
        }

        public String AmountPaid
        {
            get { return amountPaid; }
            set { amountPaid = value; }
        }

        public String Change
        {
            get { return change; }
            set { change = value; }
        }
    }
}
