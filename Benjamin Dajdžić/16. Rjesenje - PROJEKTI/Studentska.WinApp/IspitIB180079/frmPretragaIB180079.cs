using Studentska.Data.IspitIB180079;
using Studentska.Servis.Servisi;
using Studentska.WinApp.Izvjestaji;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Studentska.WinApp.IspitIB180079
{
    public partial class frmPretragaIB180079 : Form
    {

        StudentiProjektiServis studentiProjektiServis = new StudentiProjektiServis();

        List<StudentiProjektiIB180079> podaci;

        public frmPretragaIB180079()
        {
            InitializeComponent();
        }

        private void frmPretragaIB180079_Load(object sender, EventArgs e)
        {

            dgvPodaci.AutoGenerateColumns = false;

            UcitajComboBox();

            UcitajPodatke();

        }

        private void UcitajComboBox()
        {
            cmbStatus.SelectedIndex = 0;

            cmbStanje.SelectedIndex = 0;

        }

        private void UcitajPodatke()
        {

            var filter = txtPretraga.Text.ToLower().Trim();

            var status = cmbStatus.SelectedItem as string;

            var stanje = cmbStanje.SelectedItem as string;



            podaci = studentiProjektiServis
                .GetAllIncluded()
                .Where(x => x.Projekat.Naziv.ToLower().Contains(filter)
                || $"{x.Student.Ime} {x.Student.Prezime}".ToLower().Contains(filter))
                .Where(x => status == "Sve" || x.Status == status)
                .Where(x => stanje == "Sve" ||
                (x.Arhivirana && stanje == "Arhivirane") ||
                (!x.Arhivirana && stanje == "Aktivne"))
                .ToList();




            if (podaci != null)
            {

                dgvPodaci.DataSource = null;
                dgvPodaci.DataSource = podaci;

            }

        }

        private void txtPretraga_TextChanged(object sender, EventArgs e)
        {
            UcitajPodatke();
        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            UcitajPodatke();
        }

        private void cmbStanje_SelectedIndexChanged(object sender, EventArgs e)
        {
            UcitajPodatke();
        }

        private void dgvPodaci_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.ColumnIndex == 7)
            {

                var odabraniStudentProjekat = dgvPodaci.SelectedRows[0].DataBoundItem as StudentiProjektiIB180079;


                if (odabraniStudentProjekat.Arhivirana)
                {
                    MessageBox.Show($"Prijava je već arhivirana", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    odabraniStudentProjekat.Arhivirana = true;

                    studentiProjektiServis.Update(odabraniStudentProjekat);

                    UcitajPodatke();

                }

            }

        }

        private void btnNoviProjekat_Click(object sender, EventArgs e)
        {

            var frmAddProjekat = new frmProjekatAddIB180079();

            if (frmAddProjekat.ShowDialog() == DialogResult.OK)
            {

                UcitajPodatke();

            }


        }

        private void btnNovaPrijava_Click(object sender, EventArgs e)
        {

            var frmAddPrijava = new frmPrijavaAddEditIB180079();

            if (frmAddPrijava.ShowDialog() == DialogResult.OK)
            {

                UcitajPodatke();

            }

        }

        private void btnPrint_Click(object sender, EventArgs e)
        {

            var frmIzvjestaj = new frmIzvjestaji(podaci);


            frmIzvjestaj.Show();


        }
    }
}
