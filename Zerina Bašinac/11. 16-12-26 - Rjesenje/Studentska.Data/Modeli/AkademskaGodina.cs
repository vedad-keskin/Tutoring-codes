namespace Studentska.Data.Modeli
{
    public class AkademskaGodina
    {

        // PK -> primary key
        public int Id { get; set; }



        public string Naziv { get; set; }
        public string Oznaka { get; set; }
        public bool Aktivan { get; set; }


        // friend ostream& operator << .. 

        public override string ToString()
        {
            return Naziv;
        }

        
    }
}
