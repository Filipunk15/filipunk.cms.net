using System;
using System.Collections.Generic;
using System.Text;
using Filipunk.Cms.Application.Models;

namespace Filipunk.Cms.Application.Contracts;

public interface ICommentService
{
    Task<List<CommentViewModel>> GetApprovedByPostAsync(Guid postId);
    Task<List<CommentViewModel>> GetPendingAsync();
    Task AddAsync(Guid postId, string name, string content);
    Task ApproveAsync(Guid id);
    Task DeleteAsync(Guid id);
}
