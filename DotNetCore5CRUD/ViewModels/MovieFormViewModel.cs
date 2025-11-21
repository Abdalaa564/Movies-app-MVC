
namespace AokmMovies.ViewModels
{
    public class MovieFormViewModel
    {
        public int Id { get; set; }

        [Required, StringLength(250)]
        public string Title { get; set; } = string.Empty;

        public int Year { get; set; }

        [Range(1, 10)]
        public double Rate { get; set; }

        [Required, StringLength(2500)]
        public string Storeline { get; set; } = string.Empty;
        //دي عشان تخزن الصورة نفسها داخل قاعدة البيانات.
        public byte[] Poster { get; set; } = Array.Empty<byte>();
        //دي عشان تستقبل الصورة لما المستخدم يرفعها من خلال الـ Form.

        [AllowedExtensions(FileSettings.AllowedExtenstionsList),   //  سمة للتحقق من الامتداد
            MaxFileSize(FileSettings.MaxFileSizeInBytes)]     //  سمة للتحقق من الحجم
        [Display(Name = "Upload poster...")]
        public IFormFile? PosterFile { get; set; }

        [Display(Name = "Select Genre")]
        public byte GenreId { get; set; }

        public IEnumerable<Genre>? Genres { get; set; }
    }
}