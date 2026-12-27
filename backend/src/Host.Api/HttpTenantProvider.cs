using Shared.Kernel;

namespace Host.Api;

public sealed class HttpTenantProvider : ITenantProvider
{
    public static readonly Guid DefaultTenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HttpTenantProvider(IHttpContextAccessor httpContextAccessor) => _httpContextAccessor = httpContextAccessor;

    public Guid TenantId
    {
        get
        {
            var header = _httpContextAccessor.HttpContext?.Request.Headers["X-Tenant-Id"].ToString();
            return Guid.TryParse(header, out var tenantId) ? tenantId : DefaultTenantId;
        }
    }
}
