using WeCare.CoreLib.Models;
using WeCare.CoreLib.Models.DTOs;

namespace WeCareWebApis.Interfaces
{
    public interface ICommentService
    {
        List<Comment> GetAllComments();
        Comment? GetCommentById(int id);
        bool CommentExists(int id);
        Comment CreateComment(Comment comment);
        void DeleteCommentById(int id);
        Comment EditComment(Comment comment);
        List<Comment> GetCommentsByReviewId(int reviewId);
        List<Comment> GetCommentsByWorkerId(int workerId);
        List<ReviewCommentDTO> GetReviewCommentsByWorkerId(int workerId);
    }
}
