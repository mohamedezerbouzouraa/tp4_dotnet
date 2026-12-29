namespace MovieRental.Repositories
{
    public interface IRentalRepository<T> : IGenericRepository<T> where T : class
    {
    }
}
