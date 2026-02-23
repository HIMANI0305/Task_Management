using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace TaskManagement.MVC.Services;

public class ApiServices
{
    private readonly HttpClient _httpClient;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private const string BaseUrl = "http://localhost:5201/api";

    public ApiServices(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
    {
        _httpClient = httpClient;
        _httpContextAccessor = httpContextAccessor;
    }

    private void AddAuthToken()
    {
        var token = _httpContextAccessor.HttpContext?.Session.GetString("JWTToken");
        if (!string.IsNullOrEmpty(token))
        {
            _httpClient.DefaultRequestHeaders.Authorization = 
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }
    }

    // Auth endpoints
    public async Task<JsonElement?> LoginAsync(string email, string password)
    {
        var response = await _httpClient.PostAsJsonAsync($"{BaseUrl}/auth/login", new { Email = email, Password = password });
        if (response.IsSuccessStatusCode)
            return await JsonSerializer.DeserializeAsync<JsonElement>(await response.Content.ReadAsStreamAsync());
        return null;
    }

    public async Task<bool> ChangePasswordAsync(int empId, string oldPassword, string newPassword)
    {
        AddAuthToken();
        var response = await _httpClient.PostAsJsonAsync($"{BaseUrl}/auth/change-password", 
            new { EmpID = empId, OldPassword = oldPassword, NewPassword = newPassword });
        return response.IsSuccessStatusCode;
    }

    // Project endpoints
    public async Task<List<JsonElement>> GetProjectsAsync()
    {
        AddAuthToken();
        var response = await _httpClient.GetAsync($"{BaseUrl}/project");
        if (response.IsSuccessStatusCode)
            return await response.Content.ReadFromJsonAsync<List<JsonElement>>() ?? new List<JsonElement>();
        return new List<JsonElement>();
    }

    public async Task<JsonElement?> GetProjectAsync(int id)
    {
        AddAuthToken();
        var response = await _httpClient.GetAsync($"{BaseUrl}/project/{id}");
        if (response.IsSuccessStatusCode)
            return await JsonSerializer.DeserializeAsync<JsonElement>(await response.Content.ReadAsStreamAsync());
        return null;
    }

    public async Task<bool> CreateProjectAsync(object project)
    {
        AddAuthToken();
        var response = await _httpClient.PostAsJsonAsync($"{BaseUrl}/project", project);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateProjectAsync(int id, object project)
    {
        AddAuthToken();
        var response = await _httpClient.PutAsJsonAsync($"{BaseUrl}/project/{id}", project);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteProjectAsync(int id)
    {
        AddAuthToken();
        var response = await _httpClient.DeleteAsync($"{BaseUrl}/project/{id}");
        return response.IsSuccessStatusCode;
    }

    // Task endpoints
    public async Task<List<JsonElement>> GetTasksAsync()
    {
        AddAuthToken();
        var response = await _httpClient.GetAsync($"{BaseUrl}/task");
        if (response.IsSuccessStatusCode)
            return await response.Content.ReadFromJsonAsync<List<JsonElement>>() ?? new List<JsonElement>();
        return new List<JsonElement>();
    }

    public async Task<JsonElement?> GetTaskAsync(int id)
    {
        AddAuthToken();
        var response = await _httpClient.GetAsync($"{BaseUrl}/task/{id}");
        if (response.IsSuccessStatusCode)
            return await JsonSerializer.DeserializeAsync<JsonElement>(await response.Content.ReadAsStreamAsync());
        return null;
    }

    public async Task<bool> CreateTaskAsync(object task)
    {
        AddAuthToken();
        var response = await _httpClient.PostAsJsonAsync($"{BaseUrl}/task", task);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateTaskAsync(int id, object task)
    {
        AddAuthToken();
        var response = await _httpClient.PutAsJsonAsync($"{BaseUrl}/task/{id}", task);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteTaskAsync(int id)
    {
        AddAuthToken();
        var response = await _httpClient.DeleteAsync($"{BaseUrl}/task/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<JsonElement?> GetTaskAccuracyAsync(int id)
    {
        AddAuthToken();
        var response = await _httpClient.GetAsync($"{BaseUrl}/task/accuracy/{id}");
        if (response.IsSuccessStatusCode)
            return await JsonSerializer.DeserializeAsync<JsonElement>(await response.Content.ReadAsStreamAsync());
        return null;
    }

    // Employee endpoints
    public async Task<JsonElement?> GetCurrentEmployeeAsync()
    {
        AddAuthToken();
        var response = await _httpClient.GetAsync($"{BaseUrl}/employee/me");
        if (response.IsSuccessStatusCode)
            return await JsonSerializer.DeserializeAsync<JsonElement>(await response.Content.ReadAsStreamAsync());
        return null;
    }

    public async Task<JsonElement?> GetEmployeeAsync(int id)
    {
        AddAuthToken();
        var response = await _httpClient.GetAsync($"{BaseUrl}/employee/{id}");
        if (response.IsSuccessStatusCode)
            return await JsonSerializer.DeserializeAsync<JsonElement>(await response.Content.ReadAsStreamAsync());
        return null;
    }

    public async Task<List<JsonElement>> GetEmployeesAsync()
    {
        AddAuthToken();
        var response = await _httpClient.GetAsync($"{BaseUrl}/employee");
        if (response.IsSuccessStatusCode)
            return await response.Content.ReadFromJsonAsync<List<JsonElement>>() ?? new List<JsonElement>();
        return new List<JsonElement>();
    }

    public async Task<bool> UpdateEmployeeAsync(int id, object employee)
    {
        AddAuthToken();
        var response = await _httpClient.PutAsJsonAsync($"{BaseUrl}/employee/{id}", employee);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> StartProjectAsync(int id)
    {
        AddAuthToken();
        var response = await _httpClient.PostAsync($"{BaseUrl}/project/start/{id}", null);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> CompleteProjectAsync(int id)
    {
        AddAuthToken();
        var response = await _httpClient.PostAsync($"{BaseUrl}/project/complete/{id}", null);
        return response.IsSuccessStatusCode;
    }

    // Statistics endpoints
    public async Task<JsonElement?> GetEmployeeStatsAsync()
    {
        AddAuthToken();
        var response = await _httpClient.GetAsync($"{BaseUrl}/employee/me/stats");
        if (response.IsSuccessStatusCode)
            return await JsonSerializer.DeserializeAsync<JsonElement>(await response.Content.ReadAsStreamAsync());
        return null;
    }

    public async Task<JsonElement?> GetAdminStatsAsync()
    {
        AddAuthToken();
        var response = await _httpClient.GetAsync($"{BaseUrl}/employee/admin/stats");
        if (response.IsSuccessStatusCode)
            return await JsonSerializer.DeserializeAsync<JsonElement>(await response.Content.ReadAsStreamAsync());
        return null;
    }
}
