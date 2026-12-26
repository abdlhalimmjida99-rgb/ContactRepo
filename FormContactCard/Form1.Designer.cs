namespace FormContactCard
{
    partial class clsCard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.clsCtrCard1 = new FormContactCard.clsCtrCard();
            this.SuspendLayout();
            // 
            // clsCtrCard1
            // 
            this.clsCtrCard1.Location = new System.Drawing.Point(28, 12);
            this.clsCtrCard1.Name = "clsCtrCard1";
            this.clsCtrCard1.Size = new System.Drawing.Size(311, 285);
            this.clsCtrCard1.TabIndex = 0;
            this.clsCtrCard1.Load += new System.EventHandler(this.clsCtrCard1_Load);
            // 
            // clsCard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(490, 302);
            this.Controls.Add(this.clsCtrCard1);
            this.Name = "clsCard";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.clsCard_Load_4);
            this.ResumeLayout(false);

        }

        #endregion

        private clsCtrCard clsCtrCard1;
    }
}

