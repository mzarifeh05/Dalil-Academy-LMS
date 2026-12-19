using Core.DTOs;
using Core.Entities;
using Core.Service;
using FluentValidation;
using Infra.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CourseController(ICourseService courseService) : ControllerBase
    {
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<PageResult<CourseResponseDTO>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 50);
            return Ok(await courseService.GetPageAsync(page, pageSize));
        }
        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<CourseResponseDTO>> GetById(int id)
        {
            var course = await courseService.GetByIdAsync(id);
            if (course is null) return NotFound(); return Ok(course);
        }
        [HttpPost]
        [Authorize(Roles =Roles.Admin)]
        public async Task<ActionResult<CourseResponseDTO>> Create(CreateCourseDTO dto)
        {
            var created = await courseService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        [HttpPut("{id:int}")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> Update(int id, Course course)
        {
            await courseService.UpdateAsync(id, course);
            return NoContent();
        }
        [HttpDelete("{id:int}")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> Delete(int id)
        {
            await courseService.DeleteAsync(id);
            return NoContent();
        }
    }
}
