// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Localization;
using Microsoft.Extensions.Localization;

namespace AKDEMIC.LAURASSIA.Helpers
{
    public class ConstantHelpers : CORE.Helpers.ConstantHelpers
    {
        public static bool CanShowPublishButton = true;

        public static bool HasTurnitinIntegration = false;
        public static bool HasProctorUIntegration = false;
        public static DateTime BlockDateTimeUTC = new DateTime(2022, 8, 7, 5, 0, 0, 0);

        public static class Project
        {
            public const string NAME = "Aula Virtual";
        }

        public const string TIMEZONE_NAME = "SA Pacific Standard Time";

        public const string ROLE_SUPER = "Supervisor";
        public const string ROLE_SUPERVISOR = "Supervisor Aula";
        public const string ROLE_MANAGER = "Superadmin";
        public const string ROLE_MANAGER_LAURASSIA = "Administrador de Laurassia";
        public const string ROLE_STUDENT = "Alumnos";
        public const string ROLE_TEACHER = "Docentes";
        public const string ROLE_SUPPORT = "Soporte de Usuarios,Soporte Docentes";
        public const string ROLE_TEACHER_STUDENT = "Docentes,Alumnos";
        public const string ROLE_TEACHER_STUDENT_SUPERVISOR = "Docentes,Alumnos,Supervisor," + ROLE_SUPERVISOR;
        public const string ROLE_TEACHER_MANAGER_SUPERVISOR = "Docentes,Superadmin,Supervisor,Administrador de Laurassia," + ROLE_SUPERVISOR;
        public const string ROLE_ALL = "Docentes,Alumnos,Supervisor,Superadmin,Administrador de Laurassia," + ROLE_SUPERVISOR;
        public const string ROLE_ALL_BUT_STUDENT = "Docentes,Supervisor,Superadmin,Administrador de Laurassia," + ROLE_SUPERVISOR;
        public const string ROLE_BOTH = "ALL";

        public const string RATED = "RA";
        public const string NOT_RATED = "NR";

        public const string TEMPORAL_STUDENT_ROLE = "tempstd";

        public const int MAX_CONTENTLENGTHMB = 100;
        public const int MAX_CONTENTLENGTHMB_NEWS = 3;
        public const int MAX_CONTENTLENGTH = 104857600;

        public static readonly int DEFAULT_MESSAGEPAGE_SIZE = 20;
        public static readonly int DEFAULT_GROUP_MESSAGEPAGE_SIZE = 10;
        public static readonly int DEFAULT_GROUP_FILEPAGE_SIZE = 3;

        public static string SUPPORT_EMAIL = "soporte@enchufate.pe";
        public static string SUPPORT_NAME = "Soporte Aula Virtual";

        public const string STATE_ACTIVE = "ACT";
        public const string STATE_INACTIVE = "INA";

        public const string CLASS_CALENDAR_PUBL = "fc-event-danger";
        public const string CLASS_CALENDAR_PRIV = "fc-event-success";

        public const string LOG_FILE = "log/Log.txt";
        public const string EXCEL_TEMPLATES_FOLDER = "excelTemplates";
        public const string EXCEL_TEMP_FOLDER = "excelTemplates/temp";

        public const string CONTENT_TYPE_STREAM = "application/octet-stream";
        public const string CONTENT_TYPE_PDF = "application/pdf";
        public const string CONTENT_TYPE_IMAGE_SVG = "image/svg+xml";

        public const string FORMAT_PDF = ".pdf";
        public const string FORMAT_PNG = ".png";
        public const string FORMAT_JPG = ".jpg";
        public const string FORMAT_SVG = ".svg";

        public const string ESTADO_ACTIVO = "ACT";
        public const string ESTADO_INACTIVO = "INA";
        public const string ESTADO_ELIMINADO = "ELI";
        public const string ESTADO_PENDIENTE = "PEN";
        public const string ESTADO_FINALIZADO = "FIN";
        public const string ESTADO_ANULADO = "ANU";
        public const string ESTADO_RECHAZADO = "RCH";
        public const string ESTADO_APROBADO = "APR";

        public const string FORUM_TYPE_DISCUCION = "DISC";
        public const string FORUM_TYPE_PARTICIPACION = "PART";
        public const string FORUM_TYPE_COMENTARIOS = "COMN";
        public const string FORUM_TYPE_QUESTIONS = "QUES";

        public const string UNIT_TYPE_FOLDER = "Folder";
        public const string UNIT_TYPE_FILE = "File";

