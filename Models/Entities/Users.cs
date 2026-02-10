using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ApiJwt.Models.Entities
{
    public class Users
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int? Id{get; set;}
        public string? Name{get; set;}
        public string? UserName{ get; set;}

        public string? Pass{get; set;}
        
    }
}