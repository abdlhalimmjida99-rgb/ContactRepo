namespace Formr2ToAddAndUpdateContact
{
    partial class FormToAddAndUpdate
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.FirstNamelb = new System.Windows.Forms.Label();
            this.LastNamelb = new System.Windows.Forms.Label();
            this.Phonelb = new System.Windows.Forms.Label();
            this.Emaillb = new System.Windows.Forms.Label();
            this.Citylb = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.AddorUpdateContact = new System.Windows.Forms.Label();
            this.SaveBT = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // FirstNamelb
            // 
            this.FirstNamelb.AutoSize = true;
            this.FirstNamelb.Location = new System.Drawing.Point(42, 78);
            this.FirstNamelb.Name = "FirstNamelb";
            this.FirstNamelb.Size = new System.Drawing.Size(94, 20);
            this.FirstNamelb.TabIndex = 0;
            this.FirstNamelb.Text = "First Name: ";
            // 
            // LastNamelb
            // 
            this.LastNamelb.AutoSize = true;
            this.LastNamelb.Location = new System.Drawing.Point(42, 119);
            this.LastNamelb.Name = "LastNamelb";
            this.LastNamelb.Size = new System.Drawing.Size(90, 20);
            this.LastNamelb.TabIndex = 1;
            this.LastNamelb.Text = "Last Name:";
            // 
            // Phonelb
            // 
            this.Phonelb.AutoSize = true;
            this.Phonelb.Location = new System.Drawing.Point(42, 160);
            this.Phonelb.Name = "Phonelb";
            this.Phonelb.Size = new System.Drawing.Size(55, 20);
            this.Phonelb.TabIndex = 2;
            this.Phonelb.Text = "Phone";
            // 
            // Emaillb
            // 
            this.Emaillb.AutoSize = true;
            this.Emaillb.Location = new System.Drawing.Point(42, 204);
            this.Emaillb.Name = "Emaillb";
            this.Emaillb.Size = new System.Drawing.Size(48, 20);
            this.Emaillb.TabIndex = 3;
            this.Emaillb.Text = "Email";
            // 
            // Citylb
            // 
            this.Citylb.AutoSize = true;
            this.Citylb.Location = new System.Drawing.Point(42, 252);
            this.Citylb.Name = "Citylb";
            this.Citylb.Size = new System.Drawing.Size(43, 20);
            this.Citylb.TabIndex = 4;
            this.Citylb.Text = "City: ";
            this.Citylb.Click += new System.EventHandler(this.label5_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(142, 75);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(168, 26);
            this.textBox1.TabIndex = 5;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(142, 116);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(168, 26);
            this.textBox2.TabIndex = 6;
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(142, 160);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(168, 26);
            this.textBox3.TabIndex = 7;
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(142, 204);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(168, 26);
            this.textBox4.TabIndex = 8;
            // 
            // textBox5
            // 
            this.textBox5.Location = new System.Drawing.Point(142, 249);
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new System.Drawing.Size(168, 26);
            this.textBox5.TabIndex = 9;
            // 
            // AddorUpdateContact
            // 
            this.AddorUpdateContact.AutoSize = true;
            this.AddorUpdateContact.Location = new System.Drawing.Point(342, 23);
            this.AddorUpdateContact.Name = "AddorUpdateContact";
            this.AddorUpdateContact.Size = new System.Drawing.Size(133, 20);
            this.AddorUpdateContact.TabIndex = 10;
            this.AddorUpdateContact.Text = "Add New Contact";
            // 
            // SaveBT
            // 
            this.SaveBT.Location = new System.Drawing.Point(153, 344);
            this.SaveBT.Name = "SaveBT";
            this.SaveBT.Size = new System.Drawing.Size(175, 62);
            this.SaveBT.TabIndex = 11;
            this.SaveBT.Text = "Save";
            this.SaveBT.UseVisualStyleBackColor = true;
            this.SaveBT.Click += new System.EventHandler(this.SaveBT_Click);
            // 
            // FormToAddAndUpdate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.SaveBT);
            this.Controls.Add(this.AddorUpdateContact);
            this.Controls.Add(this.textBox5);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.Citylb);
            this.Controls.Add(this.Emaillb);
            this.Controls.Add(this.Phonelb);
            this.Controls.Add(this.LastNamelb);
            this.Controls.Add(this.FirstNamelb);
            this.Name = "FormToAddAndUpdate";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.FormToAddAndUpdate_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label FirstNamelb;
        private System.Windows.Forms.Label LastNamelb;
        private System.Windows.Forms.Label Phonelb;
        private System.Windows.Forms.Label Emaillb;
        private System.Windows.Forms.Label Citylb;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.Label AddorUpdateContact;
        private System.Windows.Forms.Button SaveBT;
    }
}

