var TutoringStudent = function () {

    var studentsDatatable = null;

    var options = {
        responsive: true,
        processing: true,
        serverSide: true,
        order: [[1, 'asc']],
        ajax: {
            url: "/admin/tutorados/get".proto().parseURL(),
            data: function (d) {
                delete d.columns;
                d.term = $("#select_term").val();
                d.careerId = $("#career-filter").val();
                d.search = $("#search").val().toUpperCase();
            }
        },
        rowCallback: function (row, data, index) {
            //if (data.regular) {
            //    //$(row).closest("tr").addClass("m-table__row--warning");
            //    $(row).closest("tr").css("background-color", "#f4f3f8");
            //}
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
                    if (row.picture)
                        tmp += `<img src="${"/imagenes/" + row.picture}" width="50px" />`;
                    else
                        tmp += `<img src="/images/demo/user.png" width="50px" />`;
                    return tmp;
                }
            },
            { title: "Nombre completo", data: "name" },
            { title: "Documento", data: "document" },
            { title: "Usuario", data: "username" },
            { title: "Período de ingreso", data: "admissionTerm" },
            { title: "Escuela profesional", data: "career" },
            { title: "Ciclo", data: "academicYear" },
            {
                title: "Tutor",
                data: "tutor",
                orderable: false,
            },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var url = `/admin/tutorados/${row.studentId}/detalle?termId=${$("#select_term").val()}`.proto().parseURL();
                    var html = "";
                    html += `<a href="${url}" class="btn btn-info btn-sm m-btn m-btn--icon btn-detail"><span><i class="la la-eye"></i><span>Ver Detalle</span></span></a> `;
                    return html;
                }
            }
        ]
    };

    var datatable = {
        init: function () {
            if (studentsDatatable === null) {
                studentsDatatable = $(".students-datatable").DataTable(options);
            }
            else {
                studentsDatatable.ajax.reload();
            }
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.init();
            });
        }
    };

    var select2 = {
        init: function () {
            this.term.init();
            this.careers.init();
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
        },
        careers: {
            init: function () {
                $.ajax({
                    url: "/api/carreras/get".proto().parseURL()
                }).done(function (result) {
                    $(".select2-careers").select2({
                        data: result.items
                    });
                    $("#career-filter").on("change", function () {
                        datatable.init();
                    });
                });
            }
        }
    }


    return {
        init: function () {
            search.init();
            select2.init();
        }
    }
}();

$(function () {
    TutoringStudent.init();
});