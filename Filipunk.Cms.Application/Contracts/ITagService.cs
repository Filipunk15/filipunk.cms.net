using System;
using System.Collections.Generic;
using System.Text;

using Filipunk.Cms.Application.Models;

namespace Filipunk.Cms.Application.Contracts;

public interface ITagService
{
    Task<List<TagViewModel>> GetTagsAsync();
    Task<TagViewModel> CreateTagAsync(string name, string slug);
    Task SetNameEnAsync(Guid id, string? nameEn);
    Task DeleteTagAsync(Guid id);
}
