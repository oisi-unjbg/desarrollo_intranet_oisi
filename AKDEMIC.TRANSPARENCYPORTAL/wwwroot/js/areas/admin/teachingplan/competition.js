//``

var regulationTable = function () {
    var baseUrl = "/reglamento/academico";

    var private = {
        objects: {}
    };
    var arr = [];

    var options = getDataTableConfigurationPortal({
        url: `${baseUrl}/lista`,
        columns: [
            {
                data: "title",
                name: "title",
                title: "Titulo"
            },
            {
                data: "",
                name: "url",
                title: "Documento",
                sortable: false,
                filterable: false,
                render: function (data, type, row) {
                    var template = "";
                    template +=
                        "<a href=" + row.url + " class='btn btn-primary m-btn btn-sm m-btn--icon' target='_blank'><i class='la la-edit'></i> Documento </a>";
                    return template;
                }
            },
            {
                field: "id",
                title: "Opciones",
                sortable: false,
                filterable: false,
                render: function (data, type, row) {
                    var template = "";
                    template +=
                        "<button class='btn btn-primary m-btn btn-sm m-btn--icon btn-edit' data-id='" +
                        row.id +
                        "'><i class='la la-edit'></i> Editar</button>";
                    template +=
                        " <button class='btn btn-danger m-btn btn-sm m-btn--icon btn-delete' data-id='" +
                        row.id +
                        "'><i class='la la-trash'></i> Eliminar</button>";

                    return template;
                }
            }
        ]
    });


    var datatable = {
        init: function () {
            private.objects["tbl-data"] = $("#dtregulation").DataTable(options);
        },
        addform: function (e) {
            $("#add-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    var formData = new FormData($(formElement).get(0));

                    formData.append("Title", $("#add-form")["Title"]);
                    formData.append("Pdf", $("#add-form")["Pdf"]);
                    $.ajax({
                        type: 'POST',
                        url: ("/reglamento/academico/agregar").proto().parseURL(),
                        contentType: false,
                        processData: false,
                        data: formData,
                        success: function () {
                            private.objects["tbl-data"].ajax.reload();
                            $("#add_regulation_modal").modal("toggle");
                            toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
                        },
                        error: function (e) {
                            toastr.error(e.responseJSON.Name, _app.constants.toastr.title.error);
                        }

                    });
                }
            });

        },
        editform: function (e) {
            $("#edit-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    var formData = new FormData($(formElement).get(0));
                    $.ajax({
                        type: 'POST',
                        url: ("/reglamento/academico/editar").proto().parseURL(),
                        contentType: false,
                        processData: false,
                        data: formData,
                        success: function () {
                            private.objects["tbl-data"].ajax.reload();
                            $("#edit_regulation_modal").modal("toggle");
                            toastr.success(_app.constants.toastr.message.success.update, _app.constants.toastr.message.success.title);
                        }

                    });
                }
            });

        },
        deleteform: function (e) {
            $("#edit-form").validate({
                submitHandler: function () {
                    $.ajax({
                        type: 'POST',
                        url: ("/reglamento/academico/eliminar").proto().parseURL(),
                        data: $("#edit-form").serialize(),
                        success: function () {
                            datatable.reload();
                            $("#edit_regulation_modal").modal("hide");
                            toastr.success(_app.constants.toastr.message.success.update, _app.constants.toastr.message.success.title);
                        }
                    });
                }
            });

        }
    }

    var modal = {
        initEdit: function () {
            $("#dtregulation").on("click", ".btn-edit", function () {
                var id = $(this).data("id");
                $("#edit_regulation_modal").modal("show");
                $("#edit-form input[name='Id']").val(id);
                $.ajax({
                    type: 'GET',
                    url: `/reglamento/academico/${id}/get`.proto().parseURL(),
                    success: function (data) {
                        $("#edit-form input[name='Title']").val(data.title);
                        $("#edit-form input[name='Id']").val(data.id);
                    }
                });

            });
        },
        initAdd: function () {
            $(".btn-addRegulation").on('click', function () {
                $("#add_regulation_modal").modal("show");
                $("#add-form input[name='Name']").val("");
            });
        }
    }

    return {
        init: function () {
            datatable.init();
            datatable.addform();
            datatable.editform();
            datatable.deleteform();
            modal.initAdd();
            modal.initEdit();
        }
    }


}();

$(function () {
    regulationTable.init();
});