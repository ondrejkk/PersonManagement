$(document).ready(function () {
    $('[data-toggle="toggle"]').click(function () {
        $(this).parents().next(".tbl-accordion-body").toggle();
    });
});

$('.accordian-body').on('show.bs.collapse', function () {
    $(this).closest("table")
        .find(".collapse.in")
        .not(this)
        .collapse('toggle')
})


$(document).on('shown.bs.modal', '.modal', function () {

    const modal = $(this);
    const dialog = modal.find('.modal-dialog');

    // Potvrzovací modal není nikdy přesouvatelný
    if (modal.is('#confirmDeleteModal')) {
        if (dialog.hasClass('ui-draggable')) {
            dialog.draggable('destroy');
        }

        // Zablokujeme přesouvání editačního modalu
        $('#editModal .modal-dialog').draggable('disable');

        return;
    }

    // Ostatní modaly jsou přesouvatelné
    if (!dialog.hasClass('ui-draggable')) {
        dialog.draggable({
            handle: ".modal-header",
            drag: function (event, ui) {
                if (ui.position.top < -28) {
                    ui.position.top = -28;
                }
            }
        });
    }
});


// Po zavření potvrzovacího okna opět povolíme přesouvání editačního modalu
$(document).on('hidden.bs.modal', '#confirmDeleteModal', function () {
    $('#editModal .modal-dialog').draggable('enable');
});


if ($.validator) {
    $.validator.setDefaults({
        focusInvalid: false
    });
}


function calculateAge() {
    const day = parseInt(document.getElementById("Den")?.value);
    const month = parseInt(document.getElementById("monthValue")?.value);
    const year = parseInt(document.getElementById("Rok")?.value);

    if (!day || !month || !year) return;

    const today = new Date();
    const birthDate = new Date(year, month - 1, day);

    let age = today.getFullYear() - birthDate.getFullYear();

    const m = today.getMonth() - birthDate.getMonth();
    if (m < 0 || (m === 0 && today.getDate() < birthDate.getDate())) {
        age--;
    }

    document.getElementById("Vek").value = age;
}


$(document).on("click", ".edit-person", function () {
    var id = $(this).data("id");

    $.get("/Home/EditPerson", { id: id }, function (html) {


        $("#editModalContent").html(html);

        const root = document.getElementById("editModalContent");

        initFormControls(root);

        window.initAddressAutocomplete();

        var myModal = new bootstrap.Modal(document.getElementById("editModal"));
        myModal.show();
    });
});



