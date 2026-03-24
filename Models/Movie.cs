

namespace StreamFlix.Models
{
    public class Movie//film nesnemizi temsil edicek.
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string PosterUrl { get; set; }

        public string VideoUrl { get; set; }

        public string Category { get; set; }  // ⭐ yeni alan

        public string TrailerUrl { get; set; } // 🎬 Fragman URL'si eklendi

        public string Type { get; set; } // "Film" veya "Dizi"





        public double Rating { get; set; }  // ⭐ Ortalama puan
        public int RatingCount { get; set; }  // Oy sayısı
        public bool IsFavorite { get; set; }  // ❤️ Favori durumu

        public List<UserWatchlist> Watchlists { get; set; }


       




        

    }
}
