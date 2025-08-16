// wwwroot/js/site.js
document.addEventListener("DOMContentLoaded", function () {
  // Enable tooltips everywhere
  const tooltipTriggerList = [].slice.call(
    document.querySelectorAll('[data-bs-toggle="tooltip"]')
  );
  tooltipTriggerList.map(function (tooltipTriggerEl) {
    return new bootstrap.Tooltip(tooltipTriggerEl);
  });

  // Enable popovers
  const popoverTriggerList = [].slice.call(
    document.querySelectorAll('[data-bs-toggle="popover"]')
  );
  popoverTriggerList.map(function (popoverTriggerEl) {
    return new bootstrap.Popover(popoverTriggerEl);
  });

  // Auto-hide alerts after 5 seconds
  setTimeout(function () {
    const alertList = document.querySelectorAll(".alert:not(.alert-permanent)");
    alertList.forEach(function (alert) {
      const bsAlert = new bootstrap.Alert(alert);
      bsAlert.close();
    });
  }, 5000);

  // Add active class to current nav item
  const currentLocation = window.location.pathname;
  const navLinks = document.querySelectorAll(".navbar-nav .nav-link");
  navLinks.forEach(function (link) {
    const navUrl = link.getAttribute("href");
    if (navUrl && currentLocation.includes(navUrl) && navUrl !== "/") {
      link.classList.add("active");
    } else if (currentLocation === "/" && navUrl === "/") {
      link.classList.add("active");
    }
  });

  // Form validation enhancement
  const forms = document.querySelectorAll(".needs-validation");
  Array.from(forms).forEach(function (form) {
    form.addEventListener(
      "submit",
      function (event) {
        if (!form.checkValidity()) {
          event.preventDefault();
          event.stopPropagation();
        }
        form.classList.add("was-validated");
      },
      false
    );
  });

  // Date range validation
  const startDateInput = document.getElementById("StartDate");
  const endDateInput = document.getElementById("EndDate");

  if (startDateInput && endDateInput) {
    startDateInput.addEventListener("change", function () {
      endDateInput.min = startDateInput.value;
      if (
        endDateInput.value &&
        new Date(endDateInput.value) < new Date(startDateInput.value)
      ) {
        endDateInput.value = startDateInput.value;
      }
    });

    endDateInput.addEventListener("change", function () {
      startDateInput.max = endDateInput.value;
      if (
        startDateInput.value &&
        new Date(startDateInput.value) > new Date(endDateInput.value)
      ) {
        startDateInput.value = endDateInput.value;
      }
    });
  }

  // Table row selection
  const selectableRows = document.querySelectorAll(
    ".table-selectable tbody tr"
  );
  selectableRows.forEach(function (row) {
    row.addEventListener("click", function () {
      selectableRows.forEach((r) => r.classList.remove("table-active"));
      this.classList.add("table-active");
    });
  });

  // Confirm delete dialogs
  const deleteButtons = document.querySelectorAll(".btn-delete-confirm");
  deleteButtons.forEach(function (button) {
    button.addEventListener("click", function (e) {
      if (
        !confirm(
          "Are you sure you want to delete this item? This action cannot be undone."
        )
      ) {
        e.preventDefault();
      }
    });
  });
});

// Function to preview image before upload
function previewImage(input, previewElement) {
  if (input.files && input.files[0]) {
    const reader = new FileReader();
    reader.onload = function (e) {
      document.getElementById(previewElement).src = e.target.result;
      document.getElementById(previewElement).style.display = "block";
    };
    reader.readAsDataURL(input.files[0]);
  }
}

// Function to add items to rental dynamically
function addItemToTable(bookId, bookTitle, price, quantity) {
  const tableBody = document
    .getElementById("rentalItemsTable")
    .getElementsByTagName("tbody")[0];
  const newRow = tableBody.insertRow();

  const cell1 = newRow.insertCell(0);
  const cell2 = newRow.insertCell(1);
  const cell3 = newRow.insertCell(2);
  const cell4 = newRow.insertCell(3);

  cell1.innerHTML = bookTitle;
  cell2.innerHTML = quantity;
  cell3.innerHTML = price;
  cell4.innerHTML = price * quantity;

  // Add hidden input fields to store the data
  const hiddenBookId = document.createElement("input");
  hiddenBookId.type = "hidden";
  hiddenBookId.name =
    "RentalDetails[" + tableBody.rows.length + "].ComicBookId";
  hiddenBookId.value = bookId;

  const hiddenQuantity = document.createElement("input");
  hiddenQuantity.type = "hidden";
  hiddenQuantity.name = "RentalDetails[" + tableBody.rows.length + "].Quantity";
  hiddenQuantity.value = quantity;

  cell1.appendChild(hiddenBookId);
  cell2.appendChild(hiddenQuantity);

  // Calculate total
  updateRentalTotal();
}

// Update rental total
function updateRentalTotal() {
  const tableBody = document
    .getElementById("rentalItemsTable")
    .getElementsByTagName("tbody")[0];
  let total = 0;

  for (let i = 0; i < tableBody.rows.length; i++) {
    const row = tableBody.rows[i];
    const price = parseFloat(row.cells[2].innerText);
    const quantity = parseInt(row.cells[1].innerText);
    total += price * quantity;
  }

  document.getElementById("rentalTotal").innerText = total.toFixed(2);
}
