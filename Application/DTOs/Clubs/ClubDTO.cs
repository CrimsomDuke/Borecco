using Domain.Models.Clubs;

namespace Application.DTOs.Clubs
{
    public class ClubDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string Description { get; set; } = string.Empty;
        public int MembersCount { get; set; }
        public int TotalScore { get; set; }
        public string HexRepresentativeColor { get; set; } = "#808080"; //default gray

        public static Club MapFromDTO(ClubDTO dto)
        {
            Club club = new Club();
            club.Id = dto.Id;
            club.Name = dto.Name;
            club.Description = dto.Description;
            club.Code = dto.Code;
            club.CreatedAt = dto.CreatedAt;
            club.HexRepresentativeColor = dto.HexRepresentativeColor;
            return club;
        }
    }

}
