using System;
using System.ComponentModel.DataAnnotations;

namespace GoalKeeperAPI.Models{
    public class Note{
        [Key]
        public int Id {get; set;}
    }
}