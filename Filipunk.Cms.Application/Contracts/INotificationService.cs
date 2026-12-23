using Filipunk.Cms.Application.Models;

namespace Filipunk.Cms.Application.Contracts;

public interface INotificationService
{
    /// <summary>Zpráva z kontaktního formuláře → e-mail + Discord. Nikdy nevyhazuje výjimku.</summary>
    /// <returns><c>true</c>, pokud zprávu přijal aspoň jeden kanál.</returns>
    Task<bool> NotifyContactAsync(ContactMessage message);

    /// <summary>Nový komentář čeká na schválení → Discord. Nikdy nevyhazuje výjimku.</summary>
    Task NotifyNewCommentAsync(string author, string postTitle, string excerpt);
}
