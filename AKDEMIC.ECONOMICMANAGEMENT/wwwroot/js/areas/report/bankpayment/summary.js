var InitApp = function () {

    var datatable = {
        payments: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                lengthChange: false,
                paging: false,
                columnDefs: [
                    { "orderable": false, "targets": [] }
                ]                
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            }
        }
    };

    var events = {
        processData: function () {
            $("#process_data").click(function () {
                $(".m-alert").addClass("m--hide");

                if (filesDatatable.files.length <= 0) {
                    toastr.error("No se ha adjuntando ningùn archivo.", "Error!");
                    return;
                }
                mApp.block("#file-form");
                mApp.block("#table_sec_portlet");
                var formData = new FormData();
                for (var i = 0; i < filesDatatable.files.length; i++) {
                    //formData.append(`files[${i}]`, filesDatatable.files[i].file);
                    formData.append(`files`, filesDatatable.files[i].file);
                }

                $.ajax({
                    url: "/admin/carga-banco/cargar",
                    type: "post",
                    data: formData,
                    contentType: false,
                    processData: false
                })
                    .done(function (data) {
                        datatable.payments.reload(data);
                        $("#payments-portlet").removeClass("m--hide");

                    })
                    .fail(function (error) {
                        toastr.error("Error al procesar los datos.","Error!");
                        $("#termAlert").removeClass("m--hide").show();
                        $("#payments-portlet").addClass("m--hide");
                    })
                    .always(function () {
                        mApp.unblock("#file-form");
                        mApp.unblock("#table_sec_portlet");
                    });
            });
        },
        init: function () {
            events.processData();

            $("#input_file").change(function () {
                for (var i = 0; i < this.files.length; i++) {
                    var file = this.files[i];
                    //console.log(file.name.toLowerCase());

                    var fileName = file.name;

                    var data = {
                        Id: filesDatatable.files.length,
                        name: fileName,
                        file: file
                    };

                    filesDatatable.files.push(data);
                    filesDatatable.object.row.add([
                        fileName,
                        "<button type='button' data-id='" + data.Id + "' class='btn btn-danger btn-sm m-btn--icon btn-delete'><i class='la la-trash'></i></button>"
                    ]);
                }

                filesDatatable.object.draw(false);
                toastr.success("Archivo Agregado", "Hecho!");
                $("#input_file").val("");
                $(".custom-file-label").text("Seleccione un archivo");
            });
        }
    };

    return {
        init: function () {
            datatable.payments.init();
            events.init();
        }
    };
}();

$(function () {
    InitApp.init();
});