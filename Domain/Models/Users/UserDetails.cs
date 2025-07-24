using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models.Users
{
    public class UserDetails
    {

        [Key]
        public Guid Id { get; set; }

        [Required]
        [ForeignKey(nameof(UserId))]
        public Guid UserId { get; set; }
        public User User { get; set; }

        public string? Profession { get; set; }
        public string? FavouriteThing { get; set; }
        public string? Hobby { get; set; }
        public bool? Gender { get; set; }

        public UserDetails()
        {
            Id = Guid.Empty;
            UserId = Guid.Empty; 
            this.User = new User();
            Profession = string.Empty;
            FavouriteThing = string.Empty;
            Hobby = string.Empty;
        }

    }
}
