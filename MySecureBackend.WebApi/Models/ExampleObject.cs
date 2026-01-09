using System.ComponentModel.DataAnnotations;

namespace MySecureBackend.WebApi.Models
{
    public class ExampleObject
    {
        public Guid Id { get; set; }

        [Required]
        public required string Name { get; set; }

        [Range(1,10)]
        public int Number { get; set; }
    }
}
