using AKDEMIC.ESCALAFON.ViewModels;

namespace AKDEMIC.ESCALAFON.Helpers
{
    public static class RouteHelpers
    {
        //ForAdmin
        public static BreadcrumbViewData GetRouteDataBySectionNumber(byte sectionNumber,string userId)
        {
            var route = new BreadcrumbViewData();

            switch (sectionNumber)
            {
                case ConstantHelpers.RESOLUTION_SECTIONS.DISPLACEMENT:
                    route.Area = "Resolution";
                    route.Controller = "Displacement";
                    route.Action = "Index";
                    route.Name = "Desplazamiento de Personal";
                    route.Url = $"/resolucion/usuarios/{userId}/desplazamientos";
                    break;
                case ConstantHelpers.RESOLUTION_SECTIONS.PROFESSIONAL_EXPERIENCE:
                    route.Area = "Resolution";
                    route.Controller = "ProfessionalExperience";
                    route.Action = "Index";
                    route.Name = "Experiencia Laboral";
                    route.Url = $"/resolucion/usuarios/{userId}/experiencia-laboral";
                    break;
                case ConstantHelpers.RESOLUTION_SECTIONS.CONTRACTS:
                    route.Area = "Resolution";
                    route.Controller = "Contract";
                    route.Action = "Index";
                    route.Name = "Carrera Laboral";
                    route.Url = $"/resolucion/usuarios/{userId}/contratos";
                    break;
                case ConstantHelpers.RESOLUTION_SECTIONS.BENEFITS:
                    route.Area = "Resolution";
                    route.Controller = "Benefit";
                    route.Action = "Index";
                    route.Name = "Record Laboral";
                    route.Url = $"/resolucion/usuarios/{userId}/record-laboral";
                    break;
                case ConstantHelpers.RESOLUTION_SECTIONS.PERFORMANCE_EVALUATION:
                    route.Area = "Resolution";
                    route.Controller = "PerformanceEvaluation";
                    route.Action = "Index";
                    route.Name = "Evaluaciones";
                    route.Url = $"/resolucion/usuarios/{userId}/evaluacion-laboral";
                    break;
                case ConstantHelpers.RESOLUTION_SECTIONS.OTHER_DOCUMENTATIONS:
                    route.Area = "Resolution";
                    route.Controller = "OtherDocumentation";
                    route.Action = "Index";
                    route.Name = "Otra Documentación de Índole Institucional";
                    route.Url = $"/resolucion/usuarios/{userId}/otra-documentacion";
                    break;
                case ConstantHelpers.RESOLUTION_SECTIONS.INVESTIGATION:
                    route.Area = "Resolution";
                    route.Controller = "Investigation";
                    route.Action = "Index";
                    route.Name = "Investigaciones y Publicaciones";
                    route.Url = $"/resolucion/usuarios/{userId}/investigaciones";
                    break;
                case ConstantHelpers.RESOLUTION_SECTIONS.DEMERIT:
                    route.Area = "Resolution";
                    route.Controller = "Demerit";
                    route.Action = "Index";
                    route.Name = "Deméritos";
                    route.Url = $"/resolucion/usuarios/{userId}/demeritos";
                    break;
                case ConstantHelpers.RESOLUTION_SECTIONS.MERIT:
                    route.Area = "Resolution";
                    route.Controller = "Merit";
                    route.Action = "Index";
                    route.Name = "Méritos";
                    route.Url = $"/resolucion/usuarios/{userId}/meritos";
                    break;
                default:
                    route.Area = "Admin";
                    route.Controller = "User";
                    route.Action = "Detail";
                    route.Name = "Detalle de Usuario";
                    route.Url = $"/admin/usuarios/{userId}/detalle";
                    break;
            }

            return route;
        }

        //ForUser
        public static BreadcrumbViewData GetRouteDataBySectionNumber(byte sectionNumber)
        {
            var route = new BreadcrumbViewData();

            switch (sectionNumber)
            {
                case ConstantHelpers.RESOLUTION_SECTIONS.DISPLACEMENT:
                    route.Area = "User";
                    route.Controller = "Displacement";
                    route.Action = "Index";
                    route.Name = "Desplazamiento de Personal";
                    route.Url = $"/user/resolucion/usuarios/desplazamientos";
                    break;
                case ConstantHelpers.RESOLUTION_SECTIONS.PROFESSIONAL_EXPERIENCE:
                    route.Area = "User";
                    route.Controller = "ProfessionalExperience";
                    route.Action = "Index";
                    route.Name = "Experiencia Laboral";
                    route.Url = $"/user/resolucion/usuarios/experiencia-laboral";
                    break;
                case ConstantHelpers.RESOLUTION_SECTIONS.CONTRACTS:
                    route.Area = "User";
                    route.Controller = "Contract";
                    route.Action = "Index";
                    route.Name = "Carrera Laboral";
                    route.Url = $"/user/resolucion/usuarios/contratos";
                    break;
                case ConstantHelpers.RESOLUTION_SECTIONS.BENEFITS:
                    route.Area = "User";
                    route.Controller = "Benefit";
                    route.Action = "Index";
                    route.Name = "Record Laboral";
                    route.Url = $"/user/resolucion/usuarios/record-laboral";
                    break;
                case ConstantHelpers.RESOLUTION_SECTIONS.PERFORMANCE_EVALUATION:
                    route.Area = "User";
                    route.Controller = "PerformanceEvaluation";
                    route.Action = "Index";
                    route.Name = "Evaluaciones";
                    route.Url = $"/user/resolucion/usuarios/evaluacion-laboral";
                    break;
                case ConstantHelpers.RESOLUTION_SECTIONS.OTHER_DOCUMENTATIONS:
                    route.Area = "User";
                    route.Controller = "OtherDocumentation";
                    route.Action = "Index";
                    route.Name = "Otra Documentación de Índole Institucional";
                    route.Url = $"/user/resolucion/usuarios/otra-documentacion";
                    break;
                case ConstantHelpers.RESOLUTION_SECTIONS.INVESTIGATION:
                    route.Area = "User";
                    route.Controller = "Investigation";
                    route.Action = "Index";
                    route.Name = "Investigaciones y Publicaciones";
                    route.Url = $"/user/resolucion/usuarios/investigaciones";
                    break;
                case ConstantHelpers.RESOLUTION_SECTIONS.DEMERIT:
                    route.Area = "User";
                    route.Controller = "Demerit";
                    route.Action = "Index";
                    route.Name = "Deméritos";
                    route.Url = $"/user/resolucion/usuarios/demeritos";
                    break;
                case ConstantHelpers.RESOLUTION_SECTIONS.MERIT:
                    route.Area = "User";
                    route.Controller = "Merit";
                    route.Action = "Index";
                    route.Name = "Méritos";
                    route.Url = $"/user/resolucion/usuarios/meritos";
                    break;
                default:
                    route.Area = "User";
                    route.Controller = "User";
                    route.Action = "Detail";
                    route.Name = "Detalle de Usuario";
                    route.Url = $"/user/usuarios/detalle";
                    break;
            }

            return route;
        }
    }
}
