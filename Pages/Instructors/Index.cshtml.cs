using ContosoUniversity.Models;
using ContosoUniversity.Models.SchoolViewModels; // ViewModel
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ContosoUniversity.Pages.Instructors
{
    public class IndexModel : PageModel
    {
        private readonly ContosoUniversity.Data.SchoolContext _context;

        public IndexModel(ContosoUniversity.Data.SchoolContext context)
        {
            _context = context;
        }

        public InstructorIndexData InstructorData { get; set; }
        public int InstructorID { get; set; }
        public int CourseID { get; set; }

        public async Task OnGetAsync(int? id, int? courseID)
        {
            InstructorData = new InstructorIndexData();

            // Carrega os instrutores com OfficeAssignment e cursos (incluindo Departamento)
            InstructorData.Instructors = await _context.Instructors
                .Include(i => i.OfficeAssignment)
                .Include(i => i.Courses)
                    .ThenInclude(c => c.Department)
                .OrderBy(i => i.LastName)
                .ToListAsync();

            if (id != null)
            {
                InstructorID = id.Value;
                var instructor = InstructorData.Instructors
                    .Where(i => i.ID == id.Value)
                    .Single();
                InstructorData.Courses = instructor.Courses;
            }

            if (courseID != null)
            {
                CourseID = courseID.Value;
                var enrollments = await _context.Enrollments
                    .Where(e => e.CourseID == CourseID)
                    .Include(e => e.Student)
                    .ToListAsync();
                InstructorData.Enrollments = enrollments;
            }
        }
    }
}
