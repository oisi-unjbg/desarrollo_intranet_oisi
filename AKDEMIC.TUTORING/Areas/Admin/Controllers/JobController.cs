// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.ENTITIES.Models.Tutoring;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.TUTORING.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.TUTORING.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN)]
    [Area("Admin")]
    [Route("admin/jobs")]
    public class JobController : BaseController
    {
        protected readonly AkdemicContext _context;
        public JobController(
            AkdemicContext context)
        {
            _context = context;
        }


        [HttpGet("asigna-tutor-tutorados-periodo-anterior")]
        public async Task<IActionResult> AddTutorTutoringStudent()
        {
            var tutoringStudentRole = await _context.Roles.Where(x => x.Name == ConstantHelpers.ROLES.TUTORING_STUDENT).FirstOrDefaultAsync();
            var tutorRole = await _context.Roles.Where(x => x.Name == ConstantHelpers.ROLES.TUTOR).FirstOrDefaultAsync();

            if (tutoringStudentRole == null || tutorRole == null)
                return BadRequest("Verifique que el rol de tutorado y tutor existan");

            var actualTerm = await _context.Terms
                .Where(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE)
                .OrderByDescending(x => x.Year)
                .ThenByDescending(x => x.Number)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.Year,
                    x.Number,
                    x.Status,
                })
                .FirstOrDefaultAsync();

            var prevTerm = await _context.Terms
                .Where(x => x.Status == ConstantHelpers.TERM_STATES.FINISHED)
                .OrderByDescending(x => x.Year)
                .ThenByDescending(x => x.Number)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.Year,
                    x.Number,
                    x.Status,
                })
                .FirstOrDefaultAsync();

            if (actualTerm == null)
                return BadRequest("No se ha encontrado un periodo activo");

            if (prevTerm == null)
                return BadRequest("No se ha encontrado un periodo finalizado");

            //Relacion de tutor que sea docente y estudiante asignado en el periodo pasado
            var tutorTuroingStudentsPrevTerm = await _context.TutorTutoringStudents
                .Where(x => x.TutoringStudentTermId == prevTerm.Id && x.Tutor.User.Teachers.Any(y => y.UserId == x.Tutor.UserId))
                .Select(x => new
                {
                    x.TutorId,
                    x.TutoringStudentStudentId,
                    x.TutoringStudentTermId,
                    x.TutoringStudent.Student.UserId
                })
                .ToListAsync();

            //Matriculados en el periodo actual
            var students = await _context.StudentSections
                .Where(x => x.Section.CourseTerm.TermId == actualTerm.Id && x.Status != ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN)
                .GroupBy(x => new { x.StudentId, x.Student.UserId })
                .Select(x => new
                {
                    x.Key.StudentId,
                    x.Key.UserId
                })
                .ToListAsync();

            //Tutorados periodo actual
            var tutoringStudentActualTerm = await _context.TutoringStudents
                .Where(x => x.TermId == actualTerm.Id)
                .Select(x => new
                {
                    x.StudentId,
                    x.TermId
                })
                .ToListAsync();

            //Tutor-Tutorados periodo actual
            var tutorTuroingStudentsActualTerm = await _context.TutorTutoringStudents
                .Where(x => x.TutoringStudentTermId == actualTerm.Id)
                .Select(x => new
                {
                    x.TutorId,
                    x.TutoringStudentStudentId,
                    x.TutoringStudentTermId,
                })
                .ToListAsync();

            bool inserted = false;

            HashSet<string> tutorsAsigned = new HashSet<string>();

            //Recorremos la relacion de tutores que son docentes con estudiantes del periodo pasado
            for (int i = 0; i < tutorTuroingStudentsPrevTerm.Count; i++)
            {
                //Validar que el estudiante este matriculado en el periodo actual
                if (!students.Any(x => x.StudentId == tutorTuroingStudentsPrevTerm[i].TutoringStudentStudentId))
                {
                    //Si no esta matriculado en el periodo actual ignorar
                    continue;
                }

                //Si no existe en periodo actual
                if (!tutoringStudentActualTerm.Any(x => x.StudentId == tutorTuroingStudentsPrevTerm[i].TutoringStudentStudentId))
                {
                    //Crear tutorados
                    var tutoringStudent = new ENTITIES.Models.Tutoring.TutoringStudent
                    {
                        StudentId = tutorTuroingStudentsPrevTerm[i].TutoringStudentStudentId,
                        TermId = actualTerm.Id,
                    };

                    await _context.TutoringStudents.AddAsync(tutoringStudent);
                    inserted = true;
                }

                //Si no tiene rol de tutorado asignado agregarle
                if (!await _context.UserRoles.AnyAsync(x => x.UserId == tutorTuroingStudentsPrevTerm[i].UserId && x.Role.Name == ConstantHelpers.ROLES.TUTORING_STUDENT))
                {
                    await _context.UserRoles.AddAsync(new ENTITIES.Models.Generals.ApplicationUserRole
                    {
                        UserId = tutorTuroingStudentsPrevTerm[i].UserId,
                        RoleId = tutoringStudentRole.Id
                    });
                    inserted = true;
                }



                //Validar que no esta asignado actualmente
                if (!tutorTuroingStudentsActualTerm.Any(x => x.TutoringStudentStudentId == tutorTuroingStudentsPrevTerm[i].TutoringStudentStudentId && x.TutorId == tutorTuroingStudentsPrevTerm[i].TutorId))
                {
                    var tutorTutoringStudent = new TutorTutoringStudent
                    {
                        TutorId = tutorTuroingStudentsPrevTerm[i].TutorId,
                        TutoringStudentStudentId = tutorTuroingStudentsPrevTerm[i].TutoringStudentStudentId,
                        TutoringStudentTermId = actualTerm.Id,
                    };

                    tutorsAsigned.Add(tutorTuroingStudentsPrevTerm[i].TutorId);
                    await _context.TutorTutoringStudents.AddAsync(tutorTutoringStudent);
                    inserted = true;
                }
            }

            foreach (var tutor in tutorsAsigned)
            {
                //Si no tiene rol de tutor asignado agregarle
                if (!await _context.UserRoles.AnyAsync(x => x.UserId == tutor && x.Role.Name == ConstantHelpers.ROLES.TUTOR))
                {
                    await _context.UserRoles.AddAsync(new ENTITIES.Models.Generals.ApplicationUserRole
                    {
                        UserId = tutor,
                        RoleId = tutorRole.Id
                    });
                    inserted = true;
                }
            }

            if (inserted) await _context.SaveChangesAsync();

            return Ok($"Se han asignados los tutores del periodo {prevTerm.Name} a los estudiantes matriculados en el periodo {actualTerm.Name} respectivamente");
        }

        [HttpGet("libera-asignacion-tutores-sin-carga-periodo-actual")]
        public async Task<IActionResult> RemoveTutorTutoringStudent()
        {

            var actualTerm = await _context.Terms
                .Where(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE)
                .OrderByDescending(x => x.Year)
                .ThenByDescending(x => x.Number)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.Year,
                    x.Number,
                    x.Status,
                })
                .FirstOrDefaultAsync();

            if (actualTerm == null)
                return BadRequest("No se ha encontrado un periodo activo");

            //Docentes con carga academica
            var teachers = await _context.TeacherSections
                .Where(x => x.Section.CourseTerm.TermId == actualTerm.Id)
                .GroupBy(x => x.TeacherId)
                .Select(x => x.Key)
                .ToListAsync();


            //Tutor-Tutorados periodo actual, que no esten en la lista de docentes de carga academica
            var tutorTuroingStudentsActualTerm = await _context.TutorTutoringStudents
                .Where(x => x.TutoringStudentTermId == actualTerm.Id && x.Tutor.User.Teachers.Any(y => y.UserId == x.Tutor.UserId) && !teachers.Contains(x.TutorId))
                .ToListAsync();
            var deleted = 0;
            if (tutorTuroingStudentsActualTerm != null && tutorTuroingStudentsActualTerm.Count > 0)
            {
                _context.TutorTutoringStudents.RemoveRange(tutorTuroingStudentsActualTerm);
                deleted = tutorTuroingStudentsActualTerm.Count;
                await _context.SaveChangesAsync();
            }

            return Ok($"Se han desasignados {deleted} registros");
        }
    }
}
