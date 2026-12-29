namespace MovieRental.Repositories
{
    public interface ICatalogRepository<T> : IGenericRepository<T> where T : class
    {
    }
}
