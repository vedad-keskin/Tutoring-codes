using Microsoft.EntityFrameworkCore;

namespace Studentska.Servis.Servisi
{



    //                      T -> AkademskaGodina
    public abstract class BaseServis<T> where T : class
    {
        protected StudentskaDbContext _dbContext = new StudentskaDbContext();



        // List<AkademskaGodina>
        public List<T> GetAll()
        {

            //var podaci = db.StudentiKnjigeIB180079
            //    .Include(x => x.Student)
            //    .Include(x => x.Knjiga)
            //    .ToList();


            return _dbContext
                .Set<T>()
                .ToList();



        }     
        


        public void Add(T obj)
        {
            _dbContext.Set<T>().Add(obj);
            _dbContext.SaveChanges();
        }

        public void Update(T obj)
        {
            _dbContext.Set<T>().Update(obj);
            _dbContext.SaveChanges();
        }

        public void Remove(T obj)
        {
            _dbContext.Set<T>().Remove(obj);
            _dbContext.SaveChanges();
        }



        public T? GetById(int id)
        {
            return _dbContext.Set<T>().Find(id);
        }





    }
}
