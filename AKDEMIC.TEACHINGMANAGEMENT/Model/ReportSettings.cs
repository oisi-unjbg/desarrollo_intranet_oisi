// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Model
{
    public class ReportSettings
    {
        #region Admin/AcademicChargeController
        //admin/academiccharge/carga-academica/{teacherId}
        public string ReportHeaderText { get; set; } = "VICERRECTORADO ACADÉMICO";
        //admin/academiccharge/carga-academica-general/{termId}
        public string GeneralAcademicChargeHeaderText { get; set; } = "VICERRECTORADO ACADÉMICO";
        //admin/academiccharge/carga-academica-general-excel/{termId}
        public string GeneralAcademicChargeExcelHeaderText { get; set; } = "VICERRECTORADO ACADÉMICO";
        //admin/academiccharge/carga-horaria/{termId}/
        //admin/academiccharge/carga-horaria/{termId}/{careerId}
        //admin/academiccharge/carga-horaria/{termId}/{careerId}/{curriculumId}
        public string AcademicChargeHeaderText { get; set; } = "VICERRECTORADO ACADÉMICO";
        //admin/academiccharge/asignaturas/{termId}/
        //admin/academiccharge/asignaturas/{termId}/{careerId}
        //admin/academiccharge/asignaturas/{termId}/{careerId}/{curriculumId}
        public string CoursesReportHeaderText { get; set; } = "VICERRECTORADO ACADÉMICO";
        //admin/academiccharge/
        //private function LoadCoursesPatternInformation
        public string LoadCoursesPatternInformationHeaderText { get; set; } = "VICERRECTORADO ACADÉMICO";

        //admin/academiccharge/distribucion-horaria/{termId}/
        //admin/academiccharge/distribucion-horaria/{termId}/{careerId}
        //admin/academiccharge/distribucion-horaria/{termId}/{careerId}/{curriculumId}
        public string Report3HeaderText { get; set; } = "VICERRECTORADO ACADÉMICO";

        //admin/academiccharge/reporte-consolidado-carga-academica-pdf
        public string GetConsolidatedAcademicLoadReportPdfHeaderText { get; set; } = "VICERRECTORADO ACADÉMICO";
        #endregion

        #region Admin/GroupController
        //admin/grupos/reporte-cursos-vacantes-pdf
        public string VacanciesReportHeaderText { get; set; } = "VICERRECTORADO ACADÉMICO";
        //admin/grupos/reporte-cursos-matriculados-vacantes-pdf
        public string EnrolledReportHeaderText { get; set; } = "VICERRECTORADO ACADÉMICO";
        #endregion

        #region Admin/PerformanceEvaluationController
        //admin/evaluacion-desempenio/{evaluationId}/exportar-resultado-pdf/{teacherId}/{fromRoleId}
        public string ExportTeacherResultPDFHeaderText { get; set; } = "VICERRECTORADO ACADÉMICO";
        //admin/evaluacion-desempenio/{evaluationId}/exportar-resultado-excel/{teacherId}/{fromRoleId}
        public string ExportTeacherResultExcelHeaderText { get; set; } = "VICERRECTORADO ACADÉMICO";
        #endregion

        #region Admin/ReportController
        //admin/reportes/asistencia-dia/pdf"
        public string Report2HeaderText { get; set; } = "VICERRECTORADO ACADÉMICO";
        //admin/reportes/asistencias-clases/reporte
        public string GetTeacherClassAssistanceReportHeaderText { get; set; } = "VICERRECTORADO ACADÉMICO";
        #endregion

        #region Admin/ScoreInputScheduleController
        //admin/cronograma-de-ingreso-de-notas/get-reporte-consolidado-pdf
        public string GetConsolidiatedReportPdfHeaderText { get; set; } = "VICERRECTORADO ACADÉMICO";
        //admin/cronograma-de-ingreso-de-notas/get-reporte-consolidado-excel
        public string GetConsolidiatedReportExcelHeaderText { get; set; } = "VICERRECTORADO ACADÉMICO";
        #endregion

        #region Admin/TeacherSectionController
        //admin/secciones-profesores/exportar-carga-horaria-pdf
        public string GetCourseSectionScheduleLoadHeaderText { get; set; } = "VICERRECTORADO ACADÉMICO";
        #endregion


        #region Admin/TeachingLoadTypeController
        //admin/tipos-de-carga/report-docente-pdf
        public string GetReportTeacherPDFHeaderText { get; set; } = "VICERRECTORADO ACADÉMICO";
        #endregion

        #region Admin/CurriculumController
        //admin/plan-estudios/pdf/{id}
        public string AdminDownloadCurriculumPdfTechnologyOffice { get; set; } = "OFICINA DE TECNOLOGÍA INFORMÁTICA";
        #endregion

        #region Admin/CurriculumCourseModalityController
        //admin/modalidad-cursos/detalle/{id}/pdf
        public string CModalityDownloadCurriculumPdfTechnologyOffice { get; set; } = "OFICINA DE TECNOLOGÍA INFORMÁTICA";
        #endregion

        #region CareerDirector/CurriculumController
        //coordinador-academico/plan-estudios/pdf/{id}
        public string CareerDirectorDownloadCurriculumPdfTechnologyOffice { get; set; } = "OFICINA DE TECNOLOGÍA INFORMÁTICA";
        #endregion


    }
}
