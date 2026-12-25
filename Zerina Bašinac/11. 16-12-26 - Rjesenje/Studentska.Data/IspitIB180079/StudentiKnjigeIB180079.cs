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

        public int Id { get; set; } // 1

        public int StudentId { get; set; } // 1
        public Student Student { get; set; } // NULL 

        public string StudentInfo => $"({Student?.Indeks ?? "N/A"}) {Student?.Ime ?? "N/A"} {Student?.Prezime ?? "N/A"}";


        public bool AktivanInfo => Student?.Aktivan ?? false;



        public int KnjigaId { get; set; } // 1 
        public KnjigeIB180079 Knjiga { get; set; }
        public string KnjigaInfo => $"{Knjiga?.Naziv ?? "N/A"} ({Knjiga?.Autor ?? "N/A"})";





        public DateTime DatumIznajmljivanja { get; set; } // 2025-12-23 14:12:05.858335
        public DateTime? DatumVracanja { get; set; } // NULL 

        // calc. par. 
        public bool VracenaInfo => DatumVracanja == null ? false : true;

        public bool Vracena { get; set; }





    }
}
