using Domain.Models.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Services.Achievments
{
    public interface IAchievementEngine
    {
        public Task CheckNewAchievementUnlocked(User user);
    }
}
