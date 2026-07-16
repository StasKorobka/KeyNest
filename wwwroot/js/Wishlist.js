$(document).ready(function () {
	$(".btn-delete-wishlist").click(function (e) {
		e.preventDefault();
		var $button = $(this);
		var wishlistItemId = $button.data("wishlist-item-id");
		var token = $("input[name='__RequestVerificationToken']").val();
		
		if (confirm("Are you sure you want to remove this item from your wishlist?")) {
			$button.prop("disabled", true);
			$.ajax({
				url: '/Wishlist/Delete',
				type: 'DELETE',
				data: { wishlistItemId: wishlistItemId },
				headers: {
					RequestVerificationToken: token
				},
				success: function (response) {
					updateWishlistCount();
					showToast('Item deleted from wishlist!', 'success');
					if (response.url) {
						window.location.href = response.url;
					} else {
						$button.closest(".card").remove();
						//alert("Item removed from wishlist successfully.");
						if ($(".card").length === 0) {
							$(".row").replaceWith("<p>Your wishlist is empty.</p>");
						}
					}
				},
				error: function (xhr) {
					alert("An error occurred: " + xhr.statusText);
					if (xhr.status === 401) {
						window.location.href = "/Identity/Account/Login";
					}
				},
				complete: function () {
					$button.prop("disabled", false);
				}
			});
		}
	});
	async function updateWishlistCount() {
		const countSpan = document.querySelector('.wishlist-item-count-span');

		if (!countSpan) return;

		try {
			const response = await fetch('/Wishlist/WishlistItemsCount');

			// Check if the response is a redirect (e.g., to the Login page)
			if (response.redirected) {
				console.log("User is not logged in. Redirecting...");
				window.location.href = response.url;
				return;
			}

			if (response.ok) {
				const data = await response.json();
				// Update the span with the count returned from your Json() result
				countSpan.textContent = data.count;
			} else {
				console.error('Server returned an error:', response.statusText);
			}
		} catch (error) {
			console.error('Fetch error:', error);
		}
	}
	$(".btn-add-to-wishlist").click(function (e) {
		e.preventDefault();
		var $button = $(this);
		var itemId = $button.data("wishlist-item-id");

		$.ajax({
			url: '/Wishlist/Add',
			type: 'POST',
			data: { itemId: itemId }, // send itemId as form data
			success: function (response) {
				$button.replaceWith(
					`<a href="/Wishlist/Index" class="btn btn-outline-secondary">
									<i class="bi bi-bookmark-fill"></i>
									On Wishlist
								</a>`
				);
				showToast('Item added to the wishlist!', 'success');
				//alert("SUCCESS! Item added to wishlist.");
			},
			error: function () {
				alert("An error occurred while adding the item to the wishlist.");
			}
		});
	});
});