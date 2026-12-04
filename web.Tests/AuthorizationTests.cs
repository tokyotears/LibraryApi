using System.Net;
using System.Net.Http.Json;
using Microsoft.Data.Sqlite;
using web.Models;
using web.DTO;
using web.Enums;

namespace web.Tests;

public class AuthorizationTests : IDisposable
{
    private readonly LibraryApiFactory _factory = new();

    private async Task<(HttpResponseMessage, HttpClient)> RegisterAndLogin(UserCreateRequest createReq, UserAuthRequest authReq)
    {
        var client = _factory.CreateClient();

        await client.PostAsJsonAsync("/register", createReq);
        
        var response = await client.PostAsJsonAsync("/login", authReq);

        return (response, client);
    }
    
    [Fact]
    public async Task Register_and_login_successfully()
    {
        var registerReq = new UserCreateRequest("Pasha", "123456", Roles.User);
        
        var loginReq = new UserAuthRequest("Pasha", "123456");

        var (registerAndLoginResponse, _) = await RegisterAndLogin(registerReq, loginReq);
        
        Assert.Equal(HttpStatusCode.OK, registerAndLoginResponse.StatusCode);
    }
    
    [Fact]
    public async Task Wrong_password_on_login_is_rejected()
    {
        var registerReq = new UserCreateRequest("Pasha", "123456", Roles.User);
        var loginReq = new UserAuthRequest("Pasha", "123457");

        var (registerAndLoginResponse, _) = await RegisterAndLogin(registerReq, loginReq);
        
        Assert.Equal(HttpStatusCode.Unauthorized, registerAndLoginResponse.StatusCode);
    }
    
    [Fact]
    public async Task Can_not_access_data_after_logging_out()
    {
        var registerReq = new UserCreateRequest("Pasha", "123456", Roles.User);
        
        var loginReq = new UserAuthRequest("Pasha", "123456");

        var (registerAndLoginResponse, client) = await RegisterAndLogin(registerReq, loginReq);
        
        Assert.Equal(HttpStatusCode.OK, registerAndLoginResponse.StatusCode);
        
        var logout = await client.GetAsync("/logout");
        
        Assert.Equal(HttpStatusCode.OK, logout.StatusCode);

        var libs = await client.GetAsync("/libraries");
        
        Assert.Equal(HttpStatusCode.Unauthorized, libs.StatusCode);
    }
    
    [Fact]
    public async Task Getting_libraries_without_logging_in_returns_unauthorized()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/libraries");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
    
    [Fact]
    public async Task User_can_create_and_get_a_library()
    {
        var registerReq = new UserCreateRequest("Pasha", "123456", Roles.User);
        
        var loginReq = new UserAuthRequest("Pasha", "123456");

        var (registerAndLoginResponse, client) = await RegisterAndLogin(registerReq, loginReq);
        
        Assert.Equal(HttpStatusCode.OK, registerAndLoginResponse.StatusCode);

        var libReq = new LibCreateRequest("Test 1", "Test 1");
        
        var libCreate = await client.PostAsJsonAsync("/libraries", libReq);
        
        Assert.Equal(HttpStatusCode.Created, libCreate.StatusCode);

        var libsGet = await client.GetAsync("/libraries");
        var libs = await libsGet.Content.ReadFromJsonAsync<List<Library>>();

        var libGet = await client.GetAsync($"/libraries/{libs![0].Id}");
        
        Assert.Equal(HttpStatusCode.OK, libGet.StatusCode);
    } 
    
