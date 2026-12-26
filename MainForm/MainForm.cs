using Contact;
using Formr2ToAddAndUpdateContact;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
namespace MainForm
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = clsContacts.ShowAllContacts();
            LoadCity();
            label5.Text = clsContacts.CountContact().ToString();
            dataGridView1.ContextMenuStrip = contextMenuStrip1;
            comboBox1.Items.Add("Show All");

        }
          private void LoadCity()
        {
            comboBox1.Items.Clear();
            DataTable Dt = clsContacts.ShowAllContacts();

            foreach (DataRow row in Dt.Rows)
            {
                comboBox1.Items.Add(row["City"]);
            }
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null) return;

            if(comboBox1.SelectedItem.ToString() == "Show All")
            {
                dataGridView1.DataSource = clsContacts.ShowAllContacts();
            }
            else {
                dataGridView1.DataSource = clsContacts.FilterByCity(comboBox1.SelectedItem.ToString
             ());
            }
         



        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            dataGridView1.DataSource = clsContacts.SearchByName(textBox1.Text);
        
            label5.Text = dataGridView1.RowCount.ToString();


        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormToAddAndUpdate Form = new FormToAddAndUpdate();
            Form.ShowDialog();
            LoadCity();
            Form1_Load(sender, e);

        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int ID = (int)dataGridView1.CurrentRow.Cells[0].Value;
            FormToAddAndUpdate Form = new FormToAddAndUpdate(ID);
            Form.ShowDialog();
            Form1_Load(sender, e);
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int ID = (int)dataGridView1.CurrentRow.Cells[0].Value;
            if(MessageBox.Show("Are you sure do you want to delte this contact ","confirme Delete" , MessageBoxButtons.OKCancel , MessageBoxIcon.Question )== DialogResult.OK)
            {
                clsContacts.DeleteContact(ID);
            }
            Form1_Load(sender, e);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void showCardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsCard form = new clsCard((int)dataGridView1.CurrentRow.Cells[0].Value);
            form.ShowDialog();
        }
    }
}
