var RequirementTable = function () {
    var datatable;
    var options = {
        data: {
            source: {
                read: {
                    method: "GET",
                    url: `/admision/admitidos/${$("#postulant").val()}/requisitos/get`.proto().parseURL()
                }
            }
        },
        columns: [
            {
                field: "name",
                title: "Requerimiento"
            },
            {
                field: "isOptional",
                width: 100,
                title: "Es opcional",
                template: function (row) {

                    if (row.isOptional) {

                        return "Si";
                    }

                    return "No";
                }
            },
            {
                field: "download",
                //width: 100,
                title: "Descargar",
                template: function (row) {

                    if (row.postulantFile !== null) {
                        var downloadUrl = `/admision/admitidos/${$("#postulant").val()}/requisitos/${row.requirementId}/descargar`.proto().parseURL();
                        return `<a href="${downloadUrl}" class="btn btn-info btn-sm m-btn m-btn--icon btn-comprobant" ><span><i class="fa fa-file-pdf" title="Descargar requisito"></i><span>Descargar</span></span></button> `;
                    }

                    return "---";
                }
            },
            {
                field: "options",
                title: "Opciones",
                sortable: false,
                filterable: false,
                template: function (row) {
                    return `<button data-requirement="${row.requirementId}" class="btn btn-brand btn-sm m-btn m-btn--icon btn-upload"><span><i class="fa fa-file-pdf" title="Subir requisito"></i><span>Subir</span></span></button>`;
                }
            }
        ]
    };

    var events = {
        init: function () {
            //$(".m-datatable").on("click", ".btn-download", function () {
            //    var postulantId = $(this).data("postulant");
            //    var requirementId = $(this).data("requirement");

            //    var $btn = $(this);
            //    $btn.addLoader();

            //    $.fileDownload(`/admision/admitidos/${postulantId}/requisitos/${requirementId}/descargar`.proto().parseURL())
            //        .always(function () {
            //            $btn.removeLoader();
            //        }).done(function () {
            //            //toastr.success("Archivo descargado satisfactoriamente", "Éxito");
            //        }).fail(function () {
            //            toastr.error("Ocurrió un problema al descargar el archivo", "Error");
            //        });
            //});

            $(".m-datatable").on("click", ".btn-upload", function () {
                var requirementId = $(this).data("requirement");

                $("#requirement").val(requirementId);
                $("#file").val("");
                $("#upload_modal").modal("toggle");
            });
        }
    };

    return {
        init: function () {
            datatable = $(".m-datatable").mDatatable(options);

            events.init();
        },
        reload: function () {
            datatable.reload();
        }
    };
}();

var InitApp = function () {


    var form = {
        init: function () {
            $("#uploadForm").validate({
                submitHandler: function (e) {
                    $(".btn-submit").addLoader();
                    $("#customFile").prop("disabled", true);
                    //mApp.block("#upload_modal .modal-content", {})
                    var formData = new FormData($(e)[0]);

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    }).done(function () {
                        RequirementTable.reload();
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    }).fail(function (error) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    }).always(function () {
                        $(".btn-submit").removeLoader();
                        $("#customFile").prop("disabled", false);

                        //mApp.unblock("#upload_modal .modal-content", {})

                        $("#upload_modal").modal("hide");

                        $("#fileLabel").html("Buscar archivo...");
                        $("#uploadForm").resetForm();
                    });
                    return false;
                }
            });
        },

        photo: {
            init: function () {
                $("#photo1-form").validate({
                    submitHandler: function (e) {
                        if ($("#postulation-file").val() == "") {
                            swal("Error", "Debe seleccionar una imagen primero", "warning");

                            return false;
                        }

                        mApp.block(".m-content");

                        var formData = new FormData($(e)[0]);

                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        }).done(function () {
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        }).fail(function (error) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        }).always(function () {
                            mApp.unblock(".m-content");

                            $("#fileLabel1").html("Buscar archivo...");
                            //$("#uploadForm").resetForm();
                        });
                        return false;
                    }
                });


                $("#photo2-form").validate({
                    submitHandler: function (e) {
                        if ($("#control-file").val() == "") {
                            swal("Error", "Debe seleccionar una imagen primero", "warning");

                            return false;
                        }

                        mApp.block(".m-content");

                        var formData = new FormData($(e)[0]);

                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        }).done(function () {
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        }).fail(function (error) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        }).always(function () {
                            mApp.unblock(".m-content");

                            $("#fileLabel2").html("Buscar archivo...");
                            //$("#uploadForm").resetForm();
                        });
                        return false;
                    }
                });
            },
            events: function () {
                $("#postulation-file").on("change", function (e) {
                    var tgt = e.target || window.event.srcElement,
                        files = tgt.files;
                    // FileReader support
                    if (FileReader && files && files.length) {
                        var fr = new FileReader();
                        fr.onload = function () {
                            $("#postulation-img").attr("src", fr.result);
                        }
                        fr.readAsDataURL(files[0]);
                    }
                        // Not supported
                    else {
                        console.log("Lector de archivo no soportado.");
                    }
                });

                $("#control-file").on("change",
                    function (e) {
                        var tgt = e.target || window.event.srcElement,
                            files = tgt.files;
                        // FileReader support
                        if (FileReader && files && files.length) {
                            var fr = new FileReader();
                            fr.onload = function () {
                                $("#control-img").attr("src", fr.result);
                            }
                            fr.readAsDataURL(files[0]);
                        }
                            // Not supported
                        else {
                            console.log("Lector de archivo no soportado.");
                        }
                    });
            }
        }
    };

    return {
        init: function () {
            form.init();

            form.photo.init();
            form.photo.events();
        }
    };
}();

jQuery(document).ready(function () {
    RequirementTable.init();
    InitApp.init();
});
