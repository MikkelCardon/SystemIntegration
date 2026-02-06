using GateInfo;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;

namespace WebApplication1;

[ApiController]
[Route("api/gates")] // This makes the URL: /modelsLibrary_opgave2
public class GateInfoController : ControllerBase
{
    private ILogger<GateInfoController> _logger;
    private ProducerClass _producerClass;

    public GateInfoController(ILogger<GateInfoController> logger, ProducerClass producerClass)
    {
        _logger = logger;
        _producerClass = producerClass;
    }
    
    
    [HttpGet] // Defines this as a GET request
    public async Task<ActionResult<GateInfo.GateInfo>> Get(
        [FromHeader] Airline airline, 
        [FromHeader] int gateNumber)
    {

        var gateInfo = new GateInfo.GateInfo(gateNumber, airline);
        _logger.LogInformation($"Processing: {gateInfo.ToString()}");
        
        await _producerClass.SendMessageAsync(gateInfo);
        
        return Ok(gateInfo);  
    }
}