// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENROLLMENT.ViewModels.UncpViewModels;
using AKDEMIC.ENTITIES.Models.Admission;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.ENTITIES.Models.TeachingManagement;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace AKDEMIC.ENROLLMENT.Controllers
{
    [Route("isep/jobs")]
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN)]
    public class IsepController : BaseController
    {
        private readonly AkdemicContext _context;

        public IsepController(AkdemicContext context,
            UserManager<ApplicationUser> userManager) : base(userManager)
        {
            _context = context;

        }

        private const string NpgSqlConnectionString = "Host=152.44.37.241;Database=isep_acad;Username=root;Password=TIEnchufate.2016;Command Timeout=0;Timeout=300;Internal Command Timeout=0;Pooling=false";

        [HttpGet("importar-escuelas")]
        public async Task<IActionResult> ImportCareers()
        {
            var campus = await _context.Campuses.FirstOrDefaultAsync();
            if (campus == null)
            {
                campus = new Campus
                {
                    Code = "SP",
                    Name = "Sede Principal",
                };
                await _context.Campuses.AddAsync(campus);
                await _context.SaveChangesAsync();
            }

            var currentCareers = await _context.Careers.ToListAsync();
            var currentCampusCareers = await _context.CampusCareers.ToListAsync();

            var faculties = new List<Faculty>();
            var careers = new List<Career>();
            var campusCareers = new List<CampusCareer>();

            using (var npgSqlConnection = new NpgsqlConnection(NpgSqlConnectionString))
            {
                await npgSqlConnection.OpenAsync();

                var cmd = npgSqlConnection.CreateCommand();
                cmd.CommandText = "select * from carreras where deleted_at is null";
                var reader = await cmd.ExecuteReaderAsync();

                using (reader)
                {
                    while (await reader.ReadAsync())
                    {
                        var id = reader.GetInt32(0);
                        var name = reader.GetString(1);
                        var resolution = reader.GetString(4);

                        if (currentCareers.Any(x => x.RelationId == id.ToString()))
                            continue;

                        var faculty = new Faculty
                        {
                            Code = id.ToString(),
                            IsActive = true,
                            Name = name,
                            RelationId = id.ToString(),
                            DecanalResolutionNumber = resolution,
                        };
                        faculties.Add(faculty);

                        var career = new Career
                        {
                            Code = id.ToString(),
                            Name = name,
                            IsActive = true,
                            RelationId = id.ToString(),
                            Faculty = faculty,
                            DecanalResolutionNumber = resolution
                        };
                        careers.Add(career);

                        var campusCareer = new CampusCareer
                        {
                            CampusId = campus.Id,
                            Career = career
                        };
                        campusCareers.Add(campusCareer);
                    }
                }

                await npgSqlConnection.CloseAsync();
            }

            await _context.Faculties.AddRangeAsync(faculties);
            await _context.Careers.AddRangeAsync(careers);
            await _context.CampusCareers.AddRangeAsync(campusCareers);
            await _context.SaveChangesAsync();

            return Ok($"Carga completada. Escuelas creadas: {careers.Count}");
        }

        [HttpGet("importar-periodos")]
        public async Task<IActionResult> ImportTerms()
        {
            var currentTerms = await _context.Terms.ToListAsync();
            var terms = new List<Term>();

            using (var npgSqlConnection = new NpgsqlConnection(NpgSqlConnectionString))
            {
                await npgSqlConnection.OpenAsync();

                var cmd = npgSqlConnection.CreateCommand();
                cmd.CommandText = "select * from semestre_academicos";
                var reader = await cmd.ExecuteReaderAsync();

                using (reader)
                {
                    while (await reader.ReadAsync())
                    {
                        var id = reader.GetInt32(0);
                        var year = reader.GetInt32(1);
                        var number = reader.GetInt32(2);

                        var startDate = new DateTime(year, number, 1);
                        var endDate = new DateTime(year, number, 1);

                        var term = new Term
                        {
                            Name = $"{year}-{number}",
                            Year = year,
                            Number = number.ToString(),
                            RelationId = id.ToString(),
                            AbsencePercentage = 25,
                            IsSummer = false,
                            MinGrade = 11,

                            StartDate = startDate,
                            EndDate = endDate,
                            EnrollmentStartDate = startDate,
                            EnrollmentEndDate = endDate,
                            ComplementaryEnrollmentStartDate = startDate,
                            ComplementaryEnrollmentEndDate = endDate,
                            RectificationStartDate = startDate,
                            RectificationEndDate = endDate,
                            ClassStartDate = startDate,
                            ClassEndDate = endDate,
                            PreEnrollmentStartDate = startDate,
                            PreEnrollmentEndDate = endDate,

                            Status = ConstantHelpers.TERM_STATES.FINISHED,
                            ResolutionNumber = $"Resolucion 00{number}-{year}"
                        };

                        if (currentTerms.Any(x => x.RelationId == term.RelationId)) continue;

                        terms.Add(term);
                    }
                }

                await npgSqlConnection.CloseAsync();
            }

            await _context.Terms.AddRangeAsync(terms);
            await _context.SaveChangesAsync();

            return Ok($"Carga completada. Facultades creadas: {terms.Count}");
        }

        [HttpGet("importar-planes-estudio")]
        public async Task<IActionResult> ImportCurriculums()
        {
            var careers = await _context.Careers.ToListAsync();

            //CREA PLANES DE ESTUDIO
            var currentCurriculums = await _context.Curriculums.ToListAsync();
            var curriculums = new List<Curriculum>();
            using (var npgSqlConnection = new NpgsqlConnection(NpgSqlConnectionString))
            {
                await npgSqlConnection.OpenAsync();

                var cmd = npgSqlConnection.CreateCommand();
                cmd.CommandText = "select * from plan_curriculars";
                var reader = await cmd.ExecuteReaderAsync();

                using (reader)
                {
                    while (await reader.ReadAsync())
                    {
                        var id = reader.GetInt32(0);

                        var careerId = reader.GetInt32(1);
                        var career = careers.FirstOrDefault(x => x.RelationId == careerId.ToString());

                        var name = reader.GetString(2);

                        var date = reader.GetDateTime(4);

                        var curriculum = new Curriculum
                        {
                            Code = name,
                            RelationId = id.ToString(),
                            CareerId = career.Id,
                            IsActive = true,
                            Year = date.Year,
                            ValidityStart = date
                        };

                        if (currentCurriculums.Any(x => x.RelationId == curriculum.RelationId)) continue;
                        curriculums.Add(curriculum);
                    }
                }

                await npgSqlConnection.CloseAsync();
            }
            await _context.Curriculums.AddRangeAsync(curriculums);
            await _context.SaveChangesAsync();
            currentCurriculums = await _context.Curriculums.ToListAsync();

            //CREA COMPONENTES Y TIPOS BASE
            var currentCourses = await _context.Courses.ToListAsync();
            var courseTypes = await _context.CourseTypes.ToListAsync();
            if (courseTypes.Count == 0)
            {
                courseTypes = new List<CourseType>()
                {
                    new CourseType { Name = "General" },
                    new CourseType { Name = "Específico" },
                    new CourseType { Name = "Especialidad" }
                };

                await _context.CourseTypes.AddRangeAsync(courseTypes);
                await _context.SaveChangesAsync();
            }

            var courseComponents = await _context.CourseComponents.ToListAsync();
            if (courseComponents.Count == 0)
            {
                courseComponents = new List<CourseComponent>
                {
                    new CourseComponent { Name = "Componente de 1 unidad", QuantityOfUnits = 1 },
                    new CourseComponent { Name = "Componente de 2 unidades", QuantityOfUnits = 2 },
                    new CourseComponent { Name = "Componente de 3 unidades", QuantityOfUnits = 3 },
                    new CourseComponent { Name = "Componente de 4 unidades", QuantityOfUnits = 4 },
                    new CourseComponent { Name = "Componente de 5 unidades", QuantityOfUnits = 5 },
                    new CourseComponent { Name = "Componente de 6 unidades", QuantityOfUnits = 6 },
                    new CourseComponent { Name = "Componente de 7 unidades", QuantityOfUnits = 7 },
                    new CourseComponent { Name = "Componente de 8 unidades", QuantityOfUnits = 8 },
                    new CourseComponent { Name = "Componente de 9 unidades", QuantityOfUnits = 9 }
                };

                await _context.CourseComponents.AddRangeAsync(courseComponents);
                await _context.SaveChangesAsync();
            }

            var courses = new List<Course>();
            var academicYearCourses = new List<AcademicYearCourse>();

            //CREA CURSOS
            using (var npgSqlConnection = new NpgsqlConnection(NpgSqlConnectionString))
            {
                await npgSqlConnection.OpenAsync();

                var cmd = npgSqlConnection.CreateCommand();
                cmd.CommandText = "select distinct hpc.plan_curricular_id , dpc.curso , dpc.creditos , dpc.ciclo , dpc.horas from detalle_plan_curriculars dpc join history_plan_curriculars hpc on dpc.history_plan_id = hpc.id ";
                var reader = await cmd.ExecuteReaderAsync();

                using (reader)
                {
                    while (await reader.ReadAsync())
                    {
                        var curriculumId = reader.GetInt32(0);
                        var curriculum = currentCurriculums.FirstOrDefault(x => x.RelationId == curriculumId.ToString());

                        var name = reader.GetString(1);
                        var credits = reader.GetInt32(2);
                        var academicYear = reader.GetInt32(3);
                        var hours = reader.GetInt32(2);

                        var course = new Course
                        {
                            AreaId = null,
                            CareerId = curriculum.CareerId,
                            Code = name.Length > 3 ? name.Substring(0, 3) : name,
                            Name = name,
                            Credits = credits,
                            CourseTypeId = courseTypes.FirstOrDefault().Id,
                            PracticalHours = 0,
                            TheoreticalHours = (byte)hours,
                            SeminarHours = 0,
                            VirtualHours = 0,
                            CourseComponentId = courseComponents.FirstOrDefault().Id,
                            RelationId = $"{curriculumId}-{academicYear}",
                            SpecialtyId = null
                        };

                        if (currentCourses.Any(x => x.RelationId == course.RelationId)) continue;
                        courses.Add(course);

                        var academicYearCourse = new AcademicYearCourse
                        {
                            AcademicYear = (byte)academicYear,
                            Course = course,
                            CurriculumId = curriculum.Id,
                            IsElective = false,
                            //IsElective = type == "e",
                        };

                        academicYearCourses.Add(academicYearCourse);
                    }
                }

                await npgSqlConnection.CloseAsync();
            }
            await _context.Courses.AddRangeAsync(courses);
            await _context.AcademicYearCourses.AddRangeAsync(academicYearCourses);
            await _context.SaveChangesAsync();

            return Ok($"Carga completada. Planes creados: {curriculums.Count}");
        }


        [HttpGet("importar-docentes")]
        public async Task<IActionResult> ImportTeachers()
        {
            var users = await _context.Users
                .Select(x => new
                {
                    x.UserName,
                    x.Id,
                    x.RelationId
                })
                .ToListAsync();

            var teacherRole = await _context.Roles.FirstOrDefaultAsync(x => x.Name == ConstantHelpers.ROLES.TEACHERS);

            var newUsers = new List<ApplicationUser>();
            var newTeachers = new List<Teacher>();
            var newUserRoles = new List<ApplicationUserRole>();

            using (var npgSqlConnection = new NpgsqlConnection(NpgSqlConnectionString))
            {
                await npgSqlConnection.OpenAsync();

                var cmd = npgSqlConnection.CreateCommand();
                cmd.CommandText = "select id, ape_pat , ape_mat , name, dni, telefono , email , direccion from profesors p";
                var reader = await cmd.ExecuteReaderAsync();

                using (reader)
                {
                    while (await reader.ReadAsync())
                    {
                        var id = reader.GetInt32(0);
                        var paternal = reader.GetString(1);
                        var maternal = reader.GetString(2);
                        var names = reader.GetString(3);
                        var document = reader.GetString(4);

                        var phone = reader.IsDBNull(5) ? "---" : reader.GetString(5);
                        var email = reader.IsDBNull(6) ? null : reader.GetString(6);
                        var address = reader.IsDBNull(7) ? null : reader.GetString(7);

                        var birthDate = new DateTime(2000, 1, 1);
                        var sex = ConstantHelpers.SEX.UNDEFINED;
                        var civilStatus = ConstantHelpers.CIVIL_STATUS.SINGLE;

                        if (users.Any(x => x.UserName == document)
                            || newUsers.Any(x => x.UserName == document))
                            continue;

                        var user = new ApplicationUser
                        {
                            Address = address,
                            BirthDate = birthDate,
                            CivilStatus = civilStatus,
                            Sex = sex,

                            DistrictId = null,
                            DepartmentId = null,
                            ProvinceId = null,

                            Dni = document,
                            Document = document,
                            DocumentType = ConstantHelpers.DOCUMENT_TYPES.DNI,

                            Email = string.IsNullOrEmpty(email) ? "no-registra@uncp.edu.pe" : email,

                            FullName = $"{paternal} {maternal}, {names}",
                            Name = names,
                            PaternalSurname = paternal,
                            MaternalSurname = maternal,

                            PhoneNumber = phone,
                            PhoneNumber2 = null,
                            RelationId = id.ToString(),

                            UserName = document,
                            UserWeb = document,

                            EmailConfirmed = false,
                            PhoneNumberConfirmed = false,
                            TwoFactorEnabled = false,
                            LockoutEnabled = false,
                            SecurityStamp = Guid.NewGuid().ToString().ToLower(),

                            CreatedAt = DateTime.UtcNow,
                            CreatedBy = "sistema"
                        };

                        var passwordHashed = _userManager.PasswordHasher.HashPassword(user, document);

                        user.PasswordHash = passwordHashed;
                        user.NormalizedUserName = _userManager.NormalizeName(user.UserName).ToUpper();
                        user.NormalizedEmail = _userManager.NormalizeEmail(user.Email).ToUpper();

                        newUsers.Add(user);

                        var teacher = new Teacher
                        {
                            RelationId = user.RelationId,
                            AcademicDepartmentId = null,
                            CareerId = null,
                            Status = 1,
                            User = user
                        };

                        newTeachers.Add(teacher);

                        newUserRoles.Add(new ApplicationUserRole
                        {
                            User = user,
                            RoleId = teacherRole.Id
                        });
                    }
                }

                await npgSqlConnection.CloseAsync();
            }

            await _context.Users.AddRangeAsync(newUsers);
            await _context.UserRoles.AddRangeAsync(newUserRoles);
            await _context.Teachers.AddRangeAsync(newTeachers);
            await _context.SaveChangesAsync();

            return Ok($"Carga completada. Docentes creados: {newUsers.Count}");
        }


        [HttpGet("importar-estudiantes")]
        public async Task<IActionResult> ImportStudents()
        {
            var users = await _context.Users.ToListAsync();
            var students = await _context.Students.ToListAsync();

            var careers = await _context.Careers.ToListAsync();
            var curriculums = await _context.Curriculums.ToListAsync();
            var terms = await _context.Terms.ToListAsync();
            var admissionType = await _context.AdmissionTypes.FirstOrDefaultAsync();
            if (admissionType == null)
            {
                admissionType = new AdmissionType
                {
                    Abbreviation = "R",
                    Name = "REGULAR",
                    IsExonerated = false,
                    IsPermanent = true,
                    IsTransfer = false,
                    HasDisability = false,
                    PrivateSchoolConceptId = null,
                    PublicSchoolConceptId = null,
                    Resolution = "Resolución",
                    ResolutionDate = DateTime.UtcNow,
                    Type = ConstantHelpers.ADMISSION_MODE.NONE,
                    ValidityStart = DateTime.UtcNow.AddYears(-1),
                    ValidityEnd = null
                };

                await _context.AdmissionTypes.AddAsync(admissionType);
                await _context.SaveChangesAsync();
            }

            var studentRole = await _context.Roles.FirstOrDefaultAsync(x => x.Name == ConstantHelpers.ROLES.STUDENTS);

            var campus = await _context.Campuses.FirstOrDefaultAsync();

            var newUsers = new List<ApplicationUser>();
            var newUserRoles = new List<ApplicationUserRole>();
            var newStudents = new List<Student>();

            using (var npgSqlConnection = new NpgsqlConnection(NpgSqlConnectionString))
            {
                await npgSqlConnection.OpenAsync();

                var cmd = npgSqlConnection.CreateCommand();
                cmd.CommandText = "select a.id, a.ape_pat , a.ape_mat , a.name, a.direccion , a.telefono , a.dni , a.nacimiento , a.sexo , max(i.plan_curricular_id) as plan, a.created_at from alumnos a"
                    + " join inscripcions i on a.id = i.alumno_id group by a.id, a.ape_pat , a.ape_mat , a.name, a.direccion , a.telefono , a.dni , a.nacimiento , a.sexo, a.created_at";
                var reader = await cmd.ExecuteReaderAsync();

                using (reader)
                {
                    while (await reader.ReadAsync())
                    {
                        var id = reader.GetInt32(0);
                        var paternal = reader.GetString(1);
                        var maternal = reader.GetString(2);
                        var names = reader.GetString(3);
                        var address = reader.IsDBNull(4) ? null : reader.GetString(4);
                        var phone = reader.IsDBNull(5) ? null : reader.GetString(5);
                        var document = reader.GetString(6);
                        if (users.Any(x => x.Document == document))
                            continue;

                        var birthDate = (DateTime?)null;
                        try
                        {
                            birthDate = reader.GetValue(7) == DBNull.Value ? (DateTime?)null : reader.GetDateTime(7);
                            birthDate = birthDate.HasValue ? DateTime.SpecifyKind(birthDate.Value, DateTimeKind.Unspecified) : (DateTime?)null;
                            birthDate = birthDate.HasValue ? birthDate.Value.ToUtcDateTime() : (DateTime?)null;
                        }
                        catch (Exception)
                        {
                            birthDate = null;
                        }

                        var sexBool = reader.GetBoolean(8);
                        var sex = sexBool ? ConstantHelpers.SEX.MALE : ConstantHelpers.SEX.FEMALE;
                        var civilStatus = ConstantHelpers.CIVIL_STATUS.SINGLE;

                        var curriculumRelationId = reader.GetInt32(9);
                        var curriculum = curriculums.FirstOrDefault(x => x.RelationId == curriculumRelationId.ToString());
                        if (curriculum == null)
                            continue;

                        var createdDate = reader.GetDateTime(10);
                        var number = createdDate.Month > 6 ? "2" : "1";
                        var term = terms.FirstOrDefault(x => x.Name == $"{createdDate.Year}-{number}");

                        var user = new ApplicationUser
                        {
                            Address = address,
                            BirthDate = birthDate.HasValue ? birthDate.Value : DateTime.UtcNow,
                            CivilStatus = civilStatus,
                            Sex = sex,

                            DistrictId = null,
                            DepartmentId = null,
                            ProvinceId = null,

                            Dni = document,
                            Document = document,
                            DocumentType = ConstantHelpers.DOCUMENT_TYPES.DNI,

                            Email = "no-registra@isep.edu.pe",

                            FullName = $"{paternal} {maternal}, {names}",
                            Name = names,
                            PaternalSurname = paternal,
                            MaternalSurname = maternal,

                            PhoneNumber = phone,
                            PhoneNumber2 = null,
                            RelationId = id.ToString(),

                            UserName = document,
                            UserWeb = document,
                            CreatedAt = DateTime.UtcNow,
                            CreatedBy = "sistema",
                        };

                        var passwordHashed = _userManager.PasswordHasher.HashPassword(user, document);
                        user.PasswordHash = passwordHashed;
                        user.SecurityStamp = Guid.NewGuid().ToString().ToLower();
                        user.NormalizedUserName = _userManager.NormalizeName(user.UserName).ToUpper();
                        user.NormalizedEmail = _userManager.NormalizeEmail(user.Email).ToUpper();
                        newUsers.Add(user);

                        newUserRoles.Add(new ApplicationUserRole
                        {
                            User = user,
                            RoleId = studentRole.Id
                        });

                        var status = ConstantHelpers.Student.States.REGULAR;

                        var student = new Student
                        {
                            RelationId = id.ToString(),
                            AdmissionDate = null,
                            User = user,
                            CareerId = curriculum.CareerId,
                            CareerNumber = 1,
                            AdmissionTypeId = admissionType.Id,
                            AdmissionTermId = term.Id,
                            GraduationTermId = null,
                            FirstEnrollmentTermId = null,
                            FirstEnrollmentDate = null,
                            AcademicProgramId = null,
                            Status = status,
                            CurriculumId = curriculum.Id,
                            CurrentAcademicYear = 1,
                            CampusId = campus.Id
                        };
                        newStudents.Add(student);
                    }
                }

                await npgSqlConnection.CloseAsync();
            }

            await _context.Users.AddRangeAsync(newUsers);
            await _context.UserRoles.AddRangeAsync(newUserRoles);
            await _context.Students.AddRangeAsync(newStudents);
            await _context.SaveChangesAsync();

            return Ok($"Carga completada. Estudiantes creados: {newStudents.Count}");
        }

        [HttpGet("importar-matriculas")]
        [HttpGet("importar-matriculas/{careerRelationId}")]
        public async Task<IActionResult> ImportStudentSections()
        {
            var students = await _context.Students
                .Select(x => new
                {
                    x.Id,
                    x.RelationId
                }).ToListAsync();

            var courses = await _context.Courses
                .Select(x => new
                {
                    x.Id,
                    x.RelationId,
                    x.Name
                }).ToListAsync();

            var terms = await _context.Terms.ToListAsync();

            var data = new List<StudentSectionViewModel>();

            using (var npgSqlConnection = new NpgsqlConnection(NpgSqlConnectionString))
            {
                await npgSqlConnection.OpenAsync();

                var cmd = npgSqlConnection.CreateCommand();
                cmd.CommandText = "select distinct dm.id, m.semestre_academico_id , i.alumno_id , hpc.plan_curricular_id, dpc.ciclo , dpc.curso  , m.seccion , dm.nota, dm.subsanacion " +
                    "from detalle_matriculas dm " +
                    "join matriculas m on m.id = dm.matricula_id " +
                    "join inscripcions i on i.id = m.inscripcion_id " +
                    "join detalle_plan_curriculars dpc on dpc.id = dm.detalle_plan_curricular_id " +
                    "join history_plan_curriculars hpc on hpc.id = dpc.history_plan_id " +
                    "order by m.semestre_academico_id, i.alumno_id , dpc.ciclo , dpc.curso ";

                var reader = await cmd.ExecuteReaderAsync();

                using (reader)
                {
                    while (await reader.ReadAsync())
                    {
                        var id = reader.GetInt32(0);

                        var termId = reader.GetInt32(1);
                        var term = terms.FirstOrDefault(x => x.RelationId == termId.ToString());
                        if (term == null)
                            continue;

                        var studentId = reader.GetInt32(2);
                        var student = students.FirstOrDefault(x => x.RelationId == studentId.ToString());
                        if (student == null)
                            continue;

                        var curriculumRelationId = reader.GetInt32(3);
                        var academicYear = reader.GetInt32(4);
                        var courseName = reader.GetString(5);
                        var course = courses.FirstOrDefault(x => x.RelationId == $"{curriculumRelationId}-{academicYear}" && x.Name == courseName);
                        if (course == null)
                            continue;

                        var sectionCode = reader.GetString(6);
                        var grade = reader.IsDBNull(7) ? (int?)null : reader.GetInt32(7);
                        var isRectification = reader.GetBoolean(8);

                        var studentSection = new StudentSectionViewModel
                        {
                            RelationId = id.ToString(),
                            TermId = term.Id,
                            StudentId = student.Id,
                            CourseId = course.Id,
                            Section = sectionCode,
                            Grade = grade,
                            Rectification = isRectification
                        };

                        data.Add(studentSection);
                    }
                }

                await npgSqlConnection.CloseAsync();
            }

            var courseTerms = await _context.CourseTerms.ToListAsync();
            var sections = await _context.Sections.ToListAsync();

            var studentSections = await _context.StudentSections
                .Select(x => new
                {
                    x.StudentId,
                    x.SectionId,
                    x.Section.CourseTerm.TermId,
                    x.Section.CourseTerm.CourseId,
                    x.RelationId
                })
                .ToListAsync();

            var academicHistories = await _context.AcademicHistories
                .Select(x => new
                {
                    x.StudentId,
                    x.SectionId,
                    x.TermId,
                    x.CourseId,
                })
                .ToListAsync();

            var newCourseTerms = new List<CourseTerm>();
            var newSections = new List<Section>();
            var newStudentSections = new List<StudentSection>();
            var newAcademicHistories = new List<AcademicHistory>();

            foreach (var item in data)
            {
                var courseTerm = courseTerms.FirstOrDefault(x => x.TermId == item.TermId && x.CourseId == item.CourseId);
                if (courseTerm == null)
                {
                    courseTerm = new CourseTerm
                    {
                        Id = Guid.NewGuid(),
                        CourseId = item.CourseId,
                        TermId = item.TermId
                    };

                    //await _context.CourseTerms.AddAsync(courseTerm);
                    //await _context.SaveChangesAsync();
                    newCourseTerms.Add(courseTerm);
                    courseTerms.Add(courseTerm);
                }

                var section = sections.FirstOrDefault(x => x.CourseTermId == courseTerm.Id && x.Code == item.Section);
                if (section == null)
                {
                    section = new Section
                    {
                        Id = Guid.NewGuid(),
                        CourseTermId = courseTerm.Id,
                        CourseTerm = courseTerm,
                        Code = item.Section,
                        CreatedAt = DateTime.UtcNow,
                        GroupId = null,
                        Vacancies = 40,
                        CreatedBy = "sistema"
                    };
                    //await _context.Sections.AddAsync(section);
                    //await _context.SaveChangesAsync();
                    newSections.Add(section);
                    sections.Add(section);
                }

                if (studentSections.Any(x => x.RelationId == item.RelationId))
                    continue;

                var studentSection = new StudentSection
                {
                    SectionId = section.Id,
                    StudentId = item.StudentId,
                    CreatedAt = item.ReportDate,
                    CreatedBy = "sistema",
                    FinalGrade = item.Grade.HasValue ? item.Grade.Value : 0,
                    Status = !item.Grade.HasValue ? ConstantHelpers.STUDENT_SECTION_STATES.IN_PROCESS
                    : item.Grade < 11 ? ConstantHelpers.STUDENT_SECTION_STATES.DISAPPROVED
                    : ConstantHelpers.STUDENT_SECTION_STATES.APPROVED,
                    Try = 1,
                    RelationId = item.RelationId
                };
                newStudentSections.Add(studentSection);

                if (item.Grade.HasValue)
                {
                    var history = new AcademicHistory
                    {
                        SectionId = section.Id,
                        StudentId = item.StudentId,
                        CreatedAt = item.ReportDate,
                        CreatedBy = "sistema",
                        Grade = item.Grade.Value,
                        Approved = item.Grade >= 11,
                        Try = 1,
                        RelationId = item.RelationId,
                        CourseId = item.CourseId,
                        TermId = item.TermId,
                        Validated = false,
                        Withdraw = false,
                        Type = ConstantHelpers.AcademicHistory.Types.REGULAR,
                        Observations = item.Rectification ? "SUBSANACION" : null
                    };
                    newAcademicHistories.Add(history);
                }
            }

            await _context.CourseTerms.AddRangeAsync(newCourseTerms);
            await _context.Sections.AddRangeAsync(newSections);
            await _context.SaveChangesAsync();

            await _context.StudentSections.AddRangeAsync(newStudentSections);
            await _context.AcademicHistories.AddRangeAsync(newAcademicHistories);
            await _context.SaveChangesAsync();

            return Ok($"Carga completada. Matriculas creadas: {newStudentSections.Count}");
        }
    }
}
