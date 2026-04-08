var InitApp = function () {
    var select = {
        terms: {
            load: function () {
                $.ajax({
                    url: `/periodos/get`,
                    type: "GET"
                }).done(function (result) {
                    $("#terms").select2({
                        data: result.items
                    });
                });


            },
            init: function () {
                this.load();
            }
        },
        init: function () {
            this.terms.init();
        }
    };

    var reportExcel = {
        init: function () {
            this.export.init();
            this.template.init();
        },
        export: {
            init: function () {
                this.events();
            },
            events: function () {
                $("#btnExportExcel").on("click", function () {
                    var $btn = $(this);
                    $btn.addLoader();
                    $.fileDownload(`/reporte/matriculados-sin-correo-institucional/excel/exportar`.proto().parseURL(), {
                        httpMethod: 'GET',
                        data: {
                            termId: $("#terms").val()
                        },
                        successCallback: function (url) {
                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                            $btn.removeLoader();
                        },
                        failCallback: function (responseHtml, url) {
                            toastr.error("No se pudo descargar el archivo", "Error");
                            $btn.removeLoader();
                        }
                    });
                });
            }
        },
        template: {
            init: function () {
                this.events();
            },
            events: function () {
                $("#btnTemplateExcel").on("click", function () {
                    var $btn = $(this);
                    $btn.addLoader();
                    $.fileDownload(`/reporte/matriculados-sin-correo-institucional/excel/template/get`.proto().parseURL(), {
                        httpMethod: 'GET',
                        successCallback: function (url) {
                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                            $btn.removeLoader();
                        },
                        failCallback: function (responseHtml, url) {
                            toastr.error("No se pudo descargar el archivo", "Error");
                            $btn.removeLoader();
                        }
                    });
                });
            }
        },
        import: function () {
            swal({
                title: "¿Está seguro?",
                text: "El excel leerá los datos según el formato template, aseguresé que los campos esten en la posición correcta, los usuarios deben ser únicos y no deben existir repetidos.",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Sí, estoy seguro",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar",
                showLoaderOnConfirm: true,
                allowOutsideClick: () => !swal.isLoading(),
                preConfirm: () => {
                    return new Promise(() => {
                        var files = $('#excelFile').prop("files");   
                        var formData = new FormData();
                        formData.append("file", files[0]);
                        $("#btnUpload").addLoader();
                        $.ajax({
                            url: ("/reporte/matriculados-sin-correo-institucional/excel/importar").proto().parseURL(),
                            type: "POST",
                            data: formData,
                            cache: false,
                            contentType: false,
                            processData: false,
                            success: function (result) {
                                console.log(result);
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "Se ha importado el excel con éxito",
                                    confirmButtonText: "Excelente"
                                });
                                $("#btnUpload").removeLoader();
                                //datatable.ajax.reload();

                            },
                            error: function (e) {                                
                                var arrErrors = JSON.parse(e.responseText);
                                if (arrErrors.length > 0) {
                                    $("#excelUploadErrors").html("Errores en Excel:");
                                    arrErrors.forEach(function (obj) {
                                        $("#excelUploadErrors").append(`<li class="m-alert alert alert-danger">${obj.error}</li>`);
                                    });
                                }

                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Entendido",
                                    text: "Se han encontrado errores en el excel, corrigalos y vuelva a subir el excel"
                                });
                                $("#btnUpload").removeLoader();
                            },
                            complete: function (data) {
                                $('#uploadForm')[0].reset(); 
                                $("#fileLabel").html("Buscar archivo...");
                                $("#btnUpload").removeLoader();
                            }
                        });
                    });
                }
            });         
        }
    };

    var events = {

        onSearchEmail: function () {
            $("#search_institutional_email").on("click", function () {
                var search = $("#input_search_institutional_email").val();
                $("#search_institutional_email").addLoader();
                $.ajax({
                    url: `/reporte/matriculados-sin-correo-institucional/buscar-correo?search=${search}`,
                    type : "GET"
                })
                    .done(function (e) {
                        $("#container_search_institutional_email").html(e);
                    })
                    .always(function () {
                        $("#search_institutional_email").removeLoader();
                    })

            })
        },
        init: function () {
            $("#btnUpload").on("click", function () {                
                $("#excelUploadErrors").empty();
                reportExcel.import();
            });
            events.onSearchEmail();
        }
    };

    return {
        init: function () {
            select.init();
            reportExcel.init();
            events.init();
        }
    }
}();


$(function () {
    InitApp.init();
})