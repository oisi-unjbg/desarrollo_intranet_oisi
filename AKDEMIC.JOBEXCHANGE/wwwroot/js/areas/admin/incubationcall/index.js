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
            url: `/admin/documentos-de-convocatoria-de-incubacion/obtener-documentos-admin`.proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
            }
        },
        columns: [

            { data: "description" },
            { data: "date" },
            {
                data: null,
                render: function (data, type, row, meta) {
                    return `<button data-id= ${data.id} type="button" class="btn btn-success btn-sm download"> <span class="ladda-label"><i class='fa fa-download'></i></span></button> <button data-id= ${data.id} type="button" class="btn btn-danger btn-sm delete">
                                        <span class="ladda-label"><i class='fa fa-trash'></i></span></button>`;

                }
            }
        ]
    };

    var initCall = function () {
        $(document).on('change', '.custom-file-input', function (event) {                       
            $("#DocumentFiles").valid();
            $(this).next('.custom-file-label').html(event.target.files[0].name);
            

        });       

    };

    var events = {
        datatable: {
            init: function () {
                private.objects["tbl-data"].on('click', '.download', function (e) {               
                    var $btn = $(this);
                    var id = $btn.data('id');
                    window.open(`/admin/documentos-de-convocatoria-de-incubacion/descargar-documento/${id}`.proto().parseURL(), '_blank');
                });

                private.objects["tbl-data"].on('click', '.delete', function (e) {
                    e.preventDefault();
                    var did = $(this).data('id');
                    swal({
                        title: "¿Está seguro?",
                        text: "El documento será eliminado permanentemente",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí, eliminarlo",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar"
                    }).then(function (result) {
                        if (result.value) {
                            $.ajax({
                                url: `/admin/documentos-de-convocatoria-de-incubacion/eliminar-documento/${did}`.proto().parseURL(),
                                type: "POST",
                                success: function () {
                                    private.objects["tbl-data"].draw();
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                },
                                error: function () {
                                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                }
                            });
                        }
                    });
                });
            }
        }
    };

    var dataTable = {
        init: function () {
            private.objects["tbl-data"] = $("#tbl-data").DataTable(options);
            events.datatable.init();
        },
        reload: function () {
            private.objects["tbl-data"].ajax.reload();
        }
    };
    return {
        init: function () {
            initCall();
            inputs.init();
            dataTable.init();

        },
        reload_datatable: function () {
            dataTable.reload();
        }
    };
}());

var filesTable = (function () {
    var indexDatatable = 0;
    var private = {
        objects: {}
    };

    var getFormattedFileSize = function (bytes) {
        if (bytes == 0) {
            return '0 Bytes';
        }

        var sizes = ['Bytes', 'KB', 'MB', 'GB', 'TB'];
        var i = parseInt(Math.floor(Math.log(bytes) / Math.log(1024)));
        var fileSize = Math.round(bytes / Math.pow(1024, i), 2) + ' ' + sizes[i];

        return fileSize;
    }

    var options = {
        serverSide: false,
        processing: false,
        lengthChange: false,
        lengthMenu: [5],
        columnDefs: [
            { "orderable": false, "targets": [2] }
        ],
        data: private.objects["lst-files"],
        columns: [            
            { data: "name" },
            {
                data: null,
                render: function (result) {
                    var bytes = result.size;
                    return getFormattedFileSize(bytes);
                }
            },
            {
                data: null,
                render: function (result) {
                    return `<div class="table-options-section">
								<button data-id="${result.id}"  data-isdatabase="${result.isdatabase}" data-name="${result.name}" class ="btn btn-danger btn-sm m-btn m-btn--icon btn-delete" title="Eliminar"><i class ="la la-trash"></i></button>
							</div>`;
                }
            }
        ]
    };

    var dataTable = {
        init: function () {
            private.objects["lst-files"] = [];

            private.objects["tbl-files"] = $("#tbl-files").DataTable(options);
            this.events();
        },
        clear: function () {
            filesAdded = private.objects["lst-files"];
            private.objects["tbl-files"].clear();
            private.objects["tbl-files"].rows.add(private.objects["lst-files"]);
            private.objects["tbl-files"].draw();
        },
        events: function () {
            private.objects["tbl-files"].on("click", ".btn-delete", function () {
                var id = $(this).data("id");
                let isdatabase = $(this).data("isdatabase");
                let name = $(this).data("name");
                if (isdatabase)
                    deletedFiles.push({ Id: id, name: name });

                var index = -1;
                for (var i = 0; i < private.objects["lst-files"].length; i += 1) {
                    if (private.objects["lst-files"][i]["id"] === id) {
                        index = i;
                        break;
                    }
                }

                if (index > -1) {
                    private.objects["lst-files"].splice(index, 1);
                    dataTable.clear();

                    if (private.objects["lst-files"].length < 1) {
                        $("#Description").val("");
                        $("#DocumentFiles").val("");
                        $("#DocumentFiles").next().html("Seleccione archivo");
                    }
                }
            });
        },
       
    };

    var fileInput = {
        init: function () {
            $("#btnuploadDocumentFrm").on('click', function (e) {
                e.preventDefault();
                var filesAdded = [];
                var insertFiles = [];
                $(this).addLoader();
                //mApp.block(".m-portlet", { type: "loader", message: "Cargando..." });
                var formData = new FormData();
                filesAdded = private.objects["lst-files"];
                if (filesAdded.length<1) {
                    toastr.error("No se encontró ningún archivo para la subida", _app.constants.toastr.title.error);
                    $(this).removeLoader();
                } else {
                    for (var j = 0; j < filesAdded.length; j++) {
                        insertFiles.push({ file: filesAdded[j].file, name: filesAdded[j].name });
                        formData.append(`model[${j}].DocumentFile.DocumentFile`, insertFiles[j].file);
                        formData.append(`model[${j}].Description`, insertFiles[j].name);
                    }

                    $.ajax({
                        type: "POST",
                        url: `/admin/documentos-de-convocatoria-de-incubacion/guardar-documentos`.proto().parseURL(),
                        data: formData,
                        contentType: false,
                        processData: false,
                        success: function () {
                            IncubationCall.reload_datatable();
                            toastr.success("Documento subido correctamente", _app.constants.toastr.title.success);
                        },
                        error: function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        },
                        complete: function () {
                            //mApp.unblock(".m-portlet", { type: "loader", message: "Cargando..." });
                            $("#btnuploadDocumentFrm").removeLoader();

                        }
                    });
                }
                
            });

            $("#uploadDocumentFrmDoc").validate({
                rules: {
                    Description: {
                        NotAcceptSpace: true,
                        required: true
                    }
                },
                submitHandler: function (form) {
                    var description = $(form).find("input[name='Description']").val();
                    var item = $(form).find("input[id='DocumentFiles']")["0"].files[0];          
                    private.objects["lst-files"].push({
                            id: indexDatatable,
                            name: description,
                            size: item.size,
                            file: item,
                            isdatabase: false
                        });
                    indexDatatable++;
                    dataTable.clear(); 
                    $("#Description").val("");
                    $("#DocumentFiles").next().html("Seleccione archivo");
                }
            });
                
        }
       

            
        
    };

    return {
        init: function () {
            fileInput.init();
            dataTable.init();
            //dataTable.searchData();
        },
        arrayData: function () {
            return private.objects["lst-files"];
        }

    };

}());
$(function () {
    IncubationCall.init();
    filesTable.init();
});





