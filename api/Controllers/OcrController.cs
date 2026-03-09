using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;

[ApiController]
[Route("api/ocr")]
public class OcrController : ControllerBase
{
    private readonly HttpClient _http;

    public OcrController(IHttpClientFactory factory)
    {
        _http = factory.CreateClient();
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        var form = new MultipartFormDataContent();

        var stream = file.OpenReadStream();

        var fileContent = new StreamContent(stream);

        fileContent.Headers.ContentType =
            new MediaTypeHeaderValue("image/jpeg");

        form.Add(fileContent, "file", file.FileName);

        var response = await _http.PostAsync(
            "http://paddle-ocr:5000/ocr",
            form);

        var result = await response.Content.ReadAsStringAsync();

        return Content(result, "application/json");
    }
}