        public static string CONTENT_FILEGROUPS = "filegroups";
        public static string CONTENT_CONTENT = ConstantHelpers.GENERAL.FileStorage.STORAGE_MODE == ConstantHelpers.FileStorage.Mode.HUAWEI_STORAGE_MODE ? "contentn" : "content";
        public static string CONTENT_HOMEWORKS = ConstantHelpers.GENERAL.FileStorage.STORAGE_MODE == ConstantHelpers.FileStorage.Mode.HUAWEI_STORAGE_MODE ? "homeworkn" : "homework";
        public static string CONTENT_FORUMS = ConstantHelpers.GENERAL.FileStorage.STORAGE_MODE == ConstantHelpers.FileStorage.Mode.HUAWEI_STORAGE_MODE ? "homeworkn" : "homework";
        public static string CONTENT_MANUAL = ConstantHelpers.GENERAL.FileStorage.STORAGE_MODE == ConstantHelpers.FileStorage.Mode.HUAWEI_STORAGE_MODE ? "manualn" : "manual";
        public static string CONTENT_PAPER = "paper";
        public static string CONTENT_NEW = ConstantHelpers.GENERAL.FileStorage.STORAGE_MODE == ConstantHelpers.FileStorage.Mode.HUAWEI_STORAGE_MODE ? "newsn" : "news";
        public static string CONTENT_SUPPORT = ConstantHelpers.GENERAL.FileStorage.STORAGE_MODE == ConstantHelpers.FileStorage.Mode.HUAWEI_STORAGE_MODE ? "supportn" : "support";
        public static string CONTENT_READING = "reading";
        public static string CONTENT_TASK = ConstantHelpers.GENERAL.FileStorage.STORAGE_MODE == ConstantHelpers.FileStorage.Mode.HUAWEI_STORAGE_MODE ? "taskn" : "task";
        public static string CONTENT_CONTEST = "contest";
        public static string CONTENT_USER_PROFILE = ConstantHelpers.GENERAL.FileStorage.STORAGE_MODE == ConstantHelpers.FileStorage.Mode.HUAWEI_STORAGE_MODE ? "user-profilen" : "user-profile";
        public static string CONTENT_EVALUATIONS = "evaluations";
        public static string CONTENT_COURSE = "course";
        public static string CONTENT_REQUIREMENT = "requirement";
        public static string CONTENT_GUIDE = "guides";
        public static string CONTENT_EVA = "eva";

        public const string READING_TYPE_REQUIERED = "REQ";
        public const string READING_TYPE_OPTIONAL = "OPT";

        public static class EXTENSION_FILES
        {
            public const byte ALL = 0;
            public const byte PDF = 1;
            public const byte PPT = 2;
            public const byte AUDIO = 3;
            public const byte IMAGE = 4;
            public const byte VIDEO = 5;
            public const byte OFFICE = 6;
            public const byte SHEETS = 7;
            public const byte DOCUMENT = 8;
            public const byte COMPRESSED = 9;

            public static Dictionary<byte, string> EXTENSIONS = new Dictionary<byte, string>()
            {
                { ALL, null },
                { PDF, ".pdf" },
                { PPT, ".pps,.ppt,.pptx" },
                { AUDIO, ".mp3,.ogg,.wma,.wav" },
                { SHEETS, ".xls,.xlsx,.xlsm,.ods" },
                { DOCUMENT, ".pdf,.doc,.docx,.txt,.xml" },
                { OFFICE, ".doc,.docx,.xls,.xlsx,.ppt,.pptx" },
                { VIDEO, ".3gp,.avi,.flv,.mkv,.mp4,.mpeg,.wmv"},
                { IMAGE, ".bmp,.gif,.jpg,.jpeg,.png,.svg,.tiff" },
                { COMPRESSED, ".zip,.rar,.7z,.tar,.gz,.rpm,.pkg" }
            };
        }

        public static class HOMEWORK_TYPE_RUBRIC
        {
            public const byte BASIC = 0;
            public const byte ADVANCED = 1;
        }

        public static class Turnitin
        {
            public static class Status
            {
                public const byte Created = 0;
                public const byte Uploaded = 1;
                public const byte Complete = 2;
            }
        }

        public static class Layout
        {
            public static readonly string LAYOUT_PATH = "~/Views/Shared/_Layout.cshtml";
            public static readonly string LOGINLAYOUT_PATH = "~/Views/Shared/_LoginLayout.cshtml";
            public static readonly string ADMINLAYOUT_PATH = "~/Views/Shared/_LayoutAdmin.cshtml";
            public static readonly string PORTALLAYOUT_PATH = "~/Views/Shared/_LayoutPortal.cshtml";
        }
    }
}
