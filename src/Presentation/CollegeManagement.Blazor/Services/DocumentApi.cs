using System.Net.Http.Headers;
using CollegeManagement.Contracts.Documents;
using CollegeManagement.Domain.Enums;
using Microsoft.AspNetCore.Components.Forms;

namespace CollegeManagement.Blazor.Services;

public class DocumentApi
{
    private const long MaxUploadBytes = 10 * 1024 * 1024;

    private readonly ApiClient _api;
    private readonly HttpClient _http;

    public DocumentApi(ApiClient api, HttpClient http)
    {
        _api = api;
        _http = http;
    }

    public Task<IReadOnlyList<DocumentDto>> GetForOwnerAsync(DocumentOwnerType ownerType, Guid ownerId)
        => _api.GetAsync<IReadOnlyList<DocumentDto>>($"api/documents?ownerType={ownerType}&ownerId={ownerId}");

    public Task DeleteAsync(Guid id) => _api.DeleteAsync($"api/documents/{id}");

    public async Task UploadAsync(
        DocumentOwnerType ownerType, Guid ownerId, DocumentCategory category, string? description, IBrowserFile file)
    {
        using var content = new MultipartFormDataContent();

        var fileContent = new StreamContent(file.OpenReadStream(MaxUploadBytes));
        fileContent.Headers.ContentType = new MediaTypeHeaderValue(
            string.IsNullOrEmpty(file.ContentType) ? "application/octet-stream" : file.ContentType);

        content.Add(fileContent, "file", file.Name);
        content.Add(new StringContent(ownerType.ToString()), "ownerType");
        content.Add(new StringContent(ownerId.ToString()), "ownerId");
        content.Add(new StringContent(category.ToString()), "category");
        if (!string.IsNullOrWhiteSpace(description))
        {
            content.Add(new StringContent(description), "description");
        }

        var response = await _http.PostAsync("api/documents", content);
        if (!response.IsSuccessStatusCode)
        {
            throw new ApiException($"Upload failed ({(int)response.StatusCode}).", response.StatusCode);
        }
    }

    /// <summary>Returns the file byte stream for client-side download.</summary>
    public async Task<Stream> DownloadAsync(Guid id)
    {
        var response = await _http.GetAsync($"api/documents/{id}/download");
        if (!response.IsSuccessStatusCode)
        {
            throw new ApiException($"Download failed ({(int)response.StatusCode}).", response.StatusCode);
        }

        return await response.Content.ReadAsStreamAsync();
    }
}
