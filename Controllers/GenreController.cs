using KeyNest.Data.Services;
using KeyNest.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;

namespace KeyNest.Controllers
{
    public class GenreController : Controller
    {
        private readonly GenreService _genreService;

        public GenreController(GenreService genreService)
        {
            _genreService = genreService;
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Manage()
        {
            var genres = await _genreService.GetGenresWithItemsAsync();

            return View(genres);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            return View();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(Genre genre)
        {
            await _genreService.AddGenre(genre);

            return RedirectToAction("Manage", "Admin");
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete]
        public async Task<IActionResult> Delete(int genreId)
        {
            try
            {
                await _genreService.DeleteGenreAsync(genreId);
                return Json(new { success = true, message = "Genre deleted successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while deleting the genre." });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> ExportDataToExcel()
        {
            var genres = await _genreService.GetGenresWithItemsAsync();

            ExcelPackage.License.SetNonCommercialPersonal("Stas"); //This will also set the Author property to the name provided in the argument.
            using (var package = new OfficeOpenXml.ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Genres");

                // Заголовки
                worksheet.Cells[1, 1].Value = "ID";
                worksheet.Cells[1, 2].Value = "Name";
                worksheet.Cells[1, 3].Value = "Games";

                // Дані
                for (int i = 0; i < genres.Count; i++)
                {
                    var genre = genres[i];

                    worksheet.Column(i + 2).AutoFit();
                    worksheet.Cells[i + 2, 1].Value = genre.Id;
                    worksheet.Cells[i + 2, 2].Value = genre.Name;
                    worksheet.Cells[i + 2, 3].Value = genre.Items.Count;
                }


                var stream = new MemoryStream(package.GetAsByteArray());
                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Genres.xlsx");
            }

            //return items;
        }
    }
}