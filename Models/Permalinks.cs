using System.ComponentModel.DataAnnotations;

namespace web_application_project_3_notyourunclebob.Models {

    public class Permalinks
    {
        [Key]
        public int id { get; set; }

        [Required]
        [Url]
        [MaxLength(200)]
        public string? permalink { get; set; }

        [Required]
        [MaxLength(50)]
        public string? label { get; set; }

        [Required]
        public int? categoryId { get; set; }

        public bool pinned { get; set; }

    }

    public class Categories
    {
        [Key]
        public int id { get; set; }

        [Required]
        [MaxLength(50)]
        public string? category { get; set; }

    }
}