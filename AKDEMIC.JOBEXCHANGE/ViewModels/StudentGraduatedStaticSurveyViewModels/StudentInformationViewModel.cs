// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.JOBEXCHANGE.ViewModels.StudentGraduatedStaticSurveyViewModels
{
    public class StudentInformationViewModel
    {
        public string StudentPhoneNumber { get; set; }
        public string StudentEmail { get; set; }
        public string StudentCurrentAddress { get; set; }
        public string AddressUbigeo { get; set; }

        //Campos de BD, no editables
        public string FullName { get; set; }
        public string Dni { get; set; }
        public string Faculty { get; set; }
        public string Career { get; set; }
        public string GraduatedTerm { get; set; }

        //Campos por Api de SUNEDU, no editables
        public string StudentStatus { get; set; }
        public bool IsWorking { get; set; }
        public string WorkerSituation { get; set; }
        public string CompanyRuc { get; set; }
        public string CompanyType { get; set; }
        public string CompanyName { get; set; }
        public string CompanyAddress { get; set; }
        public string UbigeoDistrict { get; set; }
        public string UbigeoDepartment { get; set; }
        public string CompanySector { get; set; } //Rubro de la empresa
        public string WorkerArea { get; set; } //Area en la que labora
        public string WorkerPosition { get; set; } //Cargo que desempeña
        public string MainFunctions { get; set; } //Funciones principales
        public decimal AverageSalary { get; set; } //Sueldo promedio mensual
        public string WorkerStartDate { get; set; } //Inicio de sus labores
        public string WorkerEndDate { get; set; } //Fin de sus labores
        public string BossName { get; set; } //Nombre de su jefe inmediato
        public string BossPhoneNumber { get; set; } //Número de telefono de su jefe
        public string BossEmail { get; set; } //Correo electronico de su jefe
    }

    public class ApiCompanyInfo
    {
        public List<ApiCompanyMainData> getDatosPrincipales { get; set; }
    }

    public class ApiCompanyMainData
    {
        public string ddp_nombre { get; set; }
        public string desc_ciiu { get; set; }
        public string desc_dep { get; set; } //Nombre de departamento
        public string desc_prov { get; set; } //Nombre de provincia
        public string desc_dist { get; set; } //Nombre del distrito
        public string ddp_nomvia { get; set; } //Nombre de la direccion
        public string ddp_numer1 { get; set; } //Numero de la calle
    }
}