    [Fact]
    public async Task User_can_not_get_update_delete_a_foreign_library()
    {
        var firstUserRegister = new UserCreateRequest("Pasha", "123456", Roles.User);
        var firstUserLogin = new UserAuthRequest("Pasha", "123456");

        var (firstUserRegisterAndLoginResponse, firstClient) = await RegisterAndLogin(firstUserRegister, firstUserLogin);
        
        Assert.Equal(HttpStatusCode.OK, firstUserRegisterAndLoginResponse.StatusCode);

        var libReq = new LibCreateRequest("Test 1", "Test 1");
        
        var libCreate = await firstClient.PostAsJsonAsync("/libraries", libReq);
        
        Assert.Equal(HttpStatusCode.Created, libCreate.StatusCode);

        var firstUserGetsLibs = await firstClient.GetAsync("/libraries");
        var firstUserLibs = await firstUserGetsLibs.Content.ReadFromJsonAsync<List<Library>>();
        var firstUserLibId = firstUserLibs![0].Id;

        var fistUserGetLib = await firstClient.GetAsync($"/libraries/{firstUserLibId}");
        
        Assert.Equal(HttpStatusCode.OK, fistUserGetLib.StatusCode);
        
        var secondUserRegister = new UserCreateRequest("Julia", "654321", Roles.User);
        var secondUserLogin = new UserAuthRequest("Julia", "654321");

        var (secondUserRegisterAndLoginResponse, secondClient) = await RegisterAndLogin(secondUserRegister, secondUserLogin);
        
        Assert.Equal(HttpStatusCode.OK, secondUserRegisterAndLoginResponse.StatusCode);

        var secondUserGetsFirstUserLib = await secondClient.GetAsync($"/libraries/{firstUserLibId}");
        
        Assert.Equal(HttpStatusCode.NotFound, secondUserGetsFirstUserLib.StatusCode);

        var libUpdateReq = new LibUpdateRequest("Changed Name", "Changed Desc");
        var secondUserUpdatesFirstUserLib = await secondClient.PatchAsJsonAsync($"/libraries/{firstUserLibId}", libUpdateReq);
        
        Assert.Equal(HttpStatusCode.NotFound, secondUserUpdatesFirstUserLib.StatusCode);

        var secondUserDeletesFirstUserLib = await secondClient.DeleteAsync($"/libraries/{firstUserLibId}");
        
        Assert.Equal(HttpStatusCode.NotFound, secondUserDeletesFirstUserLib.StatusCode);
    }

    [Fact]
    public async Task User_can_create_and_get_a_book()
    {
        var registerReq = new UserCreateRequest("Pasha", "123456", Roles.User);
        
        var loginReq = new UserAuthRequest("Pasha", "123456");

        var (registerAndLoginResponse, client) = await RegisterAndLogin(registerReq, loginReq);
        
        Assert.Equal(HttpStatusCode.OK, registerAndLoginResponse.StatusCode);

        var libReq = new LibCreateRequest("Test 1", "Test 1");
        
        var libCreate = await client.PostAsJsonAsync("/libraries", libReq);
        
        Assert.Equal(HttpStatusCode.Created, libCreate.StatusCode);

        var libsGet = await client.GetAsync("/libraries");
        var libs = await libsGet.Content.ReadFromJsonAsync<List<Library>>();
        var libId = libs![0].Id;

        var libGet = await client.GetAsync($"/libraries/{libId}");
        
        Assert.Equal(HttpStatusCode.OK, libGet.StatusCode);

        var bookCreateReq = new BookCreateRequest("Author 1", "Title 1");
        var bookCreate = await client.PostAsJsonAsync($"/libraries/{libId}/books", bookCreateReq);

        Assert.Equal(HttpStatusCode.Created, bookCreate.StatusCode);

        var books = await client.GetAsync($"/libraries/{libId}/books");
        var bookId = (await books.Content.ReadFromJsonAsync<List<Book>>())![0].Id;
        var bookGet = await client.GetAsync($"/libraries/{libId}/books/{bookId}");
        
        Assert.Equal(HttpStatusCode.OK, bookGet.StatusCode);
    }  
    
