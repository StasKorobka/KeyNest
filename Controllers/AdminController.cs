using KeyNest.Data.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;

namespace KeyNest.Controllers
{
    public class AdminController : Controller
    {
        private readonly UserService _userService;

        public AdminController(UserService userService)
        {
            _userService = userService;
        }

        public IActionResult Manage()
        {
            return View();
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ManageUsers()
        {
            var users = await _userService.GetAllUsersAsync();

            return View(users);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ExportDataToExcel()
        {
            var users = await _userService.GetAllUsersAsync();

            ExcelPackage.License.SetNonCommercialPersonal("Stas"); //This will also set the Author property to the name provided in the argument.
            using (var package = new OfficeOpenXml.ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Users");

                // Headers
                worksheet.Cells[1, 1].Value = "ID";
                worksheet.Cells[1, 2].Value = "User email";
                worksheet.Cells[1, 3].Value = "User name";
                worksheet.Cells[1, 4].Value = "Phone number";
                worksheet.Cells[1, 5].Value = "Two factor enabled";
                // Data
                for (int i = 0; i < users.Count; i++)
                {
                    var user = users[i];
                    //string genres = string.Join(", ", user.Genres.Select(g => n g.Name));
                    worksheet.Column(i + 2).AutoFit();
                    worksheet.Cells[i + 2, 1].Value = user.Id;
                    worksheet.Cells[i + 2, 2].Value = user.Email;
                    worksheet.Cells[i + 2, 3].Value = user.UserName;
                    worksheet.Cells[i + 2, 4].Value = user.PhoneNumber;
                    worksheet.Cells[i + 2, 5].Value = user.TwoFactorEnabled;
                }


                var stream = new MemoryStream(package.GetAsByteArray());
                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Users.xlsx");
            }

            //return users;
        }
    }
}