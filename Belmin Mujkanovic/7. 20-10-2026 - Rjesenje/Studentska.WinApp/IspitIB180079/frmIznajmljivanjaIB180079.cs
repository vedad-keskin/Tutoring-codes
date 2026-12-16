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
                x.KnjigaId == knjiga.Id && x.Vracena == false)     )
            {

                MessageBox.Show($"Student {student} je već iznajmio knjigu {knjiga}","Upozorenje",MessageBoxButtons.OK,MessageBoxIcon.Warning);

            }
            //                 1 >= 2
            else if (studentiKnjigeServis.GetAll().Where(x => x.KnjigaId == knjiga.Id && x.Vracena == false).Count() >= knjiga.BrojPrimjeraka     )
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
    }
}
