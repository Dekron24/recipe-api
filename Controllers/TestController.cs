using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]/[action]")]
[ApiController]

public class TestController : ControllerBase
{
    public TestController()
    {
    }

    [HttpGet]
    public async Task<JsonResult> GetTest(int number)
    {
        return new JsonResult($"Number selected: {number}");
    }
}
