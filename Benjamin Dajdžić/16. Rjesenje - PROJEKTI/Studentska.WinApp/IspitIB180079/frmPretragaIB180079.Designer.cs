namespace Studentska.WinApp.IspitIB180079
{
    partial class frmPretragaIB180079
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtPretraga = new TextBox();
            cmbStatus = new ComboBox();
            cmbStanje = new ComboBox();
            btnNoviProjekat = new Button();
            btnNovaPrijava = new Button();
            btnPrint = new Button();
            dgvPodaci = new DataGridView();
            Student = new DataGridViewTextBoxColumn();
            Projekat = new DataGridViewTextBoxColumn();
            RokZavrsetkaInfo = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            DatumPrijave = new DataGridViewTextBoxColumn();
            DatumPromjene = new DataGridViewTextBoxColumn();
            ArhiviranaInfo = new DataGridViewTextBoxColumn();
            Arhiviraj = new DataGridViewButtonColumn();
            ((System.ComponentModel.ISupportInitialize)dgvPodaci).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(218, 15);
            label1.TabIndex = 0;
            label1.Text = "Ime i prezime studenta ili naziv projetka:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(316, 9);
            label2.Name = "label2";
            label2.Size = new Size(80, 15);
            label2.TabIndex = 0;
            label2.Text = "Status prijave:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(478, 9);
            label3.Name = "label3";
            label3.Size = new Size(80, 15);
            label3.TabIndex = 0;
            label3.Text = "Stanje prijave:";
            // 
            // txtPretraga
            // 
            txtPretraga.Location = new Point(12, 27);
            txtPretraga.Name = "txtPretraga";
            txtPretraga.Size = new Size(301, 23);
            txtPretraga.TabIndex = 1;
            txtPretraga.TextChanged += txtPretraga_TextChanged;
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "Sve", "PODNESENA", "PRIHVACENA", "ODBIJENA", "ZAVRSENA" });
            cmbStatus.Location = new Point(319, 27);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(156, 23);
            cmbStatus.TabIndex = 2;
            cmbStatus.SelectedIndexChanged += cmbStatus_SelectedIndexChanged;
            // 
            // cmbStanje
            // 
            cmbStanje.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStanje.FormattingEnabled = true;
            cmbStanje.Items.AddRange(new object[] { "Sve", "Aktivne", "Arhivirane" });
            cmbStanje.Location = new Point(481, 27);
            cmbStanje.Name = "cmbStanje";
            cmbStanje.Size = new Size(156, 23);
            cmbStanje.TabIndex = 2;
            cmbStanje.SelectedIndexChanged += cmbStanje_SelectedIndexChanged;
            // 
            // btnNoviProjekat
            // 
            btnNoviProjekat.Location = new Point(708, 26);
            btnNoviProjekat.Name = "btnNoviProjekat";
            btnNoviProjekat.Size = new Size(128, 23);
            btnNoviProjekat.TabIndex = 3;
            btnNoviProjekat.Text = "Novi projekat";
            btnNoviProjekat.UseVisualStyleBackColor = true;
            btnNoviProjekat.Click += btnNoviProjekat_Click;
            // 
            // btnNovaPrijava
            // 
            btnNovaPrijava.Location = new Point(842, 26);
            btnNovaPrijava.Name = "btnNovaPrijava";
            btnNovaPrijava.Size = new Size(128, 23);
            btnNovaPrijava.TabIndex = 3;
            btnNovaPrijava.Text = "Nova prijava";
            btnNovaPrijava.UseVisualStyleBackColor = true;
            btnNovaPrijava.Click += btnNovaPrijava_Click;
            // 
            // btnPrint
            // 
            btnPrint.Location = new Point(842, 340);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(128, 23);
            btnPrint.TabIndex = 3;
            btnPrint.Text = "Print";
            btnPrint.UseVisualStyleBackColor = true;
            btnPrint.Click += btnPrint_Click;
            // 
            // dgvPodaci
            // 
            dgvPodaci.AllowUserToAddRows = false;
            dgvPodaci.AllowUserToDeleteRows = false;
            dgvPodaci.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPodaci.Columns.AddRange(new DataGridViewColumn[] { Student, Projekat, RokZavrsetkaInfo, Status, DatumPrijave, DatumPromjene, ArhiviranaInfo, Arhiviraj });
            dgvPodaci.Location = new Point(12, 56);
            dgvPodaci.Name = "dgvPodaci";
            dgvPodaci.ReadOnly = true;
            dgvPodaci.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPodaci.Size = new Size(958, 278);
            dgvPodaci.TabIndex = 4;
            dgvPodaci.CellContentClick += dgvPodaci_CellContentClick;
            // 
            // Student
            // 
            Student.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Student.DataPropertyName = "Student";
            Student.HeaderText = "Student";
            Student.Name = "Student";
            Student.ReadOnly = true;
            // 
            // Projekat
            // 
            Projekat.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Projekat.DataPropertyName = "Projekat";
            Projekat.HeaderText = "Projekat";
            Projekat.Name = "Projekat";
            Projekat.ReadOnly = true;
            // 
            // RokZavrsetkaInfo
            // 
            RokZavrsetkaInfo.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            RokZavrsetkaInfo.DataPropertyName = "RokZavrsetkaInfo";
            RokZavrsetkaInfo.HeaderText = "Rok zavrsetka";
            RokZavrsetkaInfo.Name = "RokZavrsetkaInfo";
            RokZavrsetkaInfo.ReadOnly = true;
            // 
            // Status
            // 
            Status.DataPropertyName = "Status";
            Status.HeaderText = "Status prijave";
            Status.Name = "Status";
            Status.ReadOnly = true;
            // 
            // DatumPrijave
            // 
            DatumPrijave.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            DatumPrijave.DataPropertyName = "DatumPrijave";
            DatumPrijave.HeaderText = "Prijavljen";
            DatumPrijave.Name = "DatumPrijave";
            DatumPrijave.ReadOnly = true;
            // 
            // DatumPromjene
            // 
            DatumPromjene.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            DatumPromjene.DataPropertyName = "DatumPromjene";
            DatumPromjene.HeaderText = "Promjena";
            DatumPromjene.Name = "DatumPromjene";
            DatumPromjene.ReadOnly = true;
            // 
            // ArhiviranaInfo
            // 
            ArhiviranaInfo.DataPropertyName = "ArhiviranaInfo";
            ArhiviranaInfo.HeaderText = "Stanje prijave";
            ArhiviranaInfo.Name = "ArhiviranaInfo";
            ArhiviranaInfo.ReadOnly = true;
            // 
            // Arhiviraj
            // 
            Arhiviraj.HeaderText = "";
            Arhiviraj.Name = "Arhiviraj";
            Arhiviraj.ReadOnly = true;
            Arhiviraj.Text = "Arhiviraj";
            Arhiviraj.UseColumnTextForButtonValue = true;
            // 
            // frmPretragaIB180079
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(976, 372);
            Controls.Add(dgvPodaci);
            Controls.Add(btnPrint);
            Controls.Add(btnNovaPrijava);
            Controls.Add(btnNoviProjekat);
            Controls.Add(cmbStanje);
            Controls.Add(cmbStatus);
            Controls.Add(txtPretraga);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmPretragaIB180079";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Pretraga prijava na projekte";
            Load += frmPretragaIB180079_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPodaci).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtPretraga;
        private ComboBox cmbStatus;
        private ComboBox cmbStanje;
        private Button btnNoviProjekat;
        private Button btnNovaPrijava;
        private Button btnPrint;
        private DataGridView dgvPodaci;
        private DataGridViewTextBoxColumn Student;
        private DataGridViewTextBoxColumn Projekat;
        private DataGridViewTextBoxColumn RokZavrsetkaInfo;
        private DataGridViewTextBoxColumn Status;
        private DataGridViewTextBoxColumn DatumPrijave;
        private DataGridViewTextBoxColumn DatumPromjene;
        private DataGridViewTextBoxColumn ArhiviranaInfo;
        private DataGridViewButtonColumn Arhiviraj;
    }
}