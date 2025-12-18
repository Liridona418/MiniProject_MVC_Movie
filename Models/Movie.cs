using System.ComponentModel.DataAnnotations.Schema;

namespace MiniProject_MVC_Movie.Models
{
    public class Movie
    {
        public int Id { get; set; }
        public required string Name { get; set; } //får inte skapa en Movie utan att sätta Name,för att undvika null reference exception
        public required string Genre { get; set; }//får inte skapa en Movie utan att sätta Genre
        public DateTime ReleaseDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
    }
}
