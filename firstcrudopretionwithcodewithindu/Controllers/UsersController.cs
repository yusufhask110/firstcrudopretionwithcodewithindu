using firstcrudopretionwithcodewithindu.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace firstcrudopretionwithcodewithindu.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly Applictondbcontex _context;
        public UsersController(Applictondbcontex context) { }
    }
}
