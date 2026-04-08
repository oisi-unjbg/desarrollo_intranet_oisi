var IncubationCall = (function () {
    var private = {
        objects: {}
    };
    var inputs = {
        init: function () {
            $("#search").doneTyping(function () {
                private.objects["tbl-data"].draw();
            });
        }
    };
    var options = {
        columnDefs: [
            { "orderable": false, "targets": [1] }
        ],
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: `/empresa/documentos-de-convocatoria-de-incubacion/obtener-documentos-admin`.proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
            }
        },
        columns: [

            { data: "description" },
            {
                data: null,
                render: function (data, type, row, meta) {
                    return `<button data-id= ${data.id} type="button" class="btn btn-success btn-sm download"> <span class="ladda-label"><i class='fa fa-download'></i></span></button>`;

                }
            }
        ]
    };

    var dataTable = {
        init: function () {
            private.objects["tbl-data"] = $("#tbl-data").DataTable(options);
            events.datatable.init();
        }
    };


    var events = {
        datatable: {
            init: function () {
                private.objects["tbl-data"].on('click', '.download', function (e) {
                    var $btn = $(this);
                    var id = $btn.data('id');
                    window.open(`/empresa/documentos-de-convocatoria-de-incubacion/descargar-documento/${id}`.proto().parseURL(), '_blank');
                });
            }
        }
    };

    var initCall = function () {
        $(document).on('change', '.custom-file-input', function (event) {
            $("#Document").valid();
            $(this).next('.custom-file-label').html(event.target.files[0].name);
        });
        $("#uploadDocumentFrm").validate({
            rules: {
                Description: {
                    required: true,
                    NotAcceptSpace: true             
                }
            },  
            submitHandler: function (form) {
                var formData = new FormData($(form).get(0));
                var btn = $("#btnuploadDocumentFrm");
                btn.addLoader();
                event.preventDefault();
                $.ajax({
                    type: 'POST',
                    url: `/empresa/documentos-de-convocatoria-de-incubacion/guardar-documento`.proto().parseURL(),
                    data: formData,
                    contentType: false,
                    processData: false,
                    success: function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);                        
                    },
                    error: function (error) {
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                    },
                    complete: function () {
                        btn.removeLoader();
                        $("#uploadDocumentFrm").validate().resetForm();
                        $("#Document").next().html("Subir Archivo");
                    }
                });

            }

        });

    };


    return {
        init: function () {
            initCall();
            inputs.init();
            dataTable.init();
        }
    };
}());

$(function () {
    IncubationCall.init();
});





