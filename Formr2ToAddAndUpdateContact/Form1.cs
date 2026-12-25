using Contact;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Formr2ToAddAndUpdateContact
{
    public partial class FormToAddAndUpdate : Form
    {

        public FormToAddAndUpdate(int ContactID = -1)
        {
            InitializeComponent();
            ContactId = ContactID;
            if (ContactID != -1)
            {
                _Mode = enMode.Update;
            }

            else
            {
                _Mode = enMode.AddNew;
            }

        }
        int ContactId { get; set; }
        enum enMode { Update=1  , AddNew}
        enMode _Mode = enMode.AddNew;

        clsContacts _Contact;


        private void Form1_Load(object sender, EventArgs e)
        {
          
        }
        
        private void Edite()
        {
            AddorUpdateContact.Text= "Edite Contact ID: "  + ContactId;
           DataTable Dt =clsContacts.FindByID(ContactId);
            textBox1.Text = Dt.Rows[0][1].ToString();
            textBox2.Text = Dt.Rows[0][2].ToString();
            textBox3.Text = Dt.Rows[0][3].ToString();
            textBox4.Text = Dt.Rows[0][4].ToString();
            textBox5.Text = Dt.Rows[0][5].ToString();
        }
        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void SaveBT_Click(object sender, EventArgs e)
        {
            _Contact = new clsContacts(ContactId);
            _Contact.FirstName = textBox1.Text;
            _Contact.LastName = textBox2.Text;
            _Contact.Phone= textBox3.Text;
            _Contact.Email= textBox4.Text;
            _Contact.City= textBox5.Text;
            if (_Contact.save())
            {
                this.Close();
            }
            else { MessageBox.Show("Something wromg"); }

        }

        private void FormToAddAndUpdate_Load(object sender, EventArgs e)
        {
            if (_Mode == enMode.Update)
            {
                Edite();
            }
        }
    }
}
