namespace Projet_it3_2024
{
    partial class Recherche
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
            this.btnrechercher = new System.Windows.Forms.Button();
            this.txtreference = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnquitter = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtlot = new System.Windows.Forms.TextBox();
            this.Lot = new System.Windows.Forms.Label();
            this.txtorigine = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.Stock = new System.Windows.Forms.Label();
            this.txtnomproduit = new System.Windows.Forms.TextBox();
            this.cmbcategorie = new System.Windows.Forms.ComboBox();
            this.txtprix = new System.Windows.Forms.TextBox();
            this.txtstock = new System.Windows.Forms.TextBox();
            this.dtpperemtion = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnrechercher
            // 
            this.btnrechercher.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnrechercher.Location = new System.Drawing.Point(503, 42);
            this.btnrechercher.Margin = new System.Windows.Forms.Padding(4);
            this.btnrechercher.Name = "btnrechercher";
            this.btnrechercher.Size = new System.Drawing.Size(191, 40);
            this.btnrechercher.TabIndex = 90;
            this.btnrechercher.Text = "Rechercher";
            this.btnrechercher.UseVisualStyleBackColor = true;
            this.btnrechercher.Click += new System.EventHandler(this.btnrechercher_Click);
            // 
            // txtreference
            // 
            this.txtreference.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtreference.Location = new System.Drawing.Point(315, 44);
            this.txtreference.Margin = new System.Windows.Forms.Padding(4);
            this.txtreference.Name = "txtreference";
            this.txtreference.Size = new System.Drawing.Size(169, 38);
            this.txtreference.TabIndex = 87;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(27, 44);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(280, 32);
            this.label1.TabIndex = 88;
            this.label1.Text = "Reference du produit";
            // 
            // btnquitter
            // 
            this.btnquitter.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnquitter.Location = new System.Drawing.Point(700, 42);
            this.btnquitter.Margin = new System.Windows.Forms.Padding(4);
            this.btnquitter.Name = "btnquitter";
            this.btnquitter.Size = new System.Drawing.Size(128, 39);
            this.btnquitter.TabIndex = 91;
            this.btnquitter.Text = "Quitter";
            this.btnquitter.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtlot);
            this.groupBox1.Controls.Add(this.Lot);
            this.groupBox1.Controls.Add(this.txtorigine);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.Stock);
            this.groupBox1.Controls.Add(this.txtnomproduit);
            this.groupBox1.Controls.Add(this.cmbcategorie);
            this.groupBox1.Controls.Add(this.txtprix);
            this.groupBox1.Controls.Add(this.txtstock);
            this.groupBox1.Controls.Add(this.dtpperemtion);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(18, 109);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(960, 245);
            this.groupBox1.TabIndex = 89;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Information produit";
            // 
            // txtlot
            // 
            this.txtlot.Enabled = false;
            this.txtlot.Location = new System.Drawing.Point(228, 183);
            this.txtlot.Margin = new System.Windows.Forms.Padding(4);
            this.txtlot.Name = "txtlot";
            this.txtlot.Size = new System.Drawing.Size(132, 38);
            this.txtlot.TabIndex = 35;
            // 
            // Lot
            // 
            this.Lot.AutoSize = true;
            this.Lot.Location = new System.Drawing.Point(151, 187);
            this.Lot.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Lot.Name = "Lot";
            this.Lot.Size = new System.Drawing.Size(55, 32);
            this.Lot.TabIndex = 34;
            this.Lot.Text = "Lot";
            // 
            // txtorigine
            // 
            this.txtorigine.Enabled = false;
            this.txtorigine.Location = new System.Drawing.Point(228, 91);
            this.txtorigine.Margin = new System.Windows.Forms.Padding(4);
            this.txtorigine.Name = "txtorigine";
            this.txtorigine.Size = new System.Drawing.Size(326, 38);
            this.txtorigine.TabIndex = 22;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(474, 141);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(139, 32);
            this.label7.TabIndex = 33;
            this.label7.Text = "Categorie";
            // 
            // Stock
            // 
            this.Stock.AutoSize = true;
            this.Stock.Location = new System.Drawing.Point(125, 138);
            this.Stock.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Stock.Name = "Stock";
            this.Stock.Size = new System.Drawing.Size(86, 32);
            this.Stock.TabIndex = 32;
            this.Stock.Text = "Stock";
            // 
            // txtnomproduit
            // 
            this.txtnomproduit.Enabled = false;
            this.txtnomproduit.Location = new System.Drawing.Point(228, 45);
            this.txtnomproduit.Margin = new System.Windows.Forms.Padding(4);
            this.txtnomproduit.Name = "txtnomproduit";
            this.txtnomproduit.Size = new System.Drawing.Size(180, 38);
            this.txtnomproduit.TabIndex = 21;
            // 
            // cmbcategorie
            // 
            this.cmbcategorie.Enabled = false;
            this.cmbcategorie.FormattingEnabled = true;
            this.cmbcategorie.Items.AddRange(new object[] {
            "Alimentaire",
            "Cosmethisque",
            "Electronique"});
            this.cmbcategorie.Location = new System.Drawing.Point(651, 138);
            this.cmbcategorie.Margin = new System.Windows.Forms.Padding(4);
            this.cmbcategorie.Name = "cmbcategorie";
            this.cmbcategorie.Size = new System.Drawing.Size(231, 39);
            this.cmbcategorie.TabIndex = 31;
            // 
            // txtprix
            // 
            this.txtprix.Enabled = false;
            this.txtprix.Location = new System.Drawing.Point(714, 92);
            this.txtprix.Margin = new System.Windows.Forms.Padding(4);
            this.txtprix.Name = "txtprix";
            this.txtprix.Size = new System.Drawing.Size(168, 38);
            this.txtprix.TabIndex = 23;
            // 
            // txtstock
            // 
            this.txtstock.Enabled = false;
            this.txtstock.Location = new System.Drawing.Point(228, 136);
            this.txtstock.Margin = new System.Windows.Forms.Padding(4);
            this.txtstock.Name = "txtstock";
            this.txtstock.Size = new System.Drawing.Size(176, 38);
            this.txtstock.TabIndex = 30;
            // 
            // dtpperemtion
            // 
            this.dtpperemtion.Enabled = false;
            this.dtpperemtion.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpperemtion.Location = new System.Drawing.Point(682, 45);
            this.dtpperemtion.Margin = new System.Windows.Forms.Padding(4);
            this.dtpperemtion.Name = "dtpperemtion";
            this.dtpperemtion.Size = new System.Drawing.Size(200, 38);
            this.dtpperemtion.TabIndex = 29;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(27, 46);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(169, 32);
            this.label2.TabIndex = 25;
            this.label2.Text = "Nom produit";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(612, 94);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(64, 32);
            this.label5.TabIndex = 28;
            this.label5.Text = "Prix";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(23, 93);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(193, 32);
            this.label3.TabIndex = 26;
            this.label3.Text = "Pays d\'origine";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(449, 46);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(225, 32);
            this.label4.TabIndex = 27;
            this.label4.Text = "Date peremption";
            // 
            // Recherche
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1010, 366);
            this.Controls.Add(this.btnrechercher);
            this.Controls.Add(this.txtreference);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnquitter);
            this.Controls.Add(this.groupBox1);
            this.Name = "Recherche";
            this.Text = "Recherche";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnrechercher;
        private System.Windows.Forms.TextBox txtreference;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnquitter;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtlot;
        private System.Windows.Forms.Label Lot;
        private System.Windows.Forms.TextBox txtorigine;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label Stock;
        private System.Windows.Forms.TextBox txtnomproduit;
        private System.Windows.Forms.ComboBox cmbcategorie;
        private System.Windows.Forms.TextBox txtprix;
        private System.Windows.Forms.TextBox txtstock;
        private System.Windows.Forms.DateTimePicker dtpperemtion;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
    }
}