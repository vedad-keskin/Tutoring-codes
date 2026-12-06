using Studentska.Data.IspitIB180079;
using Studentska.Servis.Servisi;
using Studentska.WinApp.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Studentska.WinApp.IspitIB180079
{
    public partial class frmKnjigaAddIB180079 : Form
    {
        KnjigeServis knjigeServis = new KnjigeServis();

        private KnjigeIB180079 knjiga; // null 


        // dft. constr. ne prima knjigu -> dodavanje nove knjige
        public frmKnjigaAddIB180079()
        {
            InitializeComponent();
        }


        // user-def. constr. prima knjigu -> ediotvanje postojece knjige
        public frmKnjigaAddIB180079(KnjigeIB180079 knjiga)
        {
            InitializeComponent();
            this.knjiga = knjiga;
        }

        private void pbSlika_DoubleClick(object sender, EventArgs e)
        {

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                // C:\Users\Administrator\Desktop\C# Repos\Slike helpers\book4.jpg
                pbSlika.Image = Image.FromFile(ofd.FileName);

            }

        }

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {


            if (ValidirajUnos())
            {

                var naziv = txtNaziv.Text;
                var autor = txtAutor.Text;

                // STRING -> INT
                var brojPrimjeraka = int.Parse(txtBrojPrimjeraka.Text);

                // IMAGE -> BYTE[]
                var slika = ImageHelper.ImageToByte(pbSlika.Image);


                if (brojPrimjeraka <= 0)
                {

                    MessageBox.Show($"Neispravan unos broj primjeraka, ne smije biti 0 ili negativna vrijednost", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                }
                else if (knjigeServis.GetAll()
                    .Exists(x => x.Naziv.ToLower().Trim() == naziv.ToLower().Trim()
                     && x.Autor.ToLower().Trim() == autor.ToLower().Trim()))
                {

                    MessageBox.Show($"Kreirana knjiga već postoji", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);


                }
                else if(knjiga == null) // ako radimo dodavanje
                {

                    //var novaKnjiga = new KnjigeIB180079();

                    //novaKnjiga.Naziv = naziv;
                    //novaKnjiga.Autor = autor;

                    var novaKnjiga = new KnjigeIB180079()
                    {
                        //Id = 4, id se nikada ne salje jer je AI 
                        Naziv = naziv,
                        Autor = autor,
                        BrojPrimjeraka = brojPrimjeraka,
                        Slika = slika
                    };

                    knjigeServis.Add(novaKnjiga);

                    DialogResult = DialogResult.OK;


                }else if (knjiga != null) // editovanje
                {

                    var untrackedKnjiga = knjigeServis.GetById(knjiga.Id);



                    untrackedKnjiga.Naziv = naziv;
                    untrackedKnjiga.Autor = autor;
                    untrackedKnjiga.BrojPrimjeraka = brojPrimjeraka;
                    untrackedKnjiga.Slika = slika;


                    knjigeServis.Update(untrackedKnjiga);

                    DialogResult = DialogResult.OK;


                }









            }


        }

        private bool ValidirajUnos()
        {

            return Helpers.Validator.ValidanUnos(pbSlika, err, "Obavezan unos")
                &&
                Helpers.Validator.ValidanUnos(txtNaziv, err, "Obavezan unos")
                &&
                Helpers.Validator.ValidanUnos(txtAutor, err, "Obavezan unos")
                &&
                Helpers.Validator.ValidanUnos(txtBrojPrimjeraka, err, "Obavezan unos");

        }

        private void frmKnjigaAddIB180079_Load(object sender, EventArgs e)
        {
            UcitajInfo();
        }

        private void UcitajInfo()
        {

            if (knjiga != null) // edit
            {

                txtNaziv.Text = knjiga.Naziv;
                txtAutor.Text = knjiga.Autor;

                // INT -> STRING
                txtBrojPrimjeraka.Text = knjiga.BrojPrimjeraka.ToString();

                // BYTE[] -> IMAGE
                pbSlika.Image = ImageHelper.ByteToImage(knjiga.Slika);
            }

        }
    }
}
