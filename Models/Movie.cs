namespace TP_Modul9_Movie.Models
{
    public class Movie
    {
        public string Title { get; set; }
        public string Director { get; set; }
        public List<string> Stars { get; set; }
        public string Description { get; set; }

        public Movie()
        {
            Title = string.Empty;
            Director = string.Empty;
            Stars = new List<string>();
            Description = string.Empty;
        }
    }
}
