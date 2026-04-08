// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;

namespace AKDEMIC.ENROLLMENT.ViewModels.SuneduApiViewModels
{
    public class UploadResponseModel
    {
        public bool hasErrors { get; set; }
        public bool hasWarnings { get; set; }
        public bool success { get; set; }

        public UploadResponseDataModel data { get; set; }
    }

    public class UploadResponseDataModel
    {
        public bool esValido { get; set; }
        public int estado { get; set; }
        public string estadoDesc { get; set; }
        public bool evaluado { get; set; }

        public string fechaCreacion { get; set; }
        public string fechaProcesamientoFin { get; set; }
        public string fechaProcesamientoInicio { get; set; }

        public Guid id { get; set; }
        public Guid idOrdenEvaluacion { get; set; }

        public string nombre { get; set; }
        public int numeroImagen { get; set; }
        public string observaciones { get; set; }

        public Guid parametroValidacion { get; set; }
        public int tamanio { get; set; }

        public UploadResponseResultModel resultado { get; set; }
    }

    public class UploadResponseResultModel
    {
        public UploadResponseFaceModel cara { get; set; }

        public List<UploadResponseSizeModel> caras { get; set; }

        public string colorFondo { get; set; }

        public UploadResponseFileInfoModel fileInfo { get; set; }

        //public string objetos { get; set; }

        public string observacion { get; set; }

        //public string observacionFile { get; set; }

        public List<UploadResponseSizeModel> ojos { get; set; }

        public string ojosSinLentes { get; set; }
    }

    public class UploadResponseFaceModel
    {
        public UploadResponseLocationModel caraLocation { get; set; }
        public List<UploadResponsePositionModel> labioInferior { get; set; }
        public List<UploadResponsePositionModel> labioSuperior { get; set; }
        public List<UploadResponsePositionModel> ojoDer { get; set; }
        public List<UploadResponsePositionModel> ojoIzq { get; set; }
    }

    public class UploadResponseLocationModel
    {
        public int bottom { get; set; }
        public int left { get; set; }
        public int right { get; set; }
        public int top { get; set; }
    }

    public class UploadResponsePositionModel
    {
        public int x { get; set; }
        public int y { get; set; }

    }
    public class UploadResponseSizeModel
    {
        public int x { get; set; }
        public int y { get; set; }
        public int height { get; set; }
        public int width { get; set; }
    }
    public class UploadResponseFileInfoModel
    {
        public decimal resolucionHorizontal { get; set; }
        public decimal resolucionVertical { get; set; }
        public int tamaño { get; set; }
        public int height { get; set; }
        public int width { get; set; }
    }
}
