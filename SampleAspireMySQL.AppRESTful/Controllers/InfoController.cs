using Microsoft.AspNetCore.Mvc;
using SampleAspireMySQL.ServiceDefaults.Controllers;

namespace SampleAspireMySQL.AppRESTful.Controllers;

[Route("[controller]")]
[ApiController]
public class InfoController : InfoControllerBase;
