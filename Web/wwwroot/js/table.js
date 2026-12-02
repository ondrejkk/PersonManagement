$(document).ready(function () {
    initPeopleTable();

    peopleTable.on("draw", function () {
        updateFilterIcons();
    });
});
// let peopleTable;
// function initPeopleTable() {
//     peopleTable = $("#depTable").DataTable({
//         processing: false,
//         serverSide: true,
//         paging: true,
//         pagingType: "simple_numbers",
//         searching: false,
//         info: true,
//         ordering: false,
//         responsive: true,
//         // scrollX: true,
//         // autoWidth: false

//         ajax: {
//             url: $("#depTable").data("url"),
//             type: 'POST',
//             dataType: 'json',
//             headers: {
//                 'RequestVerificationToken':
//                     $('input[name="__RequestVerificationToken"]').val()
//             },
//             //beforeSend: function () {
//             //    $("#tableLoader").show();
//             //},

//             //complete: function () {
//             //    $("#tableLoader").hide();
//             //},

//             error: function (xhr) {
//                 console.log("STATUS:", xhr.status);
//                 console.log("RESPONSE:", xhr.responseText);
//             },

//             data: function (d) {
//                 // d.sortColumnIndex = sortState.column;
//                 d.sortDir = sortState.dir;
//                 d.sortColumnName = d.columns[sortState.column].data;

//                 d.columnFilters = JSON.stringify(columnFilters);
//             }

//         },

//         columns: [
//             { data: "id" },
//             { data: "firstName" },
//             { data: "lastName" },
//             { data: "age" },
//             { data: "gender" },
//             { data: "dateOfBirth" },
//             { data: "address" },
//             { data: "documentId" },

//             {
//                 data: "id",
//                 orderable: false,
//                 searchable: false,
//                 render: function (data) {
//                     return `<button class="btn btn-secondary btn-sm edit-person" data-id="${data} ">Edit</button>`;
//                 }
//             },

//             {
//                 data: "id",
//                 orderable: false,
//                 searchable: false,
//                 render: function (data) {
//                     return `<a href="/Home/Detail/${data}" class="btn btn-secondary btn-sm">Detail</a>`;
//                 }
//             },
//         ],


//         language: {
//             url: "//cdn.datatables.net/plug-ins/1.13.6/i18n/cs.json",
//             //processing: "Načítám data...",
//             //loadingRecords: "Načítám data...",
//             lengthMenu: "Zobrazit _MENU_ položek na stránku",
//             info: "Celkem nalezeno _TOTAL_ záznamů"
//         },
//         lengthMenu: [
//             [10, 25, 50, 100, 200, 500],
//             ["10", "25", "50", "100", "200", "500"]
//         ],
//         initComplete: function () {
//             $('.dataTables_length select')
//                 .addClass('form-select form-select-sm non-empty-value')
//         }
//     });
// }


let peopleTable;

function initPeopleTable() {

    peopleTable = $("#depTable").DataTable({

        processing: false,
        serverSide: true,
        paging: true,
        pagingType: "simple_numbers",
        searching: false,
        info: true,
        ordering: false,
        responsive: true,

        ajax: async function (d, callback, settings) {

            const token = $('input[name="__RequestVerificationToken"]').val();

            // Připravíme data pro server
            const requestData = {
                ...d,
                sortDir: sortState.dir,
                sortColumnName: d.columns[sortState.column].data,
                columnFilters: JSON.stringify(columnFilters)
            };

            try {

                const response = await fetch($("#depTable").data("url"), {

                    method: 'POST',

                    headers: {
                        'Content-Type': 'application/json',
                        'Accept': 'application/json',
                        'RequestVerificationToken': token
                    },

                    body: JSON.stringify(requestData)

                });

                if (!response.ok) {
                    throw new Error(`HTTP error: ${response.status}`);
                }

                const result = await response.json();

                // Předáme data zpět DataTables
                callback(result);

            } catch (error) {

                console.error("Chyba při načítání dat:", error);

                // Vrátíme prázdný výsledek, aby DataTables nezůstala čekat
                callback({
                    draw: Number(d.draw) || 0,
                    recordsTotal: 0,
                    recordsFiltered: 0,
                    data: []
                });
            }
        },

        columns: [
            { data: "id" },
            { data: "firstName" },
            { data: "lastName" },
            { data: "age" },
            { data: "gender" },
            { data: "dateOfBirth" },
            { data: "address" },
            { data: "documentId" },

            {
                data: "id",
                orderable: false,
                searchable: false,
                render: function (data) {
                    return `<button class="btn btn-secondary btn-sm edit-person" data-id="${data}">Edit</button>`;
                }
            },

            {
                data: "id",
                orderable: false,
                searchable: false,
                render: function (data) {
                    return `<a href="/Home/Detail/${data}" class="btn btn-secondary btn-sm">Detail</a>`;
                }
            },
        ],

        language: {
            url: "//cdn.datatables.net/plug-ins/1.13.6/i18n/cs.json",
            lengthMenu: "Zobrazit _MENU_ položek na stránku",
            info: "Celkem nalezeno _TOTAL_ záznamů"
        },

        lengthMenu: [
            [10, 25, 50, 100, 200, 500],
            ["10", "25", "50", "100", "200", "500"]
        ],

        initComplete: function () {
            $('.dataTables_length select')
                .addClass('form-select form-select-sm non-empty-value');
        }
    });
}



document.addEventListener('click', async function (e) {

    // Kliknutí na Odstranit osobu
    if (e.target.closest('#deletePersonButton')) {

        document.getElementById('deletePersonButton')
            .classList.add('d-none');

        document.getElementById('deleteConfirmation')
            .classList.remove('d-none');

        return;
    }

    // Kliknutí na Ne
    if (e.target.closest('#cancelDeleteButton')) {

        document.getElementById('deleteConfirmation')
            .classList.add('d-none');

        document.getElementById('deletePersonButton')
            .classList.remove('d-none');

        return;
    }

    // Kliknutí na Ano, odstranit
    const confirmButton = e.target.closest('#confirmDeleteButton');

    if (!confirmButton)
        return;

    const form = document.getElementById('personForm');

    const id = form.querySelector('[name="Id"]').value;

    const token = form.querySelector(
        'input[name="__RequestVerificationToken"]'
    ).value;

    const errorElement = document.getElementById('deleteError');

    confirmButton.disabled = true;
    confirmButton.textContent = 'Odstraňuji...';

    try {

        const response = await fetch('/Home/DeletePerson', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/x-www-form-urlencoded'
            },
            body: new URLSearchParams({
                id: id,
                __RequestVerificationToken: token
            })
        });

        if (!response.ok)
            throw new Error('Nepodařilo se odstranit osobu.');

        const result = await response.json();

        if (!result.success)
            throw new Error('Odstranění osoby se nezdařilo.');

        // Zavření modálního okna
        const modalElement = document.getElementById('editModal');

        bootstrap.Modal.getInstance(modalElement)?.hide();

        // Obnovení seznamu osob
        window.location.reload();

    }
    catch (error) {

        errorElement.textContent = error.message;

        confirmButton.disabled = false;
        confirmButton.textContent = 'Ano, odstranit';

    }

});