using CollegeApp.MyLogging;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;

namespace CollegeApp.Controllers
{
    [Microsoft.AspNetCore.Mvc.Route("api/[controller]")]
    [ApiController]
    public class DemoController : ControllerBase
    {
        //1. Strongly coupled / tightly coupled

       
        public readonly IMyLogger _myLogger;
        public DemoController()
        {
            _myLogger = new LogToServerMemory();
        }
        [HttpGet]
        public ActionResult index()
        {
            _myLogger.log("Hello from DemoController");
            return Ok();
        }
    }
}
