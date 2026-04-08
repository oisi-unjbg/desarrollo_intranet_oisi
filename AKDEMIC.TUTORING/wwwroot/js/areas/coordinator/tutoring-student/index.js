var TutoringStudent = function () {

    var studentsDatatable = null;
    var today = new Date();
    var dd = String(today.getDate()).padStart(2, '0');
    var mm = String(today.getMonth() + 1).padStart(2, '0'); //January is 0!
    var yyyy = today.getFullYear();
    today = mm + '/' + dd + '/' + yyyy;
    var options = {
        dom: 'Bfrtip',
        buttons: [
            {
                extend: "csv",
                exportOptions: {
                    columns: [1, 2, 3, 4, 5, 6, 7 ,8 ,9]
                },
                className: "btn m-btn m-btn--icon",
                text: "<i class='la la-quote-right'></i><span>CSV</span>",
                titleAttr: "CSV"
            },
            {
                extend: "excel",
                exportOptions: {
                    columns: [1, 2, 3, 4, 5, 6, 7, 8, 9]
                },
                className: "btn m-btn m-btn--icon",
                text: "<i class='la la-file-excel-o'></i><span>Excel</span>",
                titleAttr: "Excel",
                messageTop: function () {
                    return `Escuela: ${$("#careerName").val()} Semestre: ${$("#termName").val()}, Fecha: ${today}`;
                },
            }
        ],
        responsive: true,
        processing: true,
        serverSide: true,
        bFilter: false,
        order: [1, 'asc'],
        ajax: {
            url: "/coordinador/tutorados/get".proto().parseURL(),
            data: function (d) {
                delete d.columns;
                d.search = $("#search").val().toUpperCase();
                d.term = $("#select_term").val();

                printPdf.careerStats.init($("#select_term").val());
            }
        },
        rowCallback: function (row, data, index) {
            if (data.disapproved) {
                //$(row).closest("tr").addClass("m-table__row--warning");
                $(row).closest("tr").css("background-color", "#ffb8226e");
            }
            if (data.risk) {
                //$(row).closest("tr").addClass("m-table__row--danger");
                $(row).closest("tr").css("background-color", "#f4516c9e");
            }
        },
        columns: [
            {
                title: "Foto",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    if (row.studentPicture)
                        tmp += `<img src="${"/imagenes/" + row.studentPicture}" width="50px" />`;
                    else
                        tmp += `<img src="/images/demo/user.png" width="50px" />`;
                    return tmp;
                }
            },
            { title: "Tutor", data: "tutor" },
            { title: "Tutorado", data: "fullName" },
            { title: "DNI", data: "dni" },
            { title: "Usuario", data: "userName" },
            { title: "Escuela Profesional", data: "studentCareer" },
            { title: "Ciclo", data: "currentAcademicYear" },
            { title: "Período de Ingreso", data: "admissionTerm" },
            { title: "Correo", data: "email" },
            { title: "Teléfono", data: "phoneNumber" },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    tmp += `<button data-id="${row.studentId}" data-termid="${$("#select_term").val()}" class="btn btn-info btn-sm m-btn m-btn--icon btn-detail">`;
                    tmp += `<span><i class="la la-eye"></i><span>Ver Detalle</span></span></button> `;
                    return tmp;
                }
            }
        ]
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.init();
            });
        }
    };

    var datatable = {
        init: function () {
            if (studentsDatatable === null) {
                studentsDatatable = $(".students-datatable").DataTable(options);
                this.initEvents();
            }
            else {
                studentsDatatable.ajax.reload();
            }
        },
        initEvents: function () {
            studentsDatatable.on("click", ".btn-detail", function () {
                var id = $(this).data("id");
                var termid = $(this).data("termid");
                location.href = `/coordinador/tutorados/${id}/detalle?termId=${termid}`.proto().parseURL();
            });
        }
    };

    var select2 = {
        init: function () {
            this.term.init();
        },
        term: {
            init: function () {
                $.ajax({
                    url: "/api/periodos/get".proto().parseURL()
                }).done(function (result) {
                    $("#select_term").select2({
                        data: result.items
                    });
                    if (result.selected !== null) $("#select_term").val(result.selected).trigger("change.select2");
                    $("#select_term").on("change", function () {
                        datatable.init();
                    }).trigger("change");
                });
            }
        }
    }
    var printPdf = {
        careerStats: {
            init: function (termId) {
                $("#pdf-student").attr('href', `/coordinador/tutorados/pdf-student/${termId}`);
            }
        }
    }

    return {
        init: function () {
            select2.init();
            search.init();
        }
    }
}();

$(function () {
    TutoringStudent.init();
});