window.initAddressAutocomplete = function () {

    const input = document.getElementById("addressInput");
    const suggestions = document.getElementById("suggestions");

    if (!input || input.dataset.init === "1") return;
    input.dataset.init = "1";

    let timeout;
    let dataCache = [];
    let activeIndex = -1;

    function renderSuggestions(data) {

        suggestions.innerHTML = "";
        activeIndex = -1;

        data.forEach((item, index) => {

            const li = document.createElement("li");
            li.textContent = item.description;

            li.addEventListener("click", () => {
                selectItem(index);
            });

            suggestions.appendChild(li);
        });
    }


    async function selectItem(index) {
        const item = dataCache[index];

        if (!item) return;

        try {
            input.value = item.description;

            document.getElementById("hiddenStreet").value = item.street || "";
            document.getElementById("hiddenCity").value = item.city || "";
            document.getElementById("hiddenPostalCode").value = item.postalCode || "";
            document.getElementById("hiddenCountry").value = item.country || "";
            document.getElementById("hiddenName").value = item.name || "";

            // document.getElementById("hiddenLatitude").value = item.latitude || "";
            // document.getElementById("hiddenLongitude").value = item.longitude || "";

            document.getElementById("hiddenLatitude").value =
                item.latitude != null ? item.latitude.toString().replace(".", ",") : "";

            document.getElementById("hiddenLongitude").value =
                item.longitude != null ? item.longitude.toString().replace(".", ",") : "";

            // 3. Vyčistíme našeptávač
            suggestions.innerHTML = "";
            dataCache = [];
            activeIndex = -1;

        } catch (err) {
            console.error(err);
        }
    }



    input.addEventListener("input", () => {

        document.getElementById("hiddenStreet").value = "";
        document.getElementById("hiddenCity").value = "";
        document.getElementById("hiddenPostalCode").value = "";
        document.getElementById("hiddenCountry").value = "";
        document.getElementById("hiddenLatitude").value = "";
        document.getElementById("hiddenLongitude").value = "";
        document.getElementById("hiddenName").value = "";

        clearTimeout(timeout);

        timeout = setTimeout(async () => {

            const query = input.value.trim();

            if (query.length < 3) {
                suggestions.innerHTML = "";
                dataCache = [];
                activeIndex = -1;
                return;
            }

            const response = await fetch(`/Home/SearchAddress?query=${encodeURIComponent(query)}`);
            if (!response.ok) return;

            dataCache = await response.json();
            renderSuggestions(dataCache);

        }, 400);
    });

    input.addEventListener("keydown", (e) => {
        const items = suggestions.querySelectorAll("li");

        if (!items.length) return;

        if (e.key === "ArrowDown") {

            e.preventDefault();

            activeIndex++;

            if (activeIndex >= items.length)
                activeIndex = 0;

            updateActive(items);
        }

        if (e.key === "ArrowUp") {

            e.preventDefault();

            activeIndex--;

            if (activeIndex < 0)
                activeIndex = items.length - 1;

            updateActive(items);
        }

        if (e.key === "Enter") {

            if (activeIndex >= 0) {
                e.preventDefault();
                selectItem(activeIndex);
            }
        }
    });

    function updateActive(items) {

        items.forEach((item, i) => {

            item.classList.toggle("active", i === activeIndex);
        });
    }
};



let sortState = {
    column: 0,
    dir: "asc"
};
let columnFilters = {};
let isDefaultSort = true;

$(document).on("click", ".dt-title, .dt-sort-icons", function () {

    const th = $(this).closest("th");
    const thIndex = th.index();

    $(".dt-sort-icons")
        .removeClass("asc desc");

    // nový sloupec
    if (sortState.column !== thIndex) {

        sortState.column = thIndex;
        sortState.dir = "asc";

        isDefaultSort = false;
    }
    else {

        if (sortState.dir === "asc") {

            sortState.dir = "desc";
            isDefaultSort = false;
        }
        else {

            // návrat na default
            sortState.column = 0;
            sortState.dir = "asc";

            isDefaultSort = true;
        }
    }

    // ikonky jen pokud není default
    if (!isDefaultSort) {

        th.find(".dt-sort-icons")
            .addClass(sortState.dir);
    }

    peopleTable.ajax.reload(null, false);
});




$(document).on("click", ".dt-filter-btn", function (e) {
    e.stopPropagation();

    const th = $(this).closest("th")[0];
    const colIndex = $(th).index();

    const dropdown = $("#columnFilterDropdown");

    const filterWidths = {
        4: 100,
        6: 200
    };

    dropdown.css("width", (filterWidths[colIndex] || 130) + "px");
    const dropdownWidth = dropdown.outerWidth();

    const thRect = th.getBoundingClientRect();

    const thStyle = window.getComputedStyle(th);
    const paddingLeft = parseFloat(thStyle.paddingLeft) || 0;
    const paddingRight = parseFloat(thStyle.paddingRight) || 0;

    const leftAlignedColumns = [0, 1, 2, 3, 4];

    let left;

    if (leftAlignedColumns.includes(colIndex)) {
        left = thRect.left + paddingLeft;
    } else {
        left = thRect.right - paddingRight - dropdownWidth;
    }

    const top = thRect.bottom + 4;

    activeFilterColumn = colIndex;

    dropdown.css({
        position: "fixed",
        top: top,
        left: left,
        display: "block"
    });

    // reset všech inputů
    $("#textFilter, #numberFilter, #dateFilter").hide();

    $("#genderFilterOptions").hide();

    const value = columnFilters[colIndex] || "";

    const idColumnIndex = 0;
    const ageColumnIndex = 3;
    const genderColumnIndex = 4;
    const dobColumnIndex = 5;
    const documentIdColumnIndex = 7;

    // DATE
    if (colIndex === dobColumnIndex) {

        $("#dateFilter")
            .val(value)
            .show()
            .focus();

    }
    // GENDER
    else if (colIndex === genderColumnIndex) {

        $("#genderFilterOptions").show();
        updateGenderChecks();

    }
    // NUMBER
    else if (
        colIndex === ageColumnIndex ||
        colIndex === idColumnIndex ||
        colIndex === documentIdColumnIndex
    ) {

        $("#numberFilter")
            .val(value)
            .show()
            .focus();

    }
    // TEXT
    else {

        $("#textFilter")
            .val(value)
            .show()
            .focus();
    }
});


