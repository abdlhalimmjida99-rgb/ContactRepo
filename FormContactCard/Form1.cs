using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FormContactCard;
using Contact;
namespace FormContactCard
{
    public partial class clsCard : Form
    {
        int _ContactID = 0;
        public clsCard(int ID)
        {
            InitializeComponent();
            _ContactID=ID;
        }

        private void ctrContactCard1_Load(object sender, EventArgs e)
        {
           
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
        }
        private void Load()
        {
          
        }

        private void clsCard_Load(object sender, EventArgs e)
        {
         
        }

        private void clsCard_Load_1(object sender, EventArgs e)
        {

        }

        private void clsCard_Load_2(object sender, EventArgs e)
        {

        }

        private void clsCard_Load_3(object sender, EventArgs e)
        {
           
        }

        private void clsCtrCard1_Load(object sender, EventArgs e)
        {
            clsCtrCard1.LoadinfoCard(_ContactID);
        }

        private void clsCard_Load_4(object sender, EventArgs e)
        {

        }
    }
}
