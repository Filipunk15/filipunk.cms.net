using Filipunk.Cms.Application.Models;
using Filipunk.Cms.Domain.Entities;

namespace Filipunk.Cms.Application.Contracts;

public interface ISiteSettingsService
{
    Task<SiteSettingsViewModel> GetAsync();
    Task UpdateAvailabilityAsync(AvailabilityStatus status, string? note, string? noteEn = null);
}
