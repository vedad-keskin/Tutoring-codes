using Microsoft.EntityFrameworkCore;
using Studentska.Data.IspitIB180079;
using Studentska.Servis;
using Studentska.Servis.Servisi;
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
    public partial class frmPretragaIB180079 : Form
    {

        //StudentskaDbContext db = new StudentskaDbContext();
        StudentiKnjigeServis studentiKnjigeServis = new StudentiKnjigeServis();
        KnjigeServis knjigeServis = new KnjigeServis();



        // dft. constr.
        public frmPretragaIB180079()
        {
            InitializeComponent();

            //lblPretaga.Text = "Vedad";

            //txtPretraga.Text = "Keskin";

        }

        private void frmPretragaIB180079_Load(object sender, EventArgs e)
        {
            dgvPodaci.AutoGenerateColumns = false;

            UcitajComboBox();

            UcitajPodatke();

        }

        private void UcitajComboBox()
        {

            // 3.1 COMBO BOX -> ako cb popunjavamo iz baze

            cmbKnjiga.DataSource = knjigeServis.GetAll();

            cmbKnjiga.DisplayMember = "Naziv";

            // 3.1 COMBO BOX -> ako cmb popunjavamo rucno onda popunimo rucno a ovdje stavimo da je defaultno prvi

            cmbAktivan.SelectedIndex = 0;

        }

        private void UcitajPodatke()
        {

            // FILTERI / PRETRAGA

            // 1. CHECK BOX 

            var vracena = chbVracena.Checked; // true false

            // 2. TEXT BOX

            var filter = txtPretraga.Text.ToLower().Trim();

            // 3.1 COMBO BOX -> kada se on popunjava iz baze .. obj -> model

            var knjiga = cmbKnjiga.SelectedItem as KnjigeIB180079;

            // 3.2 COMBO BOX -> kada se on popunjava rucno .. obj -> string/int

            var aktivan = cmbAktivan.SelectedItem as string; // "Svi" "Aktivni" "Neaktivni"
            //var intaktivan = int.Parse(cmbAktivan.SelectedItem as string);

            // 4. DATE TIME PICKER -> DateTime

            var datumOd = dtpDatumOd.Value;
            var datumDo = dtpDatumDo.Value;





            // List -> vector/niz

            // podaci[0] = 1	1	1	2025-12-23 14:12:05.858335	
            // podaci[1] = 2	1	2	2025-12-26 14:12:05.858335	
            // podaci[2] = 3	2	1	2025-12-23 14:12:05.858335	
            // podaci[3] = 4	3	3	2025-12-23 14:12:05.858335	2025-12-28 14:12:05.858335


            //var podaci = db.StudentiKnjigeIB180079
            //    .Include(x => x.Student)
            //    .Include(x => x.Knjiga)
            //    .Where(x => x.Vracena == vracena)
            //    .ToList();

            var podaci = studentiKnjigeServis
                .GetAllIncluded()
                .Where(x => x.Vracena == vracena)
                .Where(x => x.Knjiga.Naziv.ToLower().Trim().Contains(filter) ||
                $"{x.Student.Ime} {x.Student.Prezime}".ToLower().Trim().Contains(filter))
                //.Where(x => x.KnjigaId == knjiga.Id)
                //.Where(x => (x.Student.Aktivan && aktivan == "Aktivni") ||
                //(!x.Student.Aktivan && aktivan == "Neaktivni") ||
                //(aktivan == "Svi"))
                //.Where(x => x.DatumIznajmljivanja >= datumOd && x.DatumIznajmljivanja <= datumDo)
                .ToList();




            //List<Data.IspitIB180079.StudentiKnjigeIB180079> filtriraniPodaci = new List<Data.IspitIB180079.StudentiKnjigeIB180079>();


            //for (int i = 0; i < podaci.Count(); i++)
            //{

            //    if (podaci[i].Vracena == vracena)
            //    {

            //        filtriraniPodaci.Add(podaci[i]);

            //    }


            //}






            dgvPodaci.DataSource = podaci;


            Text = $"Broj prikazanih podataka: {podaci.Count()}";


        }

        private void chbVracena_CheckedChanged(object sender, EventArgs e)
        {
            UcitajPodatke();
        }

        private void txtPretraga_TextChanged(object sender, EventArgs e)
        {
            UcitajPodatke();
        }

        private void cmbKnjiga_SelectedIndexChanged(object sender, EventArgs e)
        {
            UcitajPodatke();
        }

        private void cmbAktivan_SelectedIndexChanged(object sender, EventArgs e)
        {
            UcitajPodatke();
        }

        private void dtpDatumOd_ValueChanged(object sender, EventArgs e)
        {
            UcitajPodatke();
        }

        private void dtpDatumDo_ValueChanged(object sender, EventArgs e)
        {
            UcitajPodatke();
        }

        private void dgvPodaci_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {


            if(e.ColumnIndex == 6)
            {


                var odabranaStudentKnjiga = dgvPodaci.SelectedRows[0].DataBoundItem as StudentiKnjigeIB180079;



                odabranaStudentKnjiga.Vracena = true;
                odabranaStudentKnjiga.DatumVracanja = DateTime.Now;


                studentiKnjigeServis.Update(odabranaStudentKnjiga);

                UcitajPodatke();



                //MessageBox.Show($"{odabranaStudentKnjiga.Student} {odabranaStudentKnjiga.Knjiga}");


            }



        }
    }
}
