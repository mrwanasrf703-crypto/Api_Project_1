using Azure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.JsonPatch;   
using Microsoft.EntityFrameworkCore;
using WebApplication22.Models;

namespace WebApplication22.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {

        public ValuesController(TestApiContext db)
        {
            _db = db;
        }

        private readonly TestApiContext _db;

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var data = await _db.Cates.ToListAsync();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> Get(int id)
        {
            var data = await _db.Cates.SingleOrDefaultAsync(x => x.Id == id);
            if (data == null) return NotFound();
            return Ok(data);
        }
        [HttpPost]
        public async Task<ActionResult> Add(string cate, string dec)
        {
            var newCate = new Cate { Name = cate, Description = dec };
            _db.Cates.Add(newCate);
            await _db.SaveChangesAsync();
            return Ok(newCate);
        }
        [HttpPut]

        public async Task<IActionResult> Update(Cate cate)
        {
            var c = await _db.Cates.SingleOrDefaultAsync(x => x.Id == cate.Id);
            if (c == null) return NotFound();
            c.Name = cate.Name;
            _db.SaveChanges();
            return Ok(c);
        }


        //[HttpPatch("{id}")]
        //public async Task<IActionResult> Updatecat(
        //    [FromBody] JsonPatchDocument<Cate> cate,
        //    [FromRoute] int id)
        //{
        //    var c = await _db.Cates.SingleOrDefaultAsync(x => x.Id == id);

        //    if (c == null)
        //        return NotFound();

        //    cate.ApplyTo(c);

        //    await _db.SaveChangesAsync();

        //    return Ok(c);
        //}





        [HttpDelete("{id}")]

        public async Task<IActionResult> Delete(int id)
        {
            var c = await _db.Cates.SingleOrDefaultAsync(x => x.Id == id);
            if (c == null) return NotFound();
            _db.Cates.Remove(c);
            await _db.SaveChangesAsync();
            return Ok(c);
        }
    }
}