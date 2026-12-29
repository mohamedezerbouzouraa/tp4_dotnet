using MovieRental.Data;

namespace MovieRental.Repositories
{
    public class CatalogRepository<T> : GenericRepository<T, CatalogDbContext>, ICatalogRepository<T>
        where T : class
    {
        public CatalogRepository(CatalogDbContext context) : base(context) { }
    }
}
