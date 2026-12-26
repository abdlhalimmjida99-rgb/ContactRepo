using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Contact;
namespace FormContactCard
{
    public partial class clsCtrCard : UserControl
    {
        public clsCtrCard()
        {
            InitializeComponent();
        }

        private void ctrCard_Load(object sender, EventArgs e)
        {

        }
        public void  LoadinfoCard(int ID )
            {
               DataTable Dt = clsContacts.FindByID(ID);

            if (Dt.Rows.Count == 0)
            {
               
                MessageBox.Show("No contact with ID = " + ID, "Not Found");
                return;
            }

            DataRow Row = Dt.Rows[0];
            _IDlb.Text = Row["ContactID"].ToString();
            _lbFirstName.Text = Row["FirstName"].ToString();
            _LastNamelb.Text  = Row["LastName"].ToString();
            _lbPhone.Text     = Row["Phone"].ToString();
            _lbEmail.Text     = Row["Email"] == DBNull.Value ? "[No email]" : Row["Email"].ToString();
            _lbCity.Text      = Row["City"]  == DBNull.Value ? "[No city]"  : Row["City"].ToString();


        }

        private void lbPhone_Click(object sender, EventArgs e)
        {

        }

        private void lbFirstName_Click(object sender, EventArgs e)
        {

        }
    }
}
