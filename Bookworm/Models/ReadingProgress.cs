using System;

namespace Bookworm.Models
{
    public class ReadingProgress
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public int BookId { get; set; }

        public string Status { get; set; } = "Currently Reading";

        public int Progress { get; set; }

        public DateTime StartedAt { get; set; }

        public DateTime? CompletedAt { get; set; }
    }
}