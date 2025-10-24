using System.Net;
using System.Text;

namespace Hkn.Infrasctructure.Systempay.Settings;

public class SystempayCredentials
{
    internal SystempayCredentials()
    {
    }

    /// <summary>
    /// Initialises a new instance of the SysCredentials
    /// </summary>
    /// <param name="username">Your SystemPay username.</param>
    /// <param name="password">Your SystemPay password.</param>
    /// <exception cref="ArgumentNullException"></exception>
    public SystempayCredentials(string username, string password)
    {
        if (string.IsNullOrEmpty(username))
            throw new ArgumentNullException(nameof(username));
        if (string.IsNullOrEmpty(password))
            throw new ArgumentNullException(nameof(password));

        Username = username;
        Password = password;
    }

    /// <summary>
    /// Initialises a new instance of the SysCredentials
    /// </summary>
    /// <param name="sessionId">A System.Guid instance containing the session id.</param>
    public SystempayCredentials(Guid sessionId)
    {
        SessionId = sessionId;
    }

    /// <summary>
    /// Initialises a new instance of the SysCredentials
    /// </summary>
    /// <param name="sessionId">A System.Guid instance containing the session id.</param>
    /// <param name="proxy">A System.Net.WebProxy instance that contains proxy information required by the local network.</param>
    /// <exception cref="ArgumentNullException"></exception>
    public SystempayCredentials(Guid sessionId, IWebProxy proxy)
        : this(sessionId)
    {
        SetProxy(proxy);
    }

    /// <summary>
    /// Initialises a new instance of the SysCredentials
    /// </summary>
    /// <param name="username">A System.String instance that contains the SystemPay username.</param>
    /// <param name="password">A System.String instance that contains the SystemPay password.</param>
    /// <param name="proxy">A System.Net.WebProxy instance that contains proxy information required by the local network.</param>
    /// <exception cref="ArgumentNullException"></exception>
    public SystempayCredentials(string username, string password, IWebProxy proxy)
        : this(username, password)
    {
        SetProxy(proxy);
    }

    /// <summary>
    /// Gets the SystemPay username.
    /// </summary>
    public string Username { get; private set; }

    /// <summary>
    /// Gets the SystemPay password.
    /// </summary>
    public string Password { get; private set; }

    /// <summary>
    /// Gets the proxy information.
    /// </summary>
    public IWebProxy WebProxy { get; private set; }

    /// <summary>
    /// Returns true if a System.Net.WebProxy instance was supplied to the constructor; otherwise, false.
    /// </summary>
    public bool UseProxy
    {
        get { return WebProxy != null; }
    }

    /// <summary>
    /// Returns true if a System.Guid instance was supplied to the constructor; otherwise, false.
    /// </summary>
    public bool UseSessionAuthentication
    {
        get { return SessionId.HasValue; }
    }

    /// <summary>
    /// Gets or sets a System.Guid instance containing the session id.
    /// </summary>
    public Guid? SessionId { get; set; }

    private void SetProxy(IWebProxy proxy)
    {
        ArgumentNullException.ThrowIfNull(proxy);
        WebProxy = proxy;
    }

    internal string EncodedValue()
    {
        return Convert.ToBase64String(Encoding.UTF8.GetBytes(UseSessionAuthentication ? SessionId!.Value.ToString() : Username + ":" + Password));
    }
}
