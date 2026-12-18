using Studentska.Data.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Studentska.Data.IspitIB180079
{
    public class StudentiKnjigeIB180079
    {

        public int Id { get; set; } // dobijemo iz baze

        public int StudentId { get; set; } // dobijemo iz baze
        public Student Student { get; set; } // nav. prop. ne dobivaju se iz baze


        public string StudentInfo => $"({Student?.Indeks ?? "N/A"}) {Student?.Ime ?? "N/A"} {Student?.Prezime ?? "N/A"}";

        public bool AktivanInfo => Student?.Aktivan ?? false;

        public int KnjigaId { get; set; } // dobijemo iz baze
        public KnjigeIB180079 Knjiga { get; set; } // nav. prop. ne dobivaju se iz baze

        public string KnjigaInfo => $"{Knjiga?.Naziv ?? "N/A"} ({Knjiga?.Autor ?? "N/A"})";


        public DateTime DatumIznajmljivanja { get; set; } // dobijemo iz baze
        public DateTime? DatumVracanja { get; set; } // dobijemo iz baze



        public bool Vracena { get; set; }

        // calc. pod.

        public bool VracenaInfo => DatumVracanja == null ? false : true;



    }
}
