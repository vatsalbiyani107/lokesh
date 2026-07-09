using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pikeAPI.pikeModels;
using RouteAttribute = Microsoft.AspNetCore.Mvc.RouteAttribute;

namespace pikeAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        pikeContext dbcontext;
        public WeatherForecastController(pikeContext _dbcontext)
        {
            dbcontext = _dbcontext;
        }
        private static readonly string[] Summaries =
        [
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        ];

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }
        [HttpGet]
        [Route("/api/slabs/{slabid}")]
        public ActionResult<tblSlab> getSlab(string slabid)
        {
            var vslab = (from s in dbcontext.tblSlabs
                         where s.Slabid == slabid
                         select s).FirstOrDefault();
            if (vslab != null)
                return Ok(vslab);
            else
                return NotFound();
        }
        [HttpGet]
        [Route("/api/slabs")]
        public ActionResult<tblSlab> getSlab(string status, DateTime fromdt, DateTime todt)
        {
            var vlstslab = (from s in dbcontext.tblSlabs
                            where (s.status == status || status == "") && s.updatedAt >= fromdt && s.updatedAt <= todt
                            select s).ToList();
            if (vlstslab != null)
                return Ok(vlstslab);
            else
                return NotFound();
        }

        [HttpPost]
        [Route("/api/slabs/ingest")]
        public ActionResult getSlab(tblSlab slab)
        {
            var vslab = (from s in dbcontext.tblSlabs
                         where s.Slabid == slab.Slabid
                         select s).FirstOrDefault();
            slab.updatedAt = DateTime.Now;
            if (vslab != null)
            {
                vslab.weight = slab.weight;
                vslab.Length = slab.Length;
                vslab.width = slab.width;
                vslab.status= slab.status;
            }
            else
            {
                dbcontext.tblSlabs.Add(slab);
            }
            dbcontext.SaveChanges();
            return Ok("Saved successfully");
        }
    }
}
