using System;
using System.ComponentModel.DataAnnotations;

namespace GoalKeeperAPI.Models{
    public class ChatMessage{
        [Key]
        public int Id {get; set;}
    }
}