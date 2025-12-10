using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeCare.CoreLib.Models;
using WeCare.CoreLib.Models.DTOs;
using WeCareMauiApp.Services;

namespace WeCareMauiApp.Intefaces
{
  public interface ICommentApiService
    {
        Task<List<Comment>> GetAllCommentsAsync();
        Task<Comment?> GetCommentByIdAsync(int commentId);
     Task<List<Comment>> GetCommentsByReviewIdAsync(int reviewId);
        Task<Comment> CreateCommentAsync(Comment comment);
   Task<Comment> UpdateCommentAsync(Comment comment);
        Task<bool> DeleteCommentAsync(int commentId);
 Task<List<WorkerComment>> GetCommentsByWorkerIdAsync(int workerId);
 Task<List<ReviewCommentDTO>> GetReviewCommentsByWorkerIdAsync(int workerId);
    }
}