using Microsoft.Reporting.WinForms;
using Studentska.Data.Entiteti;
using Studentska.Servis.Servisi;
using System.Data;

namespace Studentska.WinApp.Izvjestaji
{
    public partial class frmIzvjestaji : Form
    {
        private Student? student;

        StudentiKnjigeServis studentiKnjigeServis = new StudentiKnjigeServis();

        //public frmIzvjestaji()
        //{
        //    InitializeComponent();
        //    reportViewer1.LocalReport.ReportEmbeddedResource =
        //        "Studentska.WinApp.Izvjestaji.rptStudentiUplate.rdlc";
        //}

        public frmIzvjestaji(Student? student)
        {

            InitializeComponent();
            reportViewer1.LocalReport.ReportEmbeddedResource =
                "Studentska.WinApp.Izvjestaji.rptStudentiUplate.rdlc";

            this.student = student;
        }

        private void frmIzvjestaji_Load(object sender, EventArgs e)
        {

            UcitajReport();


            reportViewer1.RefreshReport();
        }

        private void UcitajReport()
        {

            var iznajmljivanjaStudenta = studentiKnjigeServis
                .GetAllIncluded()
                .Where(x => x.StudentId == student.Id)
                .ToList();


            var tblIzanjmljivanja = new dsIzvjestaji.dsPodaciDataTable();


            var suma = 0;

            for (int i = 0; i < iznajmljivanjaStudenta.Count(); i++)
            {

                var red = tblIzanjmljivanja.NewdsPodaciRow();

                red.Rb = (i + 1).ToString();
                red.Knjiga = iznajmljivanjaStudenta[i].Knjiga.ToString();

                red.Vracena = iznajmljivanjaStudenta[i].Vracena ? "Da" : "Ne";
                //red.Vracena = iznajmljivanjaStudenta[i].VracenaInfo ? "Da" : "Ne";
                //red.Vracena = iznajmljivanjaStudenta[i].DatumVracanja == null ? "Ne" : "Da";

                // Datum vra - Datum izn

                var datumKraj = iznajmljivanjaStudenta[i]?.DatumVracanja ?? DateTime.Now;

                // 
                var brojDana = (datumKraj - iznajmljivanjaStudenta[i].DatumIznajmljivanja).Days + 1;

                suma += brojDana;


                red.BrojDana = brojDana.ToString();


                tblIzanjmljivanja.Rows.Add(red);


            }

            var rds = new ReportDataSource();

            rds.Value = tblIzanjmljivanja;
            rds.Name = "dsPodaci";

            reportViewer1.LocalReport.DataSources.Add(rds);



            var rpc = new ReportParameterCollection();

            rpc.Add(new ReportParameter("student", student.ToString()));
            rpc.Add(new ReportParameter("broj", suma.ToString()));


            reportViewer1.LocalReport.SetParameters(rpc);








        }

    }
}
