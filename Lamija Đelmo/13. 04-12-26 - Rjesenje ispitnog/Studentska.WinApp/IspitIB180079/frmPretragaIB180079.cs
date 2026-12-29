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

            //lblPretraga.Text = "LAMIJA";

            //txtPretraga.Text = "DJELMO";

        }

        private void frmPretragaIB180079_Load(object sender, EventArgs e)
        {

            dgvPodaci.AutoGenerateColumns = false;

            UcitajComboBox();


            UcitajPodatke();

        }

        private void UcitajComboBox()
        {

            // 3.1 COMBOBOX -> ako se cb popunjava iz baze 

            cmbKnjiga.DataSource = knjigeServis.GetAll();

            cmbKnjiga.DisplayMember = "Naziv";

            // 3.2 COMBOBOX -> ako se cb popunjava rucno

            cmbAktivan.SelectedIndex = 0;



        }

        private void UcitajPodatke()
        {

            // FILTERI

            // 1. CHECKBOX -> bool 

            var vracena = chbVracena.Checked; // true false

            // 2. TEXTBOX -> string

            var filter = txtPretraga.Text.ToLower().Trim();

            // 3.1 COMBOBOX -> ako se cb popunjava iz baze ... obj -> Knjiga

            var knjiga = cmbKnjiga.SelectedItem as KnjigeIB180079;

            // 3.2 COMBOBOX -> ako se cb popunjava rucno ... string/int

            var aktivan = cmbAktivan.SelectedItem as string;
            //var aktivan =  int.Parse(cmbAktivan.SelectedItem as string);

            // 4. DATE TIME PICKER -> DateTime

            var datumOd = dtpDatumOd.Value;
            var datumDo = dtpDatumDo.Value;



            //            Id  StudentId  KnjigaId  DatIz        DatVr
            // podaci[0] = 1	1	        1	2025-12-23 14:12:05.858335	
            // + Student -> 1	IB250001	zj)UHb4087	Jasmin	Azemovic	0	2025-12-23 14:12:05.858335	1	1	BLOB	1

            // podaci[1] = 2	2	        2	2025-12-23 14:12:05.858335	
            // podaci[2] = 3	3	        3	2025-12-23 14:12:05.858335	


            //var podaci = db.StudentiKnjigeIB180079
            //    .Include(x => x.Student) // svaki FK se mora icludati ako ga zelimo u prikazu podataka
            //    .Include(x => x.Knjiga)
            //    .ToList();

            var podaci = studentiKnjigeServis
                .GetAllIncluded() // db.StudentiKnjige  <--> .ToList();
                                  .Where(x => x.Vracena == vracena)
                .Where(x => x.Knjiga.Naziv.ToLower().Trim().Contains(filter) ||
                $"{x.Student.Ime} {x.Student.Prezime}".ToLower().Trim().Contains(filter))
                //.Where(x => x.Knjiga.Id == knjiga.Id)
                //.Where(x => (x.Student.Aktivan && aktivan == "Aktivni") ||
                // (!x.Student.Aktivan && aktivan == "Neaktivni") ||
                // (aktivan == "Svi"))
                .Where(x => x.DatumIznajmljivanja >= datumOd
                && x.DatumIznajmljivanja <= datumDo)
                .ToList(); // ToList();



            // db.StudentiKnjige  <--> .ToList();



            //var filtriraniPodaci = new List<StudentiKnjigeIB180079>();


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

            if (e.ColumnIndex == 6)
            {

                var odabranaStudentKnjiga = dgvPodaci.SelectedRows[0].DataBoundItem as StudentiKnjigeIB180079;



                odabranaStudentKnjiga.Vracena = true;
                odabranaStudentKnjiga.DatumVracanja = DateTime.Now;


                studentiKnjigeServis.Update(odabranaStudentKnjiga);


                UcitajPodatke();





                //MessageBox.Show($"{odabranaStudentKnjiga.Student} {odabranaStudentKnjiga.Knjiga}");


            }
            else if (e.ColumnIndex == 7)
            {


                if (MessageBox.Show("Da li ste sigurni da želite pobrisati odabrani zapis?", "Pitanje", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {


                    var odabranaStudentKnjiga = dgvPodaci.SelectedRows[0].DataBoundItem as StudentiKnjigeIB180079;


                    studentiKnjigeServis.Remove(odabranaStudentKnjiga);


                    UcitajPodatke();

                }





            }



        }

        private void btnDodajKnjigu_Click(object sender, EventArgs e)
        {

            var frmAddKnjiga = new frmKnjigaAddEditIB180079();

            if (frmAddKnjiga.ShowDialog() == DialogResult.OK)
            {

                UcitajComboBox();

                UcitajPodatke();

            }


        }

        private void btnIznajmljivanja_Click(object sender, EventArgs e)
        {

            var frmIznajmljivanja = new frmIznajmljivanjaIB180079();

            if (frmIznajmljivanja.ShowDialog() == DialogResult.OK)
            {

                UcitajComboBox();

                UcitajPodatke();

            }

        }
    }
}
