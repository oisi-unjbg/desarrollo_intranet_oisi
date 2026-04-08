var RequirementAdd = function () {

    var custom = function () {
        $("#StartDate").datepicker()
            .on("changeDate", function (e) {
                $(this).valid();
                $("#EndDate").datepicker("setStartDate", e.date);
            });
        $("#EndDate").datepicker()
            .on("changeDate", function (e) {
                $(this).valid();
                $("#StartDate").datepicker("setEndDate", e.date);
            });
    };
    var validate = {
        add: function () {
            $("#edit-form").validate({
                submitHandler: function (form) {
                    var filesAdded = [];
                    var insertFiles = [];
                    var deletedFiles = filesTable.arrayDataDeleted(); //serverside
                    $(form).find('button[type=submit]').addLoader();
                    mApp.block(".m-portlet", { type: "loader", message: "Cargando..." });
                    var formData = new FormData($(form).get(0));
                    filesAdded = filesTable.arrayData();
                    for (var j = 0; j < filesAdded.length; j++) {
                        if (filesAdded[j].isdatabase == false) {
                            insertFiles.push({ file: filesAdded[j].file, name: filesAdded[j].name });
                        }
                    }
                    for (var i = 0; i < insertFiles.length; i++) {
                        formData.append("DocumentFiles", insertFiles[i].file);
                    }

                    for (var i = 0; i < deletedFiles.length; i++) {
                        formData.append("LstDeleteds", deletedFiles[i].Id);
                    }

                    $.ajax({
                        type: "POST",
                        url: `/tesoreria/ordenes-compra/editar/post`.proto().parseURL(),
                        data: formData,
                        contentType: false,
                        processData: false,
                        success: function () {
                            window.location.href = `/tesoreria/ordenes-compra`.proto().parseURL();
                        },
                        error: function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        },
                        complete: function () {
                            mApp.unblock(".m-portlet", { type: "loader", message: "Cargando..." });
                            $(form).find('button[type=submit]').removeLoader();
                        }
                    });

                }
            });

        }

    };
    return {
        init: function () {
            validate.add();
            custom();
        }
    };
}();

var filesTable = function () {
    var RequirementId = $("#RequirementId").val();
    var Id = $("#Id").val();
    var deletedFiles = [];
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
            $.ajax({
                type: 'GET',
                url: `/tesoreria/ordenes-compra/archivos-de-cambios/${Id}/get`.proto().parseURL()
            }).done(function (data) {
                options.data = data;
                private.objects["lst-files"] = data;
                private.objects["tbl-files"] = $("#tbl-files").DataTable(options);
                dataTable.events();
            });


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
                    deletedFiles.push({ Id: id });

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
                        $("#DocumentFiles").val("");
                        $("#DocumentFiles").next().html("Seleccione los documentos");
                    }
                }
                console.log(private.objects["lst-files"]);
                console.log(private.objects["lst-files"]);

            });
        },
    };

    var fileInput = {
        init: function () {
            $("#DocumentFiles").on("change", function (e) {
                var tgt = e.target || window.event.srcElement,
                    files = tgt.files;
                // FileReader support
                if (FileReader && files && files.length) {
                    var arrayOfFiles = [];
                    $.each(files, function (index, item) {
                        //  arrayOfFiles.push({
                        private.objects["lst-files"].push({
                            id: index,
                            name: item.name,
                            size: item.size,
                            file: item,
                            isdatabase: false
                        });
                    });
                    dataTable.clear();
                    $("#DocumentFiles").next().html("Documentos seleccionados correctamente");
                } else {
                    dataTable.clear();
                    $("#DocumentFiles").next().html("Seleccione los documentos");
                }
            });
        }
    };


    return {
        init: function () {
            fileInput.init();
            dataTable.init();
        },
        arrayData: function () {
            return private.objects["lst-files"];
        },
        arrayDataDeleted: function () {
            return deletedFiles;
        }

    };
}();
$(function () {
    RequirementAdd.init();
    filesTable.init();
});