
#region Imports

using System;
using System.IO;
using Microsoft.Net.Http.Headers;
using Microsoft.AspNetCore.Http;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;

#endregion

namespace AKDEMIC.LAURASSIA.Helpers
{
    public static class ExcelHelper
    {
        #region ManageExcelFile

        public static String CrearArchivo(IFormFile archivo, String ruta)
        {
            var baseFileName = ContentDispositionHeaderValue
                    .Parse(archivo.ContentDisposition)
                    .FileName.ToString()
                    .Trim('"');

            var fileName = ruta + $@"\{baseFileName}";

            if (System.IO.File.Exists(fileName))
                System.IO.File.Delete(fileName);

            using (var fs = System.IO.File.Create(fileName))
            {
                archivo.CopyTo(fs);
                fs.Flush();
            }

            return fileName;
        }

        public static String[][] GetData(FileInfo file, int keyCol, String keyValue)
        {
            using (var package = new ExcelPackage(file))
            {
                var worksheet = package.Workbook.Worksheets[1];
                var clave = worksheet.Cells[1, keyCol].Value;

                if (clave == null)
                    return null;

                bool hasKey = clave.ToString() == keyValue;

                if (!hasKey)
                    return null;

                int rowCount = worksheet.Dimension.Rows;
                int colCount = worksheet.Dimension.Columns;

                var matriz = new String[rowCount - 1][];

                for (int row = 2; row <= rowCount; row++)
                {
                    var arrayOfData = new String[colCount];

                    for (int col = 1; col <= colCount; col++)
                    {
                        var data = worksheet.Cells[row, col].Value;

                        if (data != null)
                            arrayOfData[col - 1] = data.ToString();
                    }

                    matriz[row - 2] = arrayOfData;
                }

                return matriz;
            }
        }

        public static void WorsheetStyle(int cantColumnas, ExcelWorksheet worksheet, string metodo)
        {
            using (var range = worksheet.Cells[1, 1, 1, cantColumnas])
            {
                range.Style.Font.Bold = true;
                range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(Color.LightBlue);
                range.Style.Font.Color.SetColor(Color.Black);
            }

            string intervalo;

            switch (cantColumnas)
            {
                case 1: intervalo = "A1"; break;
                case 2: intervalo = "A1:B2"; break;
                case 3: intervalo = "A1:C3"; break;
                case 4: intervalo = "A1:D4"; break;
                case 5: intervalo = "A1:E5"; break;
                default:
                    throw new Exception("Ruta: " + metodo + " in ExcelHelper - Mensaje: Default option in Switch Statement");
            }

            worksheet.Cells[intervalo].AutoFilter = true;
            worksheet.Cells.AutoFitColumns(0);
            worksheet.Cells.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        }
        #endregion
    }
}