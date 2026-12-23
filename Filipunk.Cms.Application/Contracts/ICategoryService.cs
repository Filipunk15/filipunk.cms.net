using System;
using System.Collections.Generic;
using System.Text;

using Filipunk.Cms.Application.Models;

namespace Filipunk.Cms.Application.Contracts;

public interface ICategoryService
{
    Task<List<CategoryViewModel>> GetCategoriesAsync();
}
