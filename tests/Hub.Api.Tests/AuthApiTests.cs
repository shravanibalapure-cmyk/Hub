using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace Hub.Api.Tests;

/// <summary>Each test boots its own API and temp-file database (no shared state).</summary>
public sealed class AuthApiTests
{
    private const string Password = "member-test-password";

    private sealed record Tokens(string AccessToken, string RefreshToken, JsonElement User);

    private static async Task<HttpResponseMessage> LoginRaw(HttpClient c, string email, string password) =>
        await c.PostAsJsonAsync("/api/v1/auth/login", new { email, password });

    private static async Task<Tokens> Login(HttpClient c, string email, string password)
    {
        var res = await LoginRaw(c, email, password);
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        var body = await res.Content.ReadFromJsonAsync<JsonElement>();
        return new Tokens(body.GetProperty("accessToken").GetString()!, body.GetProperty("refreshToken").GetString()!, body.GetProperty("user"));
    }

    private static HttpClient As(HubApiFactory f, string accessToken)
    {
        var c = f.CreateClient();
        c.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        return c;
    }

    private static async Task<JsonElement> CreateUser(HttpClient admin, string email, string role)
    {
        var res = await admin.PostAsJsonAsync("/api/v1/users", new { email, displayName = email.Split('@')[0], password = Password, globalRole = role });
        Assert.Equal(HttpStatusCode.Created, res.StatusCode);
        return await res.Content.ReadFromJsonAsync<JsonElement>();
    }

    private static async Task<HttpClient> AdminClient(HubApiFactory f) =>
        As(f, (await Login(f.CreateClient(), HubApiFactory.AdminEmail, HubApiFactory.AdminPassword)).AccessToken);

    // ---- login ----

    [Fact]
    public async Task Login_SeededAdmin_Succeeds()
    {
        await using var f = new HubApiFactory();
        var t = await Login(f.CreateClient(), HubApiFactory.AdminEmail, HubApiFactory.AdminPassword);

        Assert.Equal("Admin", t.User.GetProperty("globalRole").GetString());
        Assert.False(string.IsNullOrEmpty(t.AccessToken));
    }

