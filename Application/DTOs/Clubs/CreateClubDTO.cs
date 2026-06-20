using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Clubs
{
    public class CreateClubDTO
    {
        public string Name { get; set; }
        public string Description { get; set; } = string.Empty;
        [MaxLength(10)]
        public string Code { get; set; }

        [MaxLength(10)]
        public string HexRepresentativeColor { get; set; } = "#808080"; //default gray
        public Guid CreatorId { get; set; }
    }
}
