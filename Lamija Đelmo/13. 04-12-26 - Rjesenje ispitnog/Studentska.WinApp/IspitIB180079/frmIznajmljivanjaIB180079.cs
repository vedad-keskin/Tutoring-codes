using Studentska.Data.Entiteti;
using Studentska.Data.IspitIB180079;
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

            // 3.1 COMBOBOX -> ako se cb popunjava iz baze 

            cmbKnjiga.DataSource = knjigeServis.GetAll();

            cmbKnjiga.DisplayMember = "Naziv";

            // 3.2 COMBOBOX -> ako se cb popunjava rucno

            //cmbAktivan.SelectedIndex = 0;

            cmbStudent.DataSource = studentServis.GetAll();



        }

        private void UcitajPodatke()
        {




            var podaci = studentiKnjigeServis
                .GetAllIncluded() // db.StudentiKnjige  <--> .ToList();
                .ToList(); // ToList();


            dgvPodaci.DataSource = podaci;





        }

        private void btnIznajmi_Click(object sender, EventArgs e)
        {


            var student = cmbStudent.SelectedItem as Student;

            var knjiga = cmbKnjiga.SelectedItem as KnjigeIB180079;



            if (studentiKnjigeServis.GetAll()
                .Exists(x => x.StudentId == student.Id && x.KnjigaId == knjiga.Id && !x.Vracena))
            {


                MessageBox.Show($"Student je već iznajmio tu knjigu a nije je prethodno vratio", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);


            }
            //                          C# ... 3    >=  3
            else if (studentiKnjigeServis.GetAll().Where(x => x.KnjigaId == knjiga.Id && !x.Vracena).Count() >= knjiga.BrojPrimjeraka)
            {


                MessageBox.Show($"Odabrana knjiga nema dostupnih primjeraka", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
            else
            {

                var novoIznajmljivanje = new StudentiKnjigeIB180079()
                {
                    StudentId = student.Id,
                    //Student = student,
                    KnjigaId = knjiga.Id,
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
    }
}
