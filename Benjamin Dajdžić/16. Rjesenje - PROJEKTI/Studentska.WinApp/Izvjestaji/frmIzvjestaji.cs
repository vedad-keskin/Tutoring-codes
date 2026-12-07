using Microsoft.Reporting.WinForms;
using Studentska.Data.IspitIB180079;

namespace Studentska.WinApp.Izvjestaji
{
    public partial class frmIzvjestaji : Form
    {
        private List<StudentiProjektiIB180079> podaci;

        //public frmIzvjestaji()
        //{
        //    InitializeComponent();
        //    reportViewer1.LocalReport.ReportEmbeddedResource =
        //        "Studentska.WinApp.Izvjestaji.rptStudentiUplate.rdlc";
        //}

        public frmIzvjestaji(List<StudentiProjektiIB180079> podaci)
        {
            InitializeComponent();
            reportViewer1.LocalReport.ReportEmbeddedResource =
                "Studentska.WinApp.Izvjestaji.rptStudentiUplate.rdlc";
            this.podaci = podaci;
        }

        private void frmIzvjestaji_Load(object sender, EventArgs e)
        {

            UcitajReport();

            reportViewer1.RefreshReport();
        }

        private void UcitajReport()
        {


            var tblPodaci = new dsIzvjestaji.dsPodaciDataTable();


            var suma = 0;

            for (int i = 0; i < podaci.Count(); i++)
            {

                var red = tblPodaci.NewdsPodaciRow();

                red.Rb = (i + 1).ToString();
                red.Student = podaci[i].Student.ToString();
                red.Projekat = podaci[i].Projekat.ToString();
                red.Stanje = podaci[i].ArhiviranaInfo;
                red.RokZavrsetka = podaci[i].Projekat.RokZavrsetka.ToString("dd.MM.yyyy");


                //               12.12                          7.12
                var broj = podaci[i].Projekat.RokZavrsetka < DateTime.Now ? 0 : (podaci[i].Projekat.RokZavrsetka - DateTime.Now).Days;

                suma += broj;



                red.BrojDana = broj.ToString();

                tblPodaci.Rows.Add(red);

            }

            var rds = new ReportDataSource();

            rds.Value = tblPodaci;
            rds.Name = "dsPodaci";

            reportViewer1.LocalReport.DataSources.Add(rds);


            //           float
            var prosjek = podaci.Count() == 0 ? 0 : (float)suma / podaci.Count();
            //var prosjek =  (float)suma / podaci.Count();

            var rpc = new ReportParameterCollection();

            rpc.Add(new ReportParameter("prosjek", prosjek.ToString()));

            reportViewer1.LocalReport.SetParameters(rpc);






        }
    }
}
