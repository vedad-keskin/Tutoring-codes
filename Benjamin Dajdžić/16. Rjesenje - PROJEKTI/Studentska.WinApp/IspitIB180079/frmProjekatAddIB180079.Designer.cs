namespace Studentska.WinApp.IspitIB180079
{
    partial class frmProjekatAddIB180079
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            pbLogo = new PictureBox();
            txtNaziv = new TextBox();
            txtNapomena = new TextBox();
            txtMaxBroj = new TextBox();
            dtpRokZavrsetka = new DateTimePicker();
            chbAktivan = new CheckBox();
            btnSacuvaj = new Button();
            err = new ErrorProvider(components);
            ofd = new OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)pbLogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)err).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 12);
            label1.Name = "label1";
            label1.Size = new Size(37, 15);
            label1.TabIndex = 0;
            label1.Text = "Logo:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(236, 12);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 0;
            label2.Text = "Naziv:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(236, 65);
            label3.Name = "label3";
            label3.Size = new Size(69, 15);
            label3.TabIndex = 0;
            label3.Text = "Napomena:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(236, 153);
            label4.Name = "label4";
            label4.Size = new Size(81, 15);
            label4.TabIndex = 0;
            label4.Text = "Rok završetka:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(485, 153);
            label5.Name = "label5";
            label5.Size = new Size(130, 15);
            label5.TabIndex = 0;
            label5.Text = "Maksimalno studenata:";
            // 
            // pbLogo
            // 
            pbLogo.BorderStyle = BorderStyle.FixedSingle;
            pbLogo.Location = new Point(12, 36);
            pbLogo.Name = "pbLogo";
            pbLogo.Size = new Size(205, 212);
            pbLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            pbLogo.TabIndex = 1;
            pbLogo.TabStop = false;
            pbLogo.DoubleClick += pbLogo_DoubleClick;
            // 
            // txtNaziv
            // 
            txtNaziv.Location = new Point(236, 32);
            txtNaziv.Name = "txtNaziv";
            txtNaziv.Size = new Size(576, 23);
            txtNaziv.TabIndex = 2;
            // 
            // txtNapomena
            // 
            txtNapomena.Location = new Point(236, 83);
            txtNapomena.Multiline = true;
            txtNapomena.Name = "txtNapomena";
            txtNapomena.Size = new Size(576, 67);
            txtNapomena.TabIndex = 2;
            // 
            // txtMaxBroj
            // 
            txtMaxBroj.Location = new Point(485, 171);
            txtMaxBroj.Name = "txtMaxBroj";
            txtMaxBroj.Size = new Size(244, 23);
            txtMaxBroj.TabIndex = 2;
            // 
            // dtpRokZavrsetka
            // 
            dtpRokZavrsetka.Location = new Point(236, 171);
            dtpRokZavrsetka.Name = "dtpRokZavrsetka";
            dtpRokZavrsetka.Size = new Size(243, 23);
            dtpRokZavrsetka.TabIndex = 3;
            // 
            // chbAktivan
            // 
            chbAktivan.AutoSize = true;
            chbAktivan.Location = new Point(735, 173);
            chbAktivan.Name = "chbAktivan";
            chbAktivan.Size = new Size(66, 19);
            chbAktivan.TabIndex = 4;
            chbAktivan.Text = "Aktivan";
            chbAktivan.UseVisualStyleBackColor = true;
            // 
            // btnSacuvaj
            // 
            btnSacuvaj.Location = new Point(676, 225);
            btnSacuvaj.Name = "btnSacuvaj";
            btnSacuvaj.Size = new Size(136, 23);
            btnSacuvaj.TabIndex = 5;
            btnSacuvaj.Text = "Sačuvaj";
            btnSacuvaj.UseVisualStyleBackColor = true;
            btnSacuvaj.Click += btnSacuvaj_Click;
            // 
            // err
            // 
            err.ContainerControl = this;
            // 
            // ofd
            // 
            ofd.FileName = "openFileDialog1";
            // 
            // frmProjekatAddIB180079
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(819, 256);
            Controls.Add(btnSacuvaj);
            Controls.Add(chbAktivan);
            Controls.Add(dtpRokZavrsetka);
            Controls.Add(txtMaxBroj);
            Controls.Add(txtNapomena);
            Controls.Add(txtNaziv);
            Controls.Add(pbLogo);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmProjekatAddIB180079";
            Text = "Projekat";
            ((System.ComponentModel.ISupportInitialize)pbLogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)err).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private PictureBox pbLogo;
        private TextBox txtNaziv;
        private TextBox txtNapomena;
        private TextBox txtMaxBroj;
        private DateTimePicker dtpRokZavrsetka;
        private CheckBox chbAktivan;
        private Button btnSacuvaj;
        private ErrorProvider err;
        private OpenFileDialog ofd;
    }
}