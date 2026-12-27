using DocumentFormat.OpenXml.Math;
using DocumentFormat.OpenXml.Office2019.Excel.RichData2;
using DocumentFormat.OpenXml.Wordprocessing;
using Studentska.Data.Entiteti;
using Studentska.Data.IspitIB180079;
using Studentska.Servis.Servisi;
using Studentska.WinApp.Izvjestaji;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Studentska.WinApp.IspitIB180079
{
    public partial class frmIznajmljivanjaIB180079 : Form
    {

        StudentiKnjigeServis studentiKnjigeServis = new StudentiKnjigeServis();
        KnjigeServis knjigeServis = new KnjigeServis();
        StudentServis studentServis = new StudentServis();

        public frmIznajmljivanjaIB180079()
        {
            InitializeComponent();
        }

        private void frmIznajmljivanjaIB180079_Load(object sender, EventArgs e)
        {

            dgvPodaci.AutoGenerateColumns = false;

            UcitajComboBox();

            UcitajPodatke();


        }

        private void UcitajComboBox()
        {

            cmbStudent.DataSource = studentServis.GetAll();

            cmbKnjiga.DataSource = knjigeServis.GetAll();

            cmbKnjiga.DisplayMember = "Naziv";

        }

        private void UcitajPodatke()
        {


            var podaci = studentiKnjigeServis
                .GetAllIncluded()
                .ToList();


            dgvPodaci.DataSource = podaci;



        }

        private void btnIznajmi_Click(object sender, EventArgs e)
        {

            var student = cmbStudent.SelectedItem as Student;

            var knjiga = cmbKnjiga.SelectedItem as KnjigeIB180079;




            if (studentiKnjigeServis.GetAll()
                .Exists(
                x => x.StudentId == student.Id
                &&
                x.KnjigaId == knjiga.Id && x.Vracena == false))
            {

                MessageBox.Show($"Student {student} je već iznajmio knjigu {knjiga}", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
            //                 1 >= 2
            else if (studentiKnjigeServis.GetAll().Where(x => x.KnjigaId == knjiga.Id && x.Vracena == false).Count() >= knjiga.BrojPrimjeraka)
            {

                MessageBox.Show($"Kniga {knjiga} nema dostupnih primjeraka.", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);


            }
            else
            {

                var novoIznajmljivanje = new StudentiKnjigeIB180079()
                {

                    StudentId = student.Id,
                    KnjigaId = knjiga.Id,
                    //Student = student,
                    DatumIznajmljivanja = DateTime.Now,
                    //DatumVracanja = null,
                    Vracena = false

                };

                studentiKnjigeServis.Add(novoIznajmljivanje);

                UcitajPodatke();

            }








        }

        private void frmIznajmljivanjaIB180079_FormClosed(object sender, FormClosedEventArgs e)
        {

            DialogResult = DialogResult.OK;

        }

        private async void btnGenerisi_Click(object sender, EventArgs e)
        {

            // 1. dio
            // -- validacije 
            // -- pokretanje threada
            // -- ako imamo combo box koji treba da izvadimo, mora se izvaditi u prvom dijelu mth

            var student = cmbStudent.SelectedItem as Student;


            await Task.Run(() => GenerisiIznajmljivanja(student));



        }

        private void GenerisiIznajmljivanja(Student? student)
        {

            // 2. dio
            // -- pohrane
            // -- kalkulacije 
            // -- sleep 



            //1   C# 10 i .NET 6 Programiranje	Mark J. Price	3	BLOB -> 1
            //2   Baze Podataka   Kenan Sarčević  2   BLOB
            //3   Uvod u Web Programiranje    Danijel Mijić   1   BLOB
            //5   Python za znatiželjne Zoran Kalafatić 3   BLOB
            //6   Java 8  Yakov Fain  5   BLOB

            var sveKnjige = knjigeServis.GetAll();

            var info = "";

            // student -> Jasmin -> 1

            var redniBroj = 1;


            for (int i = 0; i < sveKnjige.Count(); i++) // i = 0, 1, 2, 3... 
            {


                if (!studentiKnjigeServis.GetAll()
                    .Exists(x => x.StudentId == student.Id
                    && x.KnjigaId == sveKnjige[i].Id))
                {

                    Thread.Sleep(300);

                    var novoIznajmljivanje = new StudentiKnjigeIB180079()
                    {
                        StudentId = student.Id,
                        KnjigaId = sveKnjige[i].Id,
                        DatumIznajmljivanja = DateTime.Now,
                        //DatumVracanja = null,
                        Vracena = false
                    };

                    info += $"{redniBroj++}. {student} dodato zaduzenje {sveKnjige[i]}{Environment.NewLine}";



                    studentiKnjigeServis.Add(novoIznajmljivanje);

                }








            }


            Action action = () =>
            {
                // 3. dio
                // -- mbox
                // -- ispis
                // -- ucitavanja

                MessageBox.Show($"Uspješno su generisana iznajmljivanja", "Informacija", MessageBoxButtons.OK, MessageBoxIcon.Information);

                UcitajPodatke();

                txtInfo.Text = info;

            };
            BeginInvoke(action);











        }

        private void btnPotvrda_Click(object sender, EventArgs e)
        {

            var student = cmbStudent.SelectedItem as Student;


            var frmIzvjestaj = new frmIzvjestaji(student);

            frmIzvjestaj.ShowDialog();


        }
    }
}
