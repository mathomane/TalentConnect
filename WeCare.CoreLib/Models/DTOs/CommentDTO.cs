using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeCare.CoreLib.Models.DTOs
{
    public class CommentDTO
    {
        public int CommentId { get; set; }
        public int ReviewId { get; set; }
        public string CommentText { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class CreateCommentDTO
    {
        public int ReviewId { get; set; }
        public string CommentText { get; set; } = string.Empty;
    }

    public class UpdateCommentDTO
    {
        public string? CommentText { get; set; }
    }
}