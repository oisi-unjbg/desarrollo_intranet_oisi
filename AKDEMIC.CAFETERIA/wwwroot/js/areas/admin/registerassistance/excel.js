var InitApp = function () {

    var form = {
        excel: {
            upload: function () {
                $("#upload-form").validate({
                    submitHandler: function (e) {
                        $("#btnUpload").addLoader();

                        var formData = new FormData($(e)[0]);

                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        }).done(function (data) {

                                swal({
                                    title: "Turnos cargados",
                                    text: `Se han cargado los turnos exitosamente`,
                                    type: "success",
                                    confirmButtonText: "Entendido"
                                });
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                            $("#btnUpload").removeLoader();

                        }).fail(function (error) {
                            $("#btnUpload").removeLoader();
                            var response = "<ul>";

                            $.each(error.responseJSON, function (i, v) { 
                                response += `<li>${v}</li>`
                            })
                            response +="</ul>"
                            swal({
                                title: "Error al cargar el documento",
                                html: response,
                                type: "error",
                                confirmButtonText: "Entendido"
                            });
                        }).always(function () {
                            
                        });

                        return false;
                    }
                });
            }
        },
    };

    var datepicker = function () {

        $("#date").datepicker({
            clearBtn: true,
            orientation: "bottom",
            format: _app.constants.formats.datepicker
        });

    }

    return {
        init: function () {
            form.excel.upload();
            datepicker();
        },
    }
}();

$(function () {
    InitApp.init();
});