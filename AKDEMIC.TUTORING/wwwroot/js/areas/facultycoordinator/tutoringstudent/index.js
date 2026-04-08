var InitApp = function () {
    var datatable = {
        tutorTutoringStudents: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/coordinador-facultad/tutorados/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.termId = $("#termId").val();
                        data.careerId = $("#careerId").val();
                        data.searchValue = $("#search").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                rowCallback: function (row, data, index) {
                    if (data.disapproved) {
                        $(row).closest("tr").css("background-color", "#ffb8226e");
                    }
                    if (data.risk) {
                        $(row).closest("tr").css("background-color", "#f4516c9e");
                    }
                },
                columns: [
                    {
                        title: "Tutor",
                        data: "tutorFullName"
                    },
                    {
                        title: "Periodo",
                        data: "termName"
                    },
                    {
                        title: "Tutorado",
                        data: "studentFullName"
                    },
                    {
                        title: "Documento",
                        data: "document"
                    },
                    {
                        title: "Usuario",
                        data: "userName"
                    },
                    {
                        title: "Período de ingreso",
                        data: "admissionTerm"
                    },
                    {
                        title: "Escuela profesional",
                        data: "career"
                    },
                    {
                        title: "Ciclo",
                        data: "currentAcademicYear"
                    },
                    {
                        title: "Correo",
                        data: "email"
                    },
                    {
                        title: "Teléfono",
                        data: "phoneNumber"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        width: "250px",
                        render: function (data, type, row) {
                            var url = `/coordinador-facultad/tutorados/${row.studentId}/detalle?termId=${$("#termId").val()}`.proto().parseURL();

                            var html = "";
                            html += `<a href="${url}" class="btn btn-info btn-sm m-btn m-btn--icon btn-detail"><span><i class="la la-eye"></i><span>Ver Detalle</span></span></a> `;
                            return html;
                        }
                    }
                ],
            },
            reload: function () {
                if (this.object == null) {
                    this.object = $("#data-table").DataTable(this.options);
                } else {
                    this.object.ajax.reload();
                }

            },
        },
    };




    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.tutorTutoringStudents.reload();
            });
        }
    };
    var select = {
        init: function () {
            this.careers.init();
            this.terms.init();
        },
        careers: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: ("/api/carreras/v2/get").proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#careerId").select2({
                        data: result.items,
                    });
                });
            },
            events: function () {
                $("#careerId").on("change", function () {
                    datatable.tutorTutoringStudents.reload();
                });
            }
        },
        terms: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: "/api/periodos/get".proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#termId").select2({
                        data: result.items,
                    });

                    if (result.selected !== null) $("#termId").val(result.selected).trigger("change");
                });
            },
            events: function () {
                $("#termId").on("change", function () {
                    datatable.tutorTutoringStudents.reload();
                });
            }
        }
    };
    return {
        init: function () {
            search.init();
            select.init();
        }
    }
}();

$(function () {
    InitApp.init();
})