
var record = function () {
    
    var private = {
        objects: {}
    };

    var options = {
        columnDefs: [
            { "orderable": false, "targets": [4] }
        ],
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: ("/mesa-partes/expedientes-externos/listar").proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search-record").val();
                values.beginDate = $("#begin-date-1").val();
                values.endDate = $("#end-date-1").val();
            }
        },
        columns: [
            { data: "fullRecordNumber" },
            { data: "userExternalProcedure.externalUser.fullName" },
            { data: "userExternalProcedure.externalProcedure.name" },
            { data: "formattedEntryDate" },
            {
                data: null,
                render: function (result) {
                    return `<div class="table-options-section">
                                <button data-id="${result.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-detail table-options-simple-margin" title="Detalle"><i class="la la-eye"></i></button>
                                <button data-id="${result.id}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit" title="Editar"><i class="la la-edit"></i></button>   
                                     <button style="margin-left:5px" data-id="${result.id}" data-id2="${result.userExternalProcedure.id}" class="btn btn-success btn-sm m-btn m-btn--icon btn-download" title="Descagar"><i class="la la-download"></i></button>
                            </div>`;
                }
            }
        ]
    };

    var inputs = {
        init: function() {
            $("#search-record").doneTyping(function() {
                private.objects["tbl-record"].draw();
            });
        }
    };

    var datepicker = {
        init: function () {
            this.dates.init();
        },
        dates: {
            init: function () {
                $("#begin-date-1").datepicker({
                    clearBtn: true,
                    orientation: "bottom",
                    format: _app.constants.formats.datepicker
                });
                $("#end-date-1").datepicker({
                    clearBtn: true,
                    orientation: "bottom",
                    format: _app.constants.formats.datepicker,
                    endDate: new Date()
                });

                $("#begin-date-1, #end-date-1").on("changeDate", function () {
                    private.objects["tbl-record"].draw();
                });
            }
        }
    };

    var select2 = {
        init: function () {
            this.users.init();
        },
        users: {
            init: function () {
                $.ajax({
                    type: "GET",
                    url: ("/dependencia/usuarios/get").proto().parseURL()
                })
                    .done(function (result) {
                        var data = $.map(result, function (item) {
                            return { id: item.id, text: item.fullName };
                        });

                        $("#select2-users").select2({
                            placeholder: "Seleccione un Solicitante",
                            data: data,
                            allowClear: true
                        });

                        $("#select2-users").on("change", function (e) {
                            private.objects["tbl-record"].draw();
                        });
                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                    });
            }
        }
    };

    var events = {
        init: function() {
            private.objects["tbl-record"].on("click", ".btn-detail", function() {
                var id = $(this).data("id");
                location.href = `/mesa-partes/expedientes-externos/${id}/detalle`.proto().parseURL();
            });

            private.objects["tbl-record"].on("click", ".btn-edit", function () {
                var id = $(this).data("id");
                location.href = `/mesa-partes/expedientes-externos/${id}/editar`.proto().parseURL();
            });


            private.objects["tbl-record"].on("click", ".btn-download", function () {
                var btn = $(this);
                btn.addLoader();
                var id = $(this).data("id");
                var id2 = $(this).data("id2");
                $.fileDownload(`/mesa-partes/expedientes-externos/descargarpdf/${id}/${id2}`.proto().parseURL())
                    .done(function () {
                        btn.removeLoader();
                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                    })
                    .fail(function (e) {
                        btn.removeLoader();
                        //var response = decodeHTMLEntities(e);
                        toastr.error("Ocurrió un error", "Error");
                    });
            });
        }
    };

    var dataTable = {
        init: function() {
            private.objects["tbl-record"] = $("#tbl-record").DataTable(options);
            events.init();
        }
    };

    return {
        init: function() {
            dataTable.init();
            inputs.init();
            select2.init();
            datepicker.init();
        }
    };

}();

$(function () {
    record.init();
});
