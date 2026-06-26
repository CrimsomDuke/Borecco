using Application.DTOs.Clubs;
using Application.DTOs.User;
using Application.Profiling.Users;
using Domain.Models.Clubs;
using Domain.Models.Users;
using Domain.Repositories.Clubs;
using Domain.Repositories.Users;
using Domain.UnitOfWork;
using Infraestructure.Context;
using Shared.Pagination;

namespace Application.Services.Clubs
{
    public class ClubService : IClubService
    {
        private readonly IClubRepository _clubRepository;
        private readonly IUserRepository _userRepository;
        private readonly ApplicationDbContext _context;

        private readonly IUnitOfWork _unitOfWork;

        public ClubService(IClubRepository clubRepository, IUserRepository userRepository,
                IUnitOfWork unitOfWork, ApplicationDbContext context)
        {
            _clubRepository = clubRepository;
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _context = context;
        }

        public async Task<ClubDTO> CreateClub(CreateClubDTO createClubDTO)
        {
            // Validate if club code already exists
            var existingClub = await _clubRepository.GetClubByNameAsync(createClubDTO.Name);
            if (existingClub != null)
            {
                throw new ArgumentException($"A club with the name '{createClubDTO.Name}' already exists.");
            }

            string uniqueCode = await GenerateUniqueClubCode(createClubDTO.Name);

            // Create new club entity
            var club = new Club
            {
                Id = Guid.NewGuid(),
                Name = createClubDTO.Name,
                Description = createClubDTO.Description,
                Code = uniqueCode,
                HexRepresentativeColor = createClubDTO.HexRepresentativeColor,
                CreatedAt = DateTime.UtcNow,
                Members = new List<User>()
            };

            // Add creator as first member
            var creator = await _userRepository.GetByIdAsync(createClubDTO.CreatorId);
            if (creator == null)
            {
                throw new KeyNotFoundException($"User with ID {createClubDTO.CreatorId} not found.");
            }

            club.Members.Add(creator);

            // Save to database
            var createdClub = await _clubRepository.CreateAsync(club);

            await _unitOfWork.Commit();

            // Map to DTO
            return MapToClubDTO(createdClub);
        }

        private async Task<string> GenerateUniqueClubCode(string name)
        {
            string baseCode = new string(name.Where(char.IsLetterOrDigit).Take(3).ToArray()).ToUpper();
            // Generate a random number and append it to the base code
            Random random = new Random();
            int randomNumber = random.Next(1000, 10000); // Generate a 4-digit random number
            return $"{baseCode}{randomNumber}";
        }

        public async Task<ClubDTO> GetClubById(Guid id)
        {
            var club = await _clubRepository.GetClubWithMembersAsync(id);

            if (club == null)
            {
                throw new KeyNotFoundException($"Club with ID {id} not found.");
            }

            return MapToClubDTO(club);
        }

        public async Task<PagedBasedResult<ClubDTO>> GetTopClubs(int limit)
        {
            var result = new PagedBasedResult<ClubDTO>();

            try
            {
                var clubs = await _clubRepository.GetTopClubsAsync(limit);

                result.Items = clubs.Select(c => MapToClubDTO(c)).ToList();
                result.TotalCount = result.Items.Count;
                result.PageSize = limit;
                result.PageNumber = 0;
                result.IsSuccess = true;
            }
            catch (Exception ex)
            {
                result.IsSuccess = false;
                result.ErrorMessage = ex.Message;
            }

            return result;
        }

        public async Task<PagedBasedResult<ClubDTO>> GetTopClubsByTotalScore(int limit)
        {
            var result = new PagedBasedResult<ClubDTO>();

            try
            {
                var clubs = await _clubRepository.GetTopClubsByTotalScore(limit);

                result.Items = clubs.Select(c => MapToClubDTO(c)).ToList();
                result.TotalCount = result.Items.Count;
                result.PageSize = limit;
                result.PageNumber = 0;
                result.IsSuccess = true;
            }
            catch (Exception ex)
            {
                result.IsSuccess = false;
                result.ErrorMessage = ex.Message;
            }

            return result;
        }

