using Microsoft.AspNetCore.Mvc;

namespace SarmadMedical.WebFramework.Api;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
public class BaseSimpleController : ControllerBase
{
}