$(document).on("click", function (e) {

    const dropdown = $("#columnFilterDropdown");

    if ($(e.target).closest("#columnFilterDropdown").length) {
        return;
    }

    dropdown.hide();
});



$(document).on("click", ".dt-option", function () {

    const value = $(this).data("value");
    const col = activeFilterColumn;

    if (!columnFilters[col]) {
        columnFilters[col] = [];
    }

    const arr = columnFilters[col];

    const index = arr.indexOf(value);

    if (index > -1) {
        arr.splice(index, 1);
    } else {
        arr.push(value);
    }

    updateGenderChecks();
    peopleTable.page('first');
    peopleTable.ajax.reload(null, false);
});


function updateGenderChecks() {

    const col = activeFilterColumn;
    const selected = columnFilters[col] || [];

    $("#genderFilterOptions .dt-option").each(function () {

        const val = $(this).data("value");

        const isActive = selected.includes(val);

        $(this).find(".dt-check")
            .text(isActive ? "✔" : "");

        $(this).toggleClass("active", isActive);
    });

    const th = $("#depTable thead th").eq(col);

    const hasFilter = selected.length > 0;
}

function applyFilter(value) {

    if (value && value.length > 0) {
        columnFilters[activeFilterColumn] = [value];
    } else {
        delete columnFilters[activeFilterColumn];
    }

    updateFilterIcons();

    peopleTable.page('first');
    peopleTable.ajax.reload(null, false);

    $("#columnFilterDropdown").hide();
}



$("#textFilter, #numberFilter").on("keyup", function (e) {

    if (e.key !== "Enter") return;

    const value = $(this).val().trim();

    applyFilter(value);
});


$("#dateFilter").on("keydown", function (e) {

    if (e.key === "Enter") {
        e.preventDefault();
        applyFilter($(this).val());
    }
});

const MIN_DATE = new Date(1910, 0, 1);
const MAX_DATE = new Date();

function isValidDate(value) {
    if (!value) return false;

    // musí být přesný formát
    if (!/^\d{4}-\d{2}-\d{2}$/.test(value)) return false;

    const date = new Date(value);

    if (isNaN(date.getTime())) return false;

    // ochrana proti JS korekcím (např. 2024-02-31)
    if (date.toISOString().slice(0, 10) !== value) return false;

    // rozsah
    if (date < MIN_DATE) return false;
    if (date > MAX_DATE) return false;

    return true;
}



$("#dateFilter").on("blur", function () {

    const value = $(this).val();

    if (!value) {
        delete columnFilters[activeFilterColumn];

        updateFilterIcons();

        peopleTable.page('first');
        peopleTable.ajax.reload(null, false);

        return;
    }

    if (isValidDate(value)) {
        columnFilters[activeFilterColumn] = [value];

        updateFilterIcons();

        peopleTable.page('first');
        peopleTable.ajax.reload(null, false);
    }
});

function updateFilterIcons() {

    $(".dt-filter-btn").each(function () {

        const th = $(this).closest("th");
        const index = th.index();

        const value = columnFilters[index];

        if (value && value.length > 0) {
            $(this).addClass("active-filter");
        } else {
            $(this).removeClass("active-filter");
        }
    });
}



