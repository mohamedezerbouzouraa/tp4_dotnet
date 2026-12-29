using MovieRental.Data;

namespace MovieRental.Repositories
{
    public class RentalRepository<T> : GenericRepository<T, RentalDbContext>, IRentalRepository<T>
        where T : class
    {
        public RentalRepository(RentalDbContext context) : base(context) { }
    }
}
