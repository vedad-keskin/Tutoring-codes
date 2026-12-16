namespace Studentska.Data.Entiteti
{
    public class Grad { 

        // PK
        public int Id { get; set; }
        public string Naziv { get; set; } // Mostar
        public string Oznaka { get; set; }



        // FK -> foreign key 
        public int DrzavaId { get; set; } // 1
        public Drzava Drzava { get; set; } // nav. prop 
        // 1	Bosna i Herceogina	BIH	1



        public bool Aktivan { get; set; }


        public override string ToString()
        {
            return Naziv;
        }




    }
}
