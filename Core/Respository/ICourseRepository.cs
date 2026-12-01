using Core.DTOs;
using Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Respository
{
    public interface ICourseRepository
    {
        Task<PageResult<CourseResponseDTO>> GetPageAsync(int page, int pageSize);
        Task<Course?> GetByIdAsync(int id);
        Task<Course> CreateAsync(Course course);
        Task UpdateAsync(Course course);
        Task<bool> DeleteAsync(int id);
    }
}