        public async Task<ClubDTO> JoinClub(Guid clubId, Guid userId)
        {
            var club = await _clubRepository.GetClubWithMembersAsync(clubId);
            if (club == null)
            {
                throw new KeyNotFoundException($"Club with ID {clubId} not found.");
            }

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                throw new KeyNotFoundException($"User with ID {userId} not found.");
            }

            if (user.ClubId != null && user.ClubId != Guid.Empty)
            {
                throw new ArgumentException("User is already a member of another club.");
            }

            // Check if user is already a member
            if (club.Members.Any(m => m.Id == userId))
            {
                throw new ArgumentException("User is already a member of this club.");
            }


            // Add user to club
            club.Members.Add(user);
            _clubRepository.Update(club);

            user.Score += 100; // Score increases
            _userRepository.Update(user);

            await _unitOfWork.Commit();

            return MapToClubDTO(club);
        }

        public async Task<ClubDTO> LeaveClub(Guid clubId, Guid userId)
        {
            var club = await _clubRepository.GetClubWithMembersAsync(clubId);
            if (club == null)
            {
                throw new KeyNotFoundException($"Club with ID {clubId} not found.");
            }

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                throw new KeyNotFoundException($"User with ID {userId} not found.");
            }

            // Check if user is a member
            if (!club.Members.Any(m => m.Id == userId))
            {
                throw new ArgumentException("User is not a member of this club.");
            }

            // Remove user from club
            club.Members.Remove(user);
            _clubRepository.Update(club);

            user.Score -= 200; // Score decreases
            _userRepository.Update(user);

            await _unitOfWork.Commit();

            return MapToClubDTO(club);
        }

        public async Task<PagedBasedResult<ClubDTO>> ListClubs(SearchQuery searchQuery)
        {
            var result = new PagedBasedResult<ClubDTO>();

            try
            {
                var clubsResult = await _clubRepository.GetBySearch(searchQuery);

                result.Items = clubsResult.Items.Select(c => MapToClubDTO(c)).ToList();
                result.TotalCount = clubsResult.TotalCount;
                result.PageSize = clubsResult.PageSize;
                result.PageNumber = clubsResult.PageNumber;
                result.IsSuccess = clubsResult.IsSuccess;
                result.ErrorMessage = clubsResult.ErrorMessage;
            }
            catch (Exception ex)
            {
                result.IsSuccess = false;
                result.ErrorMessage = ex.Message;
            }

            return result;
        }

        // Manual mapping methods
        private ClubDTO MapToClubDTO(Club club)
        {
            return new ClubDTO
            {
                Id = club.Id,
                Name = club.Name,
                Code = club.Code,
                CreatedAt = club.CreatedAt,
                Description = club.Description,
                MembersCount = club.Members?.Count ?? 0,
                TotalScore = club.Members?.Sum(u => u.Score) ?? 0,
                HexRepresentativeColor = club.HexRepresentativeColor
            };
        }

        public async Task<bool> IsUserInClub(Guid clubId, Guid userId)
        {
            var club = await _clubRepository.GetClubWithMembersAsync(clubId);
            return club != null && club.Members.Any(m => m.Id == userId);
        }

        public async Task<PagedBasedResult<UserDTO>> GetTopClubMembers(Guid clubId, int limit)
        {
            var club = await _clubRepository.GetClubWithMembersAsync(clubId);
            if (club == null)
            {
                throw new KeyNotFoundException($"Club with ID {clubId} not found.");
            }

            var topMembers = club.Members
                .OrderBy(u => u.Score)
                .Take(limit)
                .Select(u => UsersProfiling.FromUserModelToUserDTO(u));

            return new PagedBasedResult<UserDTO>
            {
                Items = topMembers.ToList(),
                TotalCount = club.Members.Count,
                PageSize = limit,
                PageNumber = 1,
                IsSuccess = true
            };
        }
    }
}
