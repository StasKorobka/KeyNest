$(document).ready(function () {
	$(".btn-add-to-cart").click(function (e) {
		e.preventDefault(); // prevent default button behavior

		var itemId = $(this).data("id");

		$.ajax({
			url: '/Item/Buy',
			type: 'POST',
			data: { itemId: itemId }, // send itemId as form data
			success: function (response) {
				showToast('Item added to the cart!', 'success');
			},
			error: function () {
				alert("You need to be registered and logged in to add items to the cart.");
			}
		});
	});
});