using Studentska.Data.Entiteti;
using Studentska.Data.IspitIB180079;
using Studentska.Servis.Servisi;
using Studentska.WinApp.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Studentska.WinApp.IspitIB180079
{
    public partial class frmPrijavaAddEditIB180079 : Form
    {

        StudentServis studentServis = new StudentServis();
        ProjektiServis projektiServis = new ProjektiServis();
        StudentiProjektiServis studentiProjektiServis = new StudentiProjektiServis();

        public frmPrijavaAddEditIB180079()
        {
            InitializeComponent();
        }

        private void frmPrijavaAddEditIB180079_Load(object sender, EventArgs e)
        {
            UcitajComboBox();
        }

        private void UcitajComboBox()
        {

            cmbStudent.DataSource = studentServis.GetAll();

            cmbProjekat.DataSource = projektiServis
                .GetAll()
                .Where(x => x.Aktivan)
                .ToList();

            cmbStatus.SelectedIndex = 0;

            cmbStatus.Enabled = false;

        }

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            if (ValidirajUnos())
            {

                var student = cmbStudent.SelectedItem as Student;
                var projekat = cmbProjekat.SelectedItem as ProjektiIB180079;

                var status = cmbStatus.SelectedItem as string;

                var datumPrijave = dtpDatumPrijave.Value;


                if (datumPrijave > projekat.RokZavrsetka)
                {

                    MessageBox.Show($"Datum prijave ne smije biti veći od roka završetka projekta na koji se korisnik prijavljuje", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                }
                else if (
                    studentiProjektiServis.GetAll()
                    .Exists(x => x.StudentId == student.Id && x.ProjekatId == projekat.Id && !x.Arhivirana))
                {

                    MessageBox.Show($"Student {student} već ima aktivnu prijavu na projekat {projekat}", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                }
                else
                {

                    var novaPrijava = new StudentiProjektiIB180079()
                    {
                        StudentId = student.Id,
                        ProjekatId = projekat.Id,
                        Status = status,
                        DatumPrijave = datumPrijave,
                        DatumPromjene = DateTime.Now,
                        Arhivirana = false
                    };

                    studentiProjektiServis.Add(novaPrijava);

                    DialogResult = DialogResult.OK;


                }






            }
        }

        private bool ValidirajUnos()
        {
            return Validator.ValidanUnos(cmbStatus, err, "Obavezan unos") &&
                Validator.ValidanUnos(cmbProjekat, err, "Obavezan unos") &&
                Validator.ValidanUnos(cmbStudent, err, "Obavezan unos");
        }

        private async void btnGenerisi_Click(object sender, EventArgs e)
        {
            // 1. validacije
            // 2. combo box
            // 3. thread


            var student = cmbStudent.SelectedItem as Student;


            await Task.Run(() => GenerisiPrijave(student));


        }

        private void GenerisiPrijave(Student? student)
        {

            // 1. kalkulacije
            // 2. sleep
            // 3. pohrane

            var aktivniProjekti = projektiServis
                .GetAll()
                .Where(x => x.Aktivan && x.RokZavrsetka > DateTime.Now)
                .ToList();

            var info = "";

            //var brojac = 0;


            for (int i = 0; i < aktivniProjekti.Count(); i++)
            {

                if (!studentiProjektiServis.GetAll()
                    .Exists(x => x.StudentId == student.Id && x.ProjekatId == aktivniProjekti[i].Id && !x.Arhivirana))
                {

                    Thread.Sleep(300);

                    var novaPrijava = new StudentiProjektiIB180079()
                    {
                        StudentId = student.Id,
                        ProjekatId = aktivniProjekti[i].Id,
                        DatumPrijave = DateTime.Now,
                        Status = "PODNESENA",
                        DatumPromjene = DateTime.Now,
                        Arhivirana = false
                    };

                    studentiProjektiServis.Add(novaPrijava);

                    info += $"Dodata prijava na projekat \"{aktivniProjekti[i]}\" - studentu {student}.{Environment.NewLine}";

                    //brojac++;

                }


            }




            Action action = () =>
            {
                // 1. mbox
                // 2. ispis
                // 3. ucitavanja

                if (info == "")
                //if(brojac == 0)
                {
                    MessageBox.Show($"Ne postoje prijave koje zadovoljavaju date uslove", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);


                }
                else
                {

                    MessageBox.Show($"Uspješno su generisane prijave", "Informacija", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    txtInfo.Text = info;

                }




            };
            BeginInvoke(action);





        }

        private void frmPrijavaAddEditIB180079_FormClosed(object sender, FormClosedEventArgs e)
        {
            DialogResult = DialogResult.OK;
        }
    }
}
