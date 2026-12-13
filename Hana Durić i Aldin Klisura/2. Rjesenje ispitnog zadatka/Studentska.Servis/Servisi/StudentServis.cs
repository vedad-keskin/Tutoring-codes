using Microsoft.EntityFrameworkCore;
using Studentska.Data.Entiteti;

namespace Studentska.Servis.Servisi
{
    public class StudentServis : BaseServis<Student>
    {

        public int GetBrojStudenata()
        {
            return _dbContext.Studenti.Count();
        }



        //     List<AkademskaGodina>
        public List<Student> GetAllIncluded()
        {
            // return db.Knjige
            return _dbContext.Set<Student>()
                .Include(x => x.Grad).ThenInclude(x => x.Drzava)
                .ToList();
        }

    }
}
