using AIDI.Define;
using AIDI.Model.Systems.Excels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using AIDI.Core.Attributes.Excels;

namespace AIDI.Core.Utils
{
    public interface IExcelUtil
    {
        ExcelResponseViewModel GenerateExcel<T>(ExcelResponseTypeConstants excelResponseTypeConstants, List<T> list, string workSheetName, string fileName, string filePath, bool isHeaderName, string headerName);
    }

    public class ExcelUtil : IExcelUtil
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IHostingEnvironment _hostingEnvironment;

        public ExcelUtil(IHttpContextAccessor httpContextAccessor, IHostingEnvironment hostingEnvironment)
        {
            _httpContextAccessor = httpContextAccessor;
            _hostingEnvironment = hostingEnvironment;
        }

        public ExcelResponseViewModel GenerateExcel<T>(ExcelResponseTypeConstants excelResponseTypeConstants, List<T> list, string workSheetName, string fileName, string filePath, bool isHeaderName, string headerName)
        {
            ExcelResponseViewModel excelResponseViewModel = new ExcelResponseViewModel();

            try
            {
                string result = "";

                ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

                using (ExcelPackage excelPackage = new ExcelPackage())
                {
                    excelPackage.Workbook.Properties.Author = ExcelConstants.AUTHOR;

                    excelPackage.Workbook.Properties.Title = ExcelConstants.TITLE;

                    excelPackage.Workbook.Worksheets.Add(workSheetName);

                    ExcelWorksheet excelWorksheet = excelPackage.Workbook.Worksheets[0];

                    excelWorksheet.Name = workSheetName;

                    excelWorksheet.Cells.Style.Font.Size = ExcelConstants.FONT_SIZE_ROW;

                    excelWorksheet.Cells.Style.Font.Name = ExcelConstants.FONT_FAMILY_ROW;

                    if (list != null && list.Count > 0)
                    {
                        T row = list[0];

                        string[] columns = row.GetType().GetProperties().Where(p => p.GetCustomAttributes(true).FirstOrDefault(p => p.GetType() == typeof(ExcelColumnDisplayNameAttribute)) != null).Select(p => ((ExcelColumnDisplayNameAttribute)p.GetCustomAttributes(true).FirstOrDefault(p => p.GetType() == typeof(ExcelColumnDisplayNameAttribute))).DisplayName).ToArray();

                        int countColumn = columns.Length;

                        if (countColumn > 0)
                        {
                            int rowIndex = 1;
                            int columnIndex = 1;

                            if (isHeaderName)
                            {
                                excelWorksheet.Cells[rowIndex, 1].Value = headerName;
                                excelWorksheet.Cells[rowIndex, 1, rowIndex, countColumn].Merge = true;
                                excelWorksheet.Cells[rowIndex, 1, rowIndex, countColumn].Style.Font.Bold = ExcelConstants.FONT_WEIGHT_BOLD_HEADER;
                                excelWorksheet.Cells[rowIndex, 1, rowIndex, countColumn].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                                excelWorksheet.Cells[rowIndex, 1, rowIndex, countColumn].Style.Font.Name = ExcelConstants.FONT_FAMILY_HEADER;
                                excelWorksheet.Cells[rowIndex, 1, rowIndex, countColumn].Style.Font.Size = ExcelConstants.FONT_SIZE_HEADER;
                                excelWorksheet.Cells[rowIndex, 1, rowIndex, countColumn].Style.Fill.PatternType = ExcelFillStyle.Solid;
                                excelWorksheet.Cells[rowIndex, 1, rowIndex, countColumn].Style.Fill.BackgroundColor.SetColor(ExcelConstants.BACKGROUND_COLOR_HEADER);
                                excelWorksheet.Cells[rowIndex, 1, rowIndex, countColumn].Style.Font.Color.SetColor(ExcelConstants.COLOR_HEADER);
                                excelWorksheet.Cells[rowIndex, 1, rowIndex, countColumn].AutoFitColumns();

                                rowIndex = 2;
                            }

                            for (int i = 0; i < columns.Length; i++)
                            {
                                ExcelRange excelRange = excelWorksheet.Cells[rowIndex, columnIndex];

                                ExcelFill excelFill = excelRange.Style.Fill;

                                ExcelFont excelFont = excelRange.Style.Font;

                                excelFill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                                excelFill.BackgroundColor.SetColor(ExcelConstants.BACKGROUND_COLOR_COLUMN);

                                excelFont.Color.SetColor(ExcelConstants.COLOR_COLUMN);
                                excelFont.Name = ExcelConstants.FONT_FAMILY_COLUMN;
                                excelFont.Size = ExcelConstants.FONT_SIZE_COLUMN;
                                excelFont.Bold = ExcelConstants.FONT_WEIGHT_BOLD_COLUMN;

                                excelRange.Style.HorizontalAlignment = ExcelConstants.HORIZONTAL_ALIGNMENT_CENTER_COLUMN ? ExcelHorizontalAlignment.Center : ExcelHorizontalAlignment.Left;

                                excelRange.Value = columns[i];

                                excelRange.AutoFilter = true;

                                excelRange.AutoFitColumns();

                                columnIndex++;
                            }

                            if (ExcelConstants.FILTER_COLUMN)
                            {
                                excelWorksheet.Cells[rowIndex, 1, rowIndex, columns.Length].AutoFilter = true;
                            }

                            rowIndex++;

                            object[] typeDateTimes = new[] { typeof(DateTime), typeof(Nullable<DateTime>) };

                            object[] typeNumbers = new[] { typeof(int), typeof(Nullable<int>), typeof(long), typeof(Nullable<long>), typeof(decimal), typeof(Nullable<decimal>), typeof(decimal), typeof(Nullable<decimal>), typeof(double), typeof(Nullable<double>), typeof(float), typeof(Nullable<float>) };

                            for (int i = 0; i < list.Count; i++)
                            {
                                columnIndex = 1;

                                for (int j = 0; j < columns.Length; j++)
                                {
                                    ExcelRange excelRange = excelWorksheet.Cells[rowIndex, columnIndex];

                                    ExcelFont excelFont = excelRange.Style.Font;

                                    excelFont.Name = ExcelConstants.FONT_FAMILY_ROW;
                                    excelFont.Size = ExcelConstants.FONT_SIZE_ROW;

                                    excelRange.Style.HorizontalAlignment = ExcelConstants.HORIZONTAL_ALIGNMENT_CENTER_ROW ? ExcelHorizontalAlignment.Center : ExcelHorizontalAlignment.Left;

                                    row = list[i];

                                    PropertyInfo propertyInfo = (PropertyInfo)row.GetType().GetProperties().Where(p => p.GetCustomAttributes(true).FirstOrDefault(p => p.GetType() == typeof(ExcelColumnDisplayNameAttribute)) != null).ToArray().GetValue(j);

                                    if (typeDateTimes.Contains(propertyInfo.PropertyType))
                                    {
                                        try
                                        {
                                            excelRange.Value = Convert.ToDateTime(propertyInfo.GetValue(row, null).ToString()).ToString("dd/MM/yyyy HH:mm");
                                        }
                                        catch
                                        {
                                            try
                                            {
                                                excelRange.Value = propertyInfo.GetValue(row, null).ToString();
                                            }
                                            catch { }
                                        }
                                    }
                                    else if (typeNumbers.Contains(propertyInfo.PropertyType))
                                    {
                                        try
                                        {
                                            excelRange.Value = Convert.ToInt64(propertyInfo.GetValue(row, null));
                                        }
                                        catch
                                        {
                                            try
                                            {
                                                excelRange.Value = propertyInfo.GetValue(row, null);
                                            }
                                            catch { }
                                        }
                                    }
                                    else
                                    {
                                        excelRange.Value = propertyInfo.GetValue(row, null);
                                    }

                                    columnIndex++;
                                }

                                rowIndex++;
                            }

                            Byte[] bytes = excelPackage.GetAsByteArray();

                            string fileNameNew = fileName + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm") + "_" + Guid.NewGuid().ToString() + ".xls";

                            string folderPath = _hostingEnvironment.WebRootPath + "/" + filePath;

                            if (!Directory.Exists(folderPath))
                            {
                                Directory.CreateDirectory(folderPath);
                            }

                            string filePathNew = folderPath + "/" + fileNameNew;

                            System.IO.File.WriteAllBytes(filePathNew, bytes);

                            excelResponseViewModel.Status = ExcelResponseStatusConstants.SUCCESS;

                            excelResponseViewModel.Message = "Xuất excel thành công";

                            excelResponseViewModel.FileName = fileNameNew;

                            if (excelResponseTypeConstants == ExcelResponseTypeConstants.ROOTPATH)
                            {
                                excelResponseViewModel.Result = _httpContextAccessor.HttpContext.Request.Scheme + "://" + _httpContextAccessor.HttpContext.Request.Host.Value + "/" + filePath + "/" + fileNameNew;
                            }
                            else
                            {
                                excelResponseViewModel.Result = filePathNew;
                            }
                        }
                        else
                        {
                            excelResponseViewModel.Status = ExcelResponseStatusConstants.NOCOLUMN;

                            excelResponseViewModel.Message = "Không có cột nào để xuất excel";
                        }
                    }
                    else
                    {
                        excelResponseViewModel.Status = ExcelResponseStatusConstants.NOROW;

                        excelResponseViewModel.Message = "Không có dòng nào để xuất excel";
                    }
                }

                return excelResponseViewModel;
            }
            catch (Exception ex)
            {
                excelResponseViewModel.Status = ExcelResponseStatusConstants.FAILURE;

                excelResponseViewModel.Message = ex.Message;

                return excelResponseViewModel;
            }
        }
    }
}
