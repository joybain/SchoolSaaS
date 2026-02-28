using Microsoft.AspNetCore.Mvc;
using Service.Manager.SetupModual;
using Service.ViewModel.Entatity;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace NSSLSCHOOL.Controller.ApiController.Setting_Module
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClassInfoController : ControllerBase
    {
        private readonly ClassManager _classManager;
        public ClassInfoController(ClassManager classManager)
        {
           _classManager = classManager;     
        }
        // GET: api/<ClassInfoController>
        [HttpGet]
        public IActionResult Get()
        {
            try
            {
                var entites = _classManager.GetAll().ToList();
                if (entites == null)
                    return NotFound();

                return Ok(entites);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = ex.Message,
                    detail = ex.InnerException?.Message
                    // stack চাইলে add করতে পারো:
                    // stack = ex.StackTrace
                });
            }
        }
        // GET api/<ClassInfoController>/5
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                var entites = _classManager.Get(id);
                if (entites == null)
                    return NotFound();
                return Ok(entites);
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        // POST api/<ClassInfoController>
        [HttpPost]
        public IActionResult Post([FromBody] ClassViewModel vm)
        {
            try
            {
               if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
               else
                {
                    var isSave = _classManager.Add(vm);

                    return Ok(isSave);
                }
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        // PUT api/<ClassInfoController>/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] ClassViewModel vm)
        {
            try
            {
                if(!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                var IsUpdate = _classManager.Update(id, vm);
                return Ok(IsUpdate);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        // DELETE api/<ClassInfoController>/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var entites = _classManager.LogicalRemove(id);
                return Ok(entites);

            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