    [Fact]
    public async Task User_can_not_get_update_delete_a_foreign_book()
    {
        var firstUserRegister = new UserCreateRequest("Pasha", "123456", Roles.User);
        var firstUserLogin = new UserAuthRequest("Pasha", "123456");

        var (firstUserRegisterAndLoginResponse, firstClient) = await RegisterAndLogin(firstUserRegister, firstUserLogin);
        
        Assert.Equal(HttpStatusCode.OK, firstUserRegisterAndLoginResponse.StatusCode);

        var libReq = new LibCreateRequest("Test 1", "Test 1");
        
        var libCreate = await firstClient.PostAsJsonAsync("/libraries", libReq);
        
        Assert.Equal(HttpStatusCode.Created, libCreate.StatusCode);

        var firstUserGetsLibs = await firstClient.GetAsync("/libraries");
        var firstUserLibs = await firstUserGetsLibs.Content.ReadFromJsonAsync<List<Library>>();
        var firstUserLibId = firstUserLibs![0].Id;

        var fistUserGetLib = await firstClient.GetAsync($"/libraries/{firstUserLibId}");
        
        Assert.Equal(HttpStatusCode.OK, fistUserGetLib.StatusCode);

        var firstUserCreateBookReq = new BookCreateRequest("Author 1", "Title 1");
        var firstUserCreateBook =
            await firstClient.PostAsJsonAsync($"/libraries/{firstUserLibId}/books", firstUserCreateBookReq);

        Assert.Equal(HttpStatusCode.Created, firstUserCreateBook.StatusCode);

        var firstUserGetBooks = await firstClient.GetAsync($"/libraries/{firstUserLibId}/books");
        var firstUserBookId = (await firstUserGetBooks.Content.ReadFromJsonAsync<List<Book>>())![0].Id;

        var firstUserGetBook = await firstClient.GetAsync($"/libraries/{firstUserLibId}/books/{firstUserBookId}");
        
        Assert.Equal(HttpStatusCode.OK, firstUserGetBook.StatusCode);
        
        var secondUserRegister = new UserCreateRequest("Julia", "654321", Roles.User);
        var secondUserLogin = new UserAuthRequest("Julia", "654321");

        var (secondUserRegisterAndLoginResponse, secondClient) = await RegisterAndLogin(secondUserRegister, secondUserLogin);
        
        Assert.Equal(HttpStatusCode.OK, secondUserRegisterAndLoginResponse.StatusCode);

        var secondUserGetsFirstUserBook =
            await secondClient.GetAsync($"libraries/{firstUserLibId}/books/{firstUserBookId}");
        
        Assert.Equal(HttpStatusCode.NotFound, secondUserGetsFirstUserBook.StatusCode);

        var bookUpdateReq = new BookUpdateRequest("New Author", "New Title");
        var secondUserUpdatesFirstUserBook =
            await secondClient.PatchAsJsonAsync($"/libraries/{firstUserLibId}/books/{firstUserBookId}", bookUpdateReq);
        
        Assert.Equal(HttpStatusCode.NotFound, secondUserUpdatesFirstUserBook.StatusCode);

        var secondUserDeletesFirstUserBook =
            await secondClient.DeleteAsync($"libraries/{firstUserLibId}/books/{firstUserBookId}");
        
        Assert.Equal(HttpStatusCode.NotFound, secondUserDeletesFirstUserBook.StatusCode);
    }
    
    [Fact]
    public async Task Deleting_a_library_deletes_its_books()
    {
        var registerReq = new UserCreateRequest("Pasha", "123456", Roles.User);
        
        var loginReq = new UserAuthRequest("Pasha", "123456");

        var (registerAndLoginResponse, client) = await RegisterAndLogin(registerReq, loginReq);
        
        Assert.Equal(HttpStatusCode.OK, registerAndLoginResponse.StatusCode);

        var libReq = new LibCreateRequest("Test 1", "Test 1");
        
        var libCreate = await client.PostAsJsonAsync("/libraries", libReq);
        
        Assert.Equal(HttpStatusCode.Created, libCreate.StatusCode);

        var libsGet = await client.GetAsync("/libraries");
        var libs = await libsGet.Content.ReadFromJsonAsync<List<Library>>();
        var libId = libs![0].Id;

        var libGet = await client.GetAsync($"/libraries/{libId}");
        
        Assert.Equal(HttpStatusCode.OK, libGet.StatusCode);

        var bookCreateReq = new BookCreateRequest("Author 1", "Title 1");
        var bookCreate = await client.PostAsJsonAsync($"/libraries/{libId}/books", bookCreateReq);
        
        Assert.Equal(HttpStatusCode.Created, bookCreate.StatusCode);

        var libDelete = await client.DeleteAsync($"/libraries/{libId}");
        
        Assert.Equal(HttpStatusCode.NoContent, libDelete.StatusCode);
        
        await using var conn = new SqliteConnection(_factory.ConnectionString);
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM Books WHERE LibId = $libId";
        cmd.Parameters.AddWithValue("$libId", libId);

        var books = (long)(await cmd.ExecuteScalarAsync())!;
        
        Assert.Equal(0, books);
    }  
    
    public void Dispose()
    {
        _factory.Dispose();
        GC.SuppressFinalize(this);
    }
}
