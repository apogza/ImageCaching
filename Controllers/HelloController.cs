using System.Net;
using ImageCaching.Services;
using Microsoft.AspNetCore.Mvc;

namespace ImageCaching.Controllers;

[Route("ibanez")]
public class HelloController : ControllerBase
{

    private readonly FileService _fileService;
    public HelloController(FileService fileService)
    {
        _fileService = fileService;
    }

    [ResponseCache(Duration = 31556952)]
    [HttpGet("rg")]
    public async Task GetFirstImage()
    {
        string filename = "ibanez-rg.png";
        long timeTicks = _fileService.GetTimeTicks(filename);

        using var fs = _fileService.GetStream(filename);
        if (fs == null)
        {
            Response.StatusCode = (int)HttpStatusCode.NotFound;
            return;
        }
        
        if (Request.Headers.IfNoneMatch.Any(x => x == timeTicks.ToString()))
        {
            Response.StatusCode = (int)HttpStatusCode.NotModified;
            return;
        }
                
        Response.StatusCode = (int)HttpStatusCode.OK;
        Response.ContentLength = fs.Length;
        Response.ContentType = "image/png";
        Response.Headers.ETag = timeTicks.ToString();
        await fs.CopyToAsync(Response.Body);
    }    
}