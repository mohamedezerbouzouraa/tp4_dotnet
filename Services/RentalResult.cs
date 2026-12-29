namespace MovieRental.Services
{
    public class RentalResult
    {
        public bool Success { get; private set; }
        public string? Error { get; private set; }

        public static RentalResult Ok() => new RentalResult { Success = true };
        public static RentalResult Fail(string error) => new RentalResult { Success = false, Error = error };
    }
}
