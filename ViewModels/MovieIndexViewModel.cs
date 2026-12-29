using Microsoft.AspNetCore.Mvc.Rendering;
using MovieRental.Models;

namespace MovieRental.ViewModels
{
    public class MovieIndexViewModel
    {
        public PagedResult<Movie> Result { get; set; } = new PagedResult<Movie>();
        public string? Keyword { get; set; }
        public Guid? GenreId { get; set; }
        public bool OnlyAvailable { get; set; }
        public string SortOrder { get; set; } = "name";
        public List<SelectListItem> Genres { get; set; } = new List<SelectListItem>();

        public string NameSort => SortOrder == "name" ? "name_desc" : "name";
        public string GenreSort => SortOrder == "genre" ? "genre_desc" : "genre";
    }
}
