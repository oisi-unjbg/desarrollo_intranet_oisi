var index = function () {
    var currentType = $("#degree").val();
    var currentUserId = null; 

    var datatable = {
        report: {
            object: null,
            options: {
                ajax: {
                    url: `/reportes/grados-academicos/get-datatable`,
                    type : "GET",
                    data: function (data) {
                        data.type = currentType;
                        data.searchValue = $("#search").val();
                    }
                },
                columns: [
                    {
                        title : "Usuario",
                        data : "userName"
                    },
                    {
                        title: "Nombre Completo",
                        data : "fullName"
                    },
                    {
                        title: "Cantidad",
                        data : "quantity"
                    },
                    {
                        title: "Opciones",
                        data : null,
                        render: function (row) {
                            return `<button data-id="${row.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-detail" title="Detalles de Grados"><i class="la la-eye"></i></button>`;
                        }
                    }
                ]
            },
            reload: function () {
                datatable.report.object.ajax.reload();
            },
            events: {
                onEdit: function () {
                    $("#data-table").on("click", ".btn-detail", function () {
                        var userId = $(this).data("id");
                        modal.details.show(userId);
                    });
                },
                init: function () {
                    this.onEdit();
                }
            },
            init: function () {
                datatable.report.object = $("#data-table").DataTable(datatable.report.options);
                this.events.init();
            }
        },
        details: {
            object: null,
            options: {
                ajax: {
                    url: `/reportes/grados-academicos/detalles/datatable`,
                    type: "GET",
                    data: function (data) {
                        data.type = currentType;
                        data.userId = currentUserId;
                    }
                },
                columns: [
                    {
                        title: "Especialidad",
                        data: "specialty"
                    },
                    {
                        title: "Institución",
                        data: "institution"
                    },
                    {
                        title: "Fec. Expedición",
                        data: "expeditionFormattedDate"
                    },
                    {
                        title: "Doc. Estudios",
                        data: null,
                        render: function (row) {
                            return `<a target='_blank' href="/documentos/${row.studyDocument}" class="btn btn-info btn-sm m-btn m-btn--icon" title="Documento"><i class="la la-download"></i></a>`;
                        }
                    }
                ]
            },
            reload: function () {
                datatable.details.object.ajax.reload();
            },
            init: function () {
                datatable.details.object = $("#detail_user").DataTable(datatable.details.options);
            }
        },
        init: function () {
            datatable.report.init();
            datatable.details.init();
        }
    }

    var modal = {
        details: {
            object: $("#modal_detail"),
            show: function (userId) {
                var title = "";
                switch (currentType) {
                    case "1":
                        title = "Detalles de Maestrias del usuario";
                        break;

                    case "2":
                        title = "Detalles de Doctorados del usuario";
                        break;
                }
                currentUserId = userId;
                modal.details.object.find(".modal-title").text(title);
                datatable.details.reload();
                modal.details.object.modal("show");
            }
        }
    }

    var select = {
        grade: {
            load: function () {
                $("#degree").select2();
            },
            onChange: function () {
                $("#degree").on("change", function () {
                    currentType = $(this).val();
                    datatable.report.reload();
                })
            },
            init: function () {
                this.load();
                this.onChange();
            }
        },
        init: function () {
            this.grade.init();
        }
    }

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.report.reload();
            })
        },
        init: function () {
            this.onSearch();
        }
    }

    return {
        init: function () {
            datatable.init();
            select.init();
            events.init();
        }
    }
}();

$(() => {
    index.init();
})

