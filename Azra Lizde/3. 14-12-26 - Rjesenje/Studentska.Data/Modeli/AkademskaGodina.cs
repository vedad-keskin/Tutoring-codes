namespace Studentska.Data.Modeli
{
    public class AkademskaGodina
    {
        // PK -> 1,2,3,4... 
        public int Id { get; set; }


        public string Naziv { get; set; }
        public string Oznaka { get; set; }
        public bool Aktivan { get; set; }


        // friend ostream& operator << 

        public override string ToString()
        {
            return Naziv;
        }
        
    }
}
