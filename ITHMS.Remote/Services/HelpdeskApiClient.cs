using System.Net;
using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;
using ITHMS.Remote.Models;

namespace ITHMS.Remote.Services;

public class ApiException : Exception
{
    public HttpStatusCode StatusCode { get; }

    public ApiException(HttpStatusCode statusCode, string message) : base(message)
    {
        StatusCode = statusCode;
    }
}

public class HelpdeskApiClient
{
    private readonly HttpClient client;

    public HelpdeskApiClient(HttpClient client)
    {
        this.client = client;
    }

    // POST: authenticate an employee and read the access token.
    public async Task<TokenResponse> LoginAsync(LoginInput input)
    {
        string data = JsonConvert.SerializeObject(input);
        string response = await SendRequestAsync(HttpMethod.Post, "auth/login", null, data);
        try
        {
            TokenResponse? result = JsonConvert.DeserializeObject<TokenResponse>(response);
            if (result == null || string.IsNullOrWhiteSpace(result.AccessToken))
                throw InvalidResponse();
            return result;
        }
        catch (JsonException)
        {
            throw InvalidResponse();
        }
    }

    // GET: retrieve all matching tickets.
    public async Task<List<TicketRow>> SearchAsync(string token, string? search)
    {
        string url = "tickets?search=" + Uri.EscapeDataString(search ?? "");
        string response = await SendRequestAsync(HttpMethod.Get, url, token);
        try
        {
            return JsonConvert.DeserializeObject<List<TicketRow>>(response)
                ?? throw InvalidResponse();
        }
        catch (JsonException)
        {
            throw InvalidResponse();
        }
    }

    // GET: retrieve one ticket by ID.
    public async Task<TicketRow> GetAsync(string token, int id)
    {
        string response = await SendRequestAsync(HttpMethod.Get, $"tickets/{id}", token);
        try
        {
            return JsonConvert.DeserializeObject<TicketRow>(response)
                ?? throw InvalidResponse();
        }
        catch (JsonException)
        {
            throw InvalidResponse();
        }
    }

    // POST: add a ticket using JSON.
    public async Task CreateAsync(string token, TicketInput input)
    {
        string data = JsonConvert.SerializeObject(input);
        await SendRequestAsync(HttpMethod.Post, "tickets", token, data);
    }

    // PUT: update a ticket using JSON.
    public async Task UpdateAsync(string token, int id, TicketInput input)
    {
        string data = JsonConvert.SerializeObject(input);
        await SendRequestAsync(HttpMethod.Put, $"tickets/{id}", token, data);
    }

    // DELETE: remove a ticket by ID.
    public async Task DeleteAsync(string token, int id)
    {
        await SendRequestAsync(HttpMethod.Delete, $"tickets/{id}", token);
    }

    // Shared HTTP transport: attach authentication, send JSON, and check errors.
    private async Task<string> SendRequestAsync(HttpMethod method, string path,
        string? token, string? data = null)
    {
        using var request = new HttpRequestMessage(method, path);
        if (!string.IsNullOrEmpty(token))
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        if (data != null)
            request.Content = new StringContent(data, Encoding.UTF8, "application/json");

        try
        {
            using var response = await client.SendAsync(request);
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadAsStringAsync();

            string message;
            switch (response.StatusCode)
            {
                case HttpStatusCode.Unauthorized:
                    message = "Invalid credentials or expired session.";
                    break;
                case HttpStatusCode.Forbidden:
                    message = "Access denied. Use an employee account.";
                    break;
                case HttpStatusCode.NotFound:
                    message = "Ticket not found.";
                    break;
                case HttpStatusCode.Conflict:
                    message = "Only open tickets can be changed.";
                    break;
                case HttpStatusCode.BadRequest:
                    message = "Please check the ticket information.";
                    break;
                default:
                    message = "The API could not complete the request. Please try again.";
                    break;
            }
            throw new ApiException(response.StatusCode, message);
        }
        catch (HttpRequestException)
        {
            throw new ApiException(HttpStatusCode.ServiceUnavailable,
                "Cannot reach the main Helpdesk application. Make sure it is running.");
        }
        catch (TaskCanceledException)
        {
            throw new ApiException(HttpStatusCode.ServiceUnavailable,
                "The API request timed out. Please try again.");
        }
    }

    private ApiException InvalidResponse()
    {
        return new ApiException(HttpStatusCode.BadGateway, "The API returned an invalid or empty response.");
    }
}