    [Theory]
    [InlineData("admin@example.com", "wrong-password-here")]
    [InlineData("nobody@example.com", "whatever-password")]
    public async Task Login_WithBadCredentials_Returns401ProblemDetails(string email, string password)
    {
        await using var f = new HubApiFactory();
        var res = await LoginRaw(f.CreateClient(), email, password);

        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
        Assert.Equal("application/problem+json", res.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Login_WithMalformedBody_Returns400()
    {
        await using var f = new HubApiFactory();
        var res = await f.CreateClient().PostAsJsonAsync("/api/v1/auth/login", new { email = "not-an-email", password = "" });

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
    }

    [Fact]
    public async Task Login_AsDeactivatedUser_Returns401()
    {
        await using var f = new HubApiFactory();
        var admin = await AdminClient(f);
        var user = await CreateUser(admin, "gone@example.com", "Member");
        var patch = await admin.PatchAsJsonAsync($"/api/v1/users/{user.GetProperty("id").GetGuid()}", new { isActive = false });
        Assert.Equal(HttpStatusCode.OK, patch.StatusCode);

        var res = await LoginRaw(f.CreateClient(), "gone@example.com", Password);

        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

    // ---- me / tokens ----

    [Fact]
    public async Task Me_WithoutToken_Returns401_AndWithToken_ReturnsProfile()
    {
        await using var f = new HubApiFactory();
        Assert.Equal(HttpStatusCode.Unauthorized, (await f.CreateClient().GetAsync("/api/v1/auth/me")).StatusCode);

        var admin = await AdminClient(f);
        var me = await admin.GetFromJsonAsync<JsonElement>("/api/v1/auth/me");
        Assert.Equal(HubApiFactory.AdminEmail, me.GetProperty("email").GetString());
    }

    [Fact]
    public async Task Me_WithGarbageToken_Returns401()
    {
        await using var f = new HubApiFactory();
        var res = await As(f, "not.a.jwt").GetAsync("/api/v1/auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

    [Fact]
    public async Task Refresh_ReturnsNewTokens_AndOldRefreshTokenIsSingleUse()
    {
        await using var f = new HubApiFactory();
        var c = f.CreateClient();
        var t = await Login(c, HubApiFactory.AdminEmail, HubApiFactory.AdminPassword);

        var ok = await c.PostAsJsonAsync("/api/v1/auth/refresh", new { refreshToken = t.RefreshToken });
        Assert.Equal(HttpStatusCode.OK, ok.StatusCode);
        var renewed = await ok.Content.ReadFromJsonAsync<JsonElement>();
        Assert.NotEqual(t.RefreshToken, renewed.GetProperty("refreshToken").GetString());

        var reuse = await c.PostAsJsonAsync("/api/v1/auth/refresh", new { refreshToken = t.RefreshToken });
        Assert.Equal(HttpStatusCode.Unauthorized, reuse.StatusCode);
    }

    [Fact]
    public async Task Refresh_WithUnknownToken_Returns401()
    {
        await using var f = new HubApiFactory();
        var res = await f.CreateClient().PostAsJsonAsync("/api/v1/auth/refresh", new { refreshToken = "bogus" });

        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

    // ---- authorization policies ----

    [Fact]
    public async Task Users_RequiresAdmin_AnonymousIs401_MemberAndViewerAre403_AdminIs200()
    {
        await using var f = new HubApiFactory();
        var admin = await AdminClient(f);
        await CreateUser(admin, "member@example.com", "Member");
        await CreateUser(admin, "viewer@example.com", "Viewer");
        var member = As(f, (await Login(f.CreateClient(), "member@example.com", Password)).AccessToken);
        var viewer = As(f, (await Login(f.CreateClient(), "viewer@example.com", Password)).AccessToken);

        Assert.Equal(HttpStatusCode.Unauthorized, (await f.CreateClient().GetAsync("/api/v1/users")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await member.GetAsync("/api/v1/users")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await viewer.GetAsync("/api/v1/users")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await admin.GetAsync("/api/v1/users")).StatusCode);

        // Writes are guarded too, not just reads.
        var create = await member.PostAsJsonAsync("/api/v1/users",
            new { email = "x@example.com", displayName = "x", password = Password, globalRole = "Admin" });
        Assert.Equal(HttpStatusCode.Forbidden, create.StatusCode);
    }

    [Fact]
    public async Task Health_RemainsAnonymous()
    {
        await using var f = new HubApiFactory();

        Assert.Equal(HttpStatusCode.OK, (await f.CreateClient().GetAsync("/health")).StatusCode);
    }

    // ---- /users ----

    [Fact]
    public async Task CreateUser_ThenNewUserCanSignIn_WithTheirRole()
    {
        await using var f = new HubApiFactory();
        var admin = await AdminClient(f);

        var created = await CreateUser(admin, "viewer@example.com", "Viewer");

        Assert.Equal("Viewer", created.GetProperty("globalRole").GetString());
        var t = await Login(f.CreateClient(), "viewer@example.com", Password);
        Assert.Equal("Viewer", t.User.GetProperty("globalRole").GetString());
    }

    [Fact]
    public async Task CreateUser_DuplicateEmail_Returns409_WeakPassword_Returns400()
    {
        await using var f = new HubApiFactory();
        var admin = await AdminClient(f);
        await CreateUser(admin, "dup@example.com", "Member");

        var dup = await admin.PostAsJsonAsync("/api/v1/users",
            new { email = "DUP@example.com", displayName = "d", password = Password, globalRole = "Member" });
        var weak = await admin.PostAsJsonAsync("/api/v1/users",
            new { email = "weak@example.com", displayName = "w", password = "short", globalRole = "Member" });

        Assert.Equal(HttpStatusCode.Conflict, dup.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, weak.StatusCode);
    }

    [Fact]
    public async Task CreateUser_ResponseNeverContainsPasswordData()
    {
        await using var f = new HubApiFactory();
        var admin = await AdminClient(f);

        var res = await admin.PostAsJsonAsync("/api/v1/users",
            new { email = "p@example.com", displayName = "p", password = Password, globalRole = "Member" });
        var raw = await res.Content.ReadAsStringAsync();

        Assert.DoesNotContain(Password, raw);
        Assert.DoesNotContain("passwordHash", raw, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task ListUsers_IsPaginated()
    {
        await using var f = new HubApiFactory();
        var admin = await AdminClient(f);
        for (var i = 0; i < 3; i++) await CreateUser(admin, $"u{i}@example.com", "Member");

        var page = await admin.GetFromJsonAsync<JsonElement>("/api/v1/users?page=2&pageSize=2");

        Assert.Equal(4, page.GetProperty("totalCount").GetInt32()); // 3 + seeded admin
        Assert.Equal(2, page.GetProperty("items").GetArrayLength());
        Assert.Equal(2, page.GetProperty("page").GetInt32());
    }

    [Fact]
    public async Task Deactivation_InvalidatesExistingAccessAndRefreshTokensImmediately()
    {
        await using var f = new HubApiFactory();
        var admin = await AdminClient(f);
        var user = await CreateUser(admin, "soon-gone@example.com", "Member");
        var t = await Login(f.CreateClient(), "soon-gone@example.com", Password);
        var member = As(f, t.AccessToken);
        Assert.Equal(HttpStatusCode.OK, (await member.GetAsync("/api/v1/auth/me")).StatusCode);

        await admin.PatchAsJsonAsync($"/api/v1/users/{user.GetProperty("id").GetGuid()}", new { isActive = false });

        Assert.Equal(HttpStatusCode.Unauthorized, (await member.GetAsync("/api/v1/auth/me")).StatusCode);
        var refresh = await f.CreateClient().PostAsJsonAsync("/api/v1/auth/refresh", new { refreshToken = t.RefreshToken });
        Assert.Equal(HttpStatusCode.Unauthorized, refresh.StatusCode);
    }

    [Fact]
    public async Task RoleChange_TakesEffectImmediately_ForExistingTokens()
    {
        await using var f = new HubApiFactory();
        var admin = await AdminClient(f);
        var user = await CreateUser(admin, "promoted@example.com", "Member");
        var member = As(f, (await Login(f.CreateClient(), "promoted@example.com", Password)).AccessToken);
        Assert.Equal(HttpStatusCode.Forbidden, (await member.GetAsync("/api/v1/users")).StatusCode);

        await admin.PatchAsJsonAsync($"/api/v1/users/{user.GetProperty("id").GetGuid()}", new { globalRole = "Admin" });

        // The old token carries the old role claim, so it is rejected until the user signs in again.
        Assert.Equal(HttpStatusCode.Unauthorized, (await member.GetAsync("/api/v1/users")).StatusCode);
        var fresh = As(f, (await Login(f.CreateClient(), "promoted@example.com", Password)).AccessToken);
        Assert.Equal(HttpStatusCode.OK, (await fresh.GetAsync("/api/v1/users")).StatusCode);
    }

    [Fact]
    public async Task Patch_AdminCannotDeactivateSelf_Returns409_UnknownUser_Returns404()
    {
        await using var f = new HubApiFactory();
        var admin = await AdminClient(f);
        var me = await admin.GetFromJsonAsync<JsonElement>("/api/v1/auth/me");

        var self = await admin.PatchAsJsonAsync($"/api/v1/users/{me.GetProperty("id").GetGuid()}", new { isActive = false });
        var missing = await admin.PatchAsJsonAsync($"/api/v1/users/{Guid.NewGuid()}", new { displayName = "x" });

        Assert.Equal(HttpStatusCode.Conflict, self.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }
}
