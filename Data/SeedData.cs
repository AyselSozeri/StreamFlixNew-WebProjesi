using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StreamFlix.Models;

namespace StreamFlix.Data
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using var context = new AppDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<AppDbContext>>());

            if (!context.Movies.Any())
            {
                context.Movies.AddRange(
                    new Movie { Id = 1, Title = "EŞREF", Category = "Dram", Description = "Dramatik bir hikaye.", Type = "Dizi", Rating = 4.5, RatingCount = 2, IsFavorite = false, PosterUrl = "/images/eşref.jpg", TrailerUrl = "https://www.youtube.com/embed/EhMyPcygqLk", VideoUrl = "https://www.youtube.com/embed/IWZr0PdZfSM" },
                    new Movie { Id = 2, Title = "GEÇEN YAZ", Category = "Romantik", Description = "Romantik bir yaz hikayesi.", Type = "Film", Rating = 0, RatingCount = 0, IsFavorite = false, PosterUrl = "/images/GeçenYaz.jpg", TrailerUrl = "https://www.youtube.com/embed/Ihh-8KahJNc", VideoUrl = "https://www.hdfilmizle.to/gecen-yaz-izle/" },
                    new Movie { Id = 3, Title = "RÜZGARA BIRAK", Category = "Romantik", Description = "Duygusal bir yolculuk.", Type = "Film", Rating = 0, RatingCount = 0, IsFavorite = false, PosterUrl = "/images/Ruzgara_Birak.jpg", TrailerUrl = "https://www.youtube.com/embed/NB9yUmuDvh4", VideoUrl = "https://www.hdfilmcehennemi.nl/chasing-the-wind-1/" },
                    new Movie { Id = 4, Title = "VENOM", Category = "Aksiyon", Description = "Marvel evreninden karanlık bir anti-kahraman.", Type = "Film", Rating = 0, RatingCount = 0, IsFavorite = false, PosterUrl = "/images/venom.jpg", TrailerUrl = "https://www.youtube.com/embed/u9Mv98Gr5pY", VideoUrl = "https://www.fullhdfilmizlesene.so/film/venom-fh8/" },
                    new Movie { Id = 5, Title = "KARANTİNA", Category = "Romantik", Description = "Pandemi günlerinde geçen bir aşk hikayesi.", Type = "Film", Rating = 0, RatingCount = 0, IsFavorite = false, PosterUrl = "/images/karantina.jpg", TrailerUrl = "https://www.youtube.com/embed/1q382EL3mNA", VideoUrl = "https://www.hdfilmcehennemi.ltd/film/karantina-izle-2/" },
                    new Movie { Id = 6, Title = "HARRY POTTER5", Category = "Fantastik", Description = "Zümrüdüanka Yoldaşlığı’na katılma zamanı.", Type = "Film", Rating = 0, RatingCount = 0, IsFavorite = false, PosterUrl = "/images/harrypotter5.jpg", TrailerUrl = "https://www.youtube.com/embed/LLAaW1EgyY8", VideoUrl = "https://www.hdfilmcehennemi.nl/hd-1-harry-potter-ve-zumruduanka-yoldasligi-izle-8/" },
                    new Movie { Id = 7, Title = "We Were Liars", Description = "Yalancılar.", Type = "Dizi", PosterUrl = "https://m.media-amazon.com/images/M/MV5BNTg5NTY0NzctOTM4OC00MDQxLTliMzItOWYyN2I0OWJjZTdkXkEyXkFqcGc@._V1_FMjpg_UX1000_.jpg", Category = "Dram", TrailerUrl = "https://youtube.com/embed/uoMLuX42pCk", VideoUrl = "https://www.primevideo.com/detail/0O82AQJ6S3OMHUGC8OXCT1CAUY/ref=atv_dp_btf_el_prime_uhd_tv_resume_t1ADAAAAAA0wg0?autoplay=1&t=2734", Rating = 0, RatingCount = 0, IsFavorite = false },
                    new Movie { Id = 8, Title = "The Summer I Turned Pretty", Description = "Güzelleştiğim O Yaz.", Type = "Dizi", PosterUrl = "https://images.justwatch.com/poster/306382168/s332/sezon-2", Category = "Gençlik", TrailerUrl = "https://youtube.com/embed/gtVtE2bZLfs", VideoUrl = "https://www.primevideo.com/detail/0JZ0C5J7BFG696OA9FB3OLG8NO/ref=atv_dp_btf_el_prime_uhd_tv_resume_t1ADAAAAAA0wg0?autoplay=1&t=2540", Rating = 0, RatingCount = 0, IsFavorite = false },
                    new Movie { Id = 9, Title = "Get Out", Description = "Kapan", Type = "Film", PosterUrl = "https://m.media-amazon.com/images/I/91yhYRckRvL.jpg", Category = "Gerilim", TrailerUrl = "https://youtube.com/embed/DzfpyUB60YY", VideoUrl = "https://www.hdfilmcehennemi.nl/hd-2-get-out-izle-5/", Rating = 0, RatingCount = 0, IsFavorite = false },
                    new Movie { Id = 10, Title = "Us", Description = "Biz", Type = "Film", PosterUrl = "https://img01.imgsinemalar.com/images/afis_dev/b/biz-1660926168.jpg", Category = "Gerilim", TrailerUrl = "https://youtube.com/embed/hNCmb-4oXJA", VideoUrl = "https://www.hdfilmcehennemi.nl/biz-us-izle-hd-hdf-5/", Rating = 0, RatingCount = 0, IsFavorite = false },
                    new Movie { Id = 11, Title = "Crood'lar 2: Yeni Bir Çağ", Description = "Crood'lar 2: Yeni Bir Çağ", Type = "Film", PosterUrl = "https://img03.imgsinemalar.com/images/afis_dev/c/croodlar-2-yeni-bir-cag-1660926630.jpg", Category = "Animasyon", TrailerUrl = "https://youtube.com/embed/jm_A9yeXTuM", VideoUrl = "https://www.hdfilmizle.to/croodlar-2-yeni-bir-cag-izle/", Rating = 0, RatingCount = 0, IsFavorite = false },
                    new Movie { Id = 12, Title = "Bagman", Description = "Çantacı", Type = "Film", PosterUrl = "https://upload.wikimedia.org/wikipedia/en/2/20/BagmanPoster.jpg", Category = "Korku", TrailerUrl = "https://youtube.com/embed/slrzCgYIUPM", VideoUrl = "https://www.hdfilmcehennemi.nl/bag-man-hd-5/", Rating = 0, RatingCount = 0, IsFavorite = false }
                );

                context.SaveChanges();
            }
        }
    }
}
