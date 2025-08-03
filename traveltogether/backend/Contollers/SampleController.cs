using CommonLayer.Logging;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contollers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SampleController
    {
        private readonly ILoggerManager _logger;

        public SampleController(ILoggerManager logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public string pingController()
        {
            _logger.Info(nameof(pingController), "Test API endpoint was hit.");
            return "API is working";

        }
    }
}
