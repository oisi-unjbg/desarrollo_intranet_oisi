var TutoringProblem = function () {

    var problemsDatatable = null;
    var filesDatatable = null;
    var createForm = null;
    var editForm = null;
    var createFileForm = null;
    var editFileForm = null;

    var options = {
        responsive: true,
        processing: true,
        serverSide: true,
        ajax: {
            url: "/tutorado/materiales-apoyo/get".proto().parseURL(),
            data: function (d) {
                d.category = $("#category-filter").val();
            }
        },
        columns: [
            { title: "Código", data: "code" },
            {
                title: "Categoría",
                data: null,
                render: function (data, type, row) {
                    return row.category;
                }
            },
            { title: "Descripción", data: "description" },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    tmp += `<button data-id="${row.id}" class="btn btn-brand btn-sm m-btn m-btn--icon btn-files">`;
                    tmp += `<span><i class="la la-file"></i><span>Archivos</span></span></button>`;
                    return tmp;
                }
            }
        ]
    };

    var options2 = {
        responsive: true,
        processing: true,
        serverSide: true,
        info: false,
        ajax: {
            url: "",
            dataSrc: ""
        },
        columns: [
            { title: "Nombre", data: "name" },
            {
                title: "Tipo",
                data: "isUrl",
                render: function (data) {
                    return data ? "Enlace" : "Archivo";
                }
            },
            {
                title: "Enlace/Archivo",
                data: null,
                render: function (data, type, row) {
                    var tmp = "";
                    if (row.isUrl) {
                        tmp += `<a href="https://${row.url}" target="_blank">${row.name}</a>`;
                    }
                    else {
                        tmp += `<button class="btn btn-link m-btn--link btn-download" data-id="${row.id}"><i class="la la-paperclip"></i> ${row.name}</button>`;
                    }
                    return tmp;
                }
            }
        ]
    };


    var datatable = {
        init: function () {
            if (problemsDatatable === null) {
                problemsDatatable = $(".problems-datatable").DataTable(options);
                this.initEvents();
            }
            else {
                problemsDatatable.ajax.reload();
            }
        },
        initEvents: function () {
            problemsDatatable.on("click", ".btn-files", function () {
                let id = $(this).data("id");
                form.file.add.load(id);
            });

        },
        files: {
            init: function (id) {
                if (filesDatatable === null) {
                    options2.ajax.url = `/tutorado/materiales-apoyo/${id}/archivos/get`.proto().parseURL();
                    filesDatatable = $(".files-datatable").DataTable(options2);
                    this.initEvents();
                }
                else {
                    filesDatatable.ajax.reload();
                }
            },
            destroy: function () {
                filesDatatable.destroy();
                $(".files-datatable").empty();
                filesDatatable = null;
            },
            initEvents: function () {
                filesDatatable.on("click", ".btn-download", function () {
                    let id = $(this).data("id");
                    $.fileDownload(`/tutorado/materiales-apoyo/archivo/${id}/descargar`.proto().parseURL())
                        .done(function () {
                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                        }).fail(function () {
                            toastr.error("No se pudo descargar el archivo", "Error");
                        });
                });

            }
        }
    };

    var form = {
        file: {
            add: {
                load: function (id) {
                    $("#files-modal").one("shown.bs.modal", function () {
                        datatable.files.init(id);
                    });
                    $("#files-modal").modal("show");
                }
            },
            reset: function () {
                $("#add_file_alert").addClass("m--hide").hide();
            }
        }
    };

    var events = {
        init: function () {
            $("#files-modal").on("hidden.bs.modal", function () {
                datatable.files.destroy();
            });
        }
    };
    var select2 = {
        init: function () {
            this.categories.init();
            this.types.init();
        },
        types: {
            init: function () {
                $(".select2-types").select2({
                    minimumResultsForSearch: -1
                });
            }
        },
        categories: {
            init: function () {
                $(".select2-categories")
                    .select2({
                        minimumResultsForSearch: -1
                    });
                $("#category-filter").on("change", function () {
                    datatable.init();
                }).trigger("change");
            }
        }
    };

    return {
        init: function () {
            events.init();
            select2.init();
        }
    };
}();

$(function () {
    TutoringProblem.init();
});