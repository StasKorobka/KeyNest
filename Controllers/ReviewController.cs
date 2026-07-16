using KeyNest.Areas.Identity.Data;
using KeyNest.Data.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using System.Globalization;

namespace KeyNest.Controllers
{
    public class ReviewController : Controller
    {
        private readonly ReviewService _reviewService;
        private readonly UserManager<User> _userManager;

        public ReviewController(ReviewService reviewService,
            UserManager<User> userManager)
        {
            _reviewService = reviewService;

            _userManager = userManager;
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Manage()
        {
            var reviews = await _reviewService.GetAllReviewsAsync();

            return View(reviews);
        }

        [Authorize]
        [HttpDelete]
        public async Task<IActionResult> Delete(int reviewId)
        {
            try
            {
                var userId = _userManager.GetUserId(User);
                var success = await _reviewService.DeleteReview(reviewId, userId);
                if (success)
                {
                    return Json(new { success = true, message = "Review deleted successfully." });
                }
                else
                {
                    return Json(new { success = false, message = "Review not found or you are not authorized to delete it." });
                }
            }
            catch (Exception ex)
            {
                // Log the exception if needed
                return Json(new { success = false, message = "An error occurred while deleting the review." });
            }
        }

        [Authorize]
        public async Task<IActionResult> Edit(int reviewId, int itemId, int rating, string? comment)
        {
            string userId = _userManager.GetUserId(User);

            if (!ModelState.IsValid)
            {
                var review = await _reviewService.GetReviewByIdAsync(reviewId, userId);
                if (review == null)
                {
                    return NotFound();
                }
                return View(review);
            }

            var updatedReview = await _reviewService.EditReviewAsync(reviewId, userId, rating, comment);
            if (updatedReview == null)
            {
                ModelState.AddModelError("", "Invalid rating, review not found, or you are not authorized to edit this review.");
                var review = await _reviewService.GetReviewByIdAsync(reviewId, userId);
                if (review == null)
                {
                    return NotFound();
                }
                return View(review);
            }

            TempData["SuccessMessage"] = "Your review has been updated!";
            return RedirectToAction("ViewItem", "Item", new { itemId });
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Add(int itemId, int rating, string? comment)
        {
            try
            {
                var userId = _userManager.GetUserId(User);
                var success = await _reviewService.AddReviewAsync(userId, itemId, rating, comment);
                if (success)
                {
                    TempData["SuccessMessage"] = "Your review has been added successfully!";
                    return Json(new { success = true, message = "Review submitted successfully." });
                }
                else
                {
                    return Json(new { success = false, message = "Invalid rating or review not found." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Failed to submit review." });
            }
        }
        
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ExportDataToExcel()
        {
            var reviews = await _reviewService.GetAllReviewsAsync();

            ExcelPackage.License.SetNonCommercialPersonal("Stas"); //This will also set the Author property to the name provided in the argument.
            using (var package = new OfficeOpenXml.ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Reviews");

                // Headers
                worksheet.Cells[1, 1].Value = "ID";
                worksheet.Cells[1, 2].Value = "Item name";
                worksheet.Cells[1, 3].Value = "User email";
                worksheet.Cells[1, 4].Value = "Rating";
                worksheet.Cells[1, 5].Value = "Comment";
                worksheet.Cells[1, 6].Value = "Creation Date";
                // Data
                for (int i = 0; i < reviews.Count; i++)
                {
                    var review = reviews[i];
                    //string genres = string.Join(", ", review.Genres.Select(g => g.Name));
                    worksheet.Column(i + 2).AutoFit();
                    worksheet.Cells[i + 2, 1].Value = review.Id;
                    worksheet.Cells[i + 2, 2].Value = review.Item.Name;
                    worksheet.Cells[i + 2, 3].Value = review.UserEmail;
                    worksheet.Cells[i + 2, 4].Value = Convert.ToInt32(review.Rating);
                    worksheet.Cells[i + 2, 5].Value = review.Comment;
                    worksheet.Cells[i + 2, 6].Value = review.CreatingDate.ToString("f", CultureInfo.InvariantCulture);
                }


                var stream = new MemoryStream(package.GetAsByteArray());
                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Reviews.xlsx");
            }

            //return reviews;
        }
    }
}