using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using JobsData;
using AutoMapper;
using Dtos;
using Microsoft.EntityFrameworkCore;

namespace ServicioSC25.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobController : ControllerBase
    {
        private readonly ContextDB _context;
        private readonly IMapper _mapper;

        public JobController(ContextDB context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // GET: api/Job?page=1&pageSize=10
        [HttpGet]
        public async Task<ActionResult<IEnumerable<JobDto>>> GetJobs([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;

            var jobs = await _context.Jobs
                .OrderBy(j => j.JobType)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var jobsDto = _mapper.Map<IEnumerable<JobDto>>(jobs);
            return Ok(jobsDto);
        }


    }
}
