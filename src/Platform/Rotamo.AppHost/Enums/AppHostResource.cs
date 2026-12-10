namespace Rotamo.AppHost.Enums;

/// <summary>
/// The infrastructure that only some run profiles need. SQL Server and RabbitMQ are not listed: Rotamo.Setup needs
/// both and runs in every profile.
/// </summary>
internal enum AppHostResource
{
    Redis,
    Storage,
    MailPit,
    Keycloak,
    OpenBao,
}
