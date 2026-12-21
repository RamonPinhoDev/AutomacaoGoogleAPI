using AutomacaoGoogleAPI.Reposotory;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace AutomacaoGoogleAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private readonly IEmailService _iEmailService;

        public WeatherForecastController(IEmailService IEmailService)
        {
            _iEmailService = IEmailService;
        }


        [HttpGet("[action]")]
        public async Task<IActionResult> Get()
        {
            await _iEmailService.SendEmailAsync("ramon-pinho@outlook.com", "Test Subject", "Test Message", "<p>Test HTML Message</p>");
            return Ok();
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> BigsTechs()
        {
            await _iEmailService.SendEmailAsyncBig("ramon-pinho@outlook.com", "Test Subject", "Test Message", "<p>Test HTML Message</p>");
            return Ok();
        }


        [HttpGet("[action]")]
        public async Task<IActionResult> EmpresasTechsSalvador()
        {
            await _iEmailService.SendEmailAsyncEmpresasTechsSalvador("ramon-pinho@outlook.com", "Test Subject", "Test Message", "<p>Test HTML Message</p>");
            return Ok();
        }



        [HttpGet("[action]")]
        public async Task<IActionResult> Linkeding()
        {
            await _iEmailService.SendLinkeding("ramon-pinho@outlook.com", "Test Subject", "Test Message", "<p>Test HTML Message</p>");
            return Ok();
        }


        [HttpGet("[action]")]
        public async Task<IActionResult> NaoEntregue()
        {
            await _iEmailService.NaoEntregue("ramon-pinho@outlook.com", "Test Subject", "Test Message", "<p>Test HTML Message</p>");
            return Ok();
        }
    }
}
