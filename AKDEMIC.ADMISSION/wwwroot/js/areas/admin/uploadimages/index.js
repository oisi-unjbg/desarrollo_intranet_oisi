var UploadGraduates = function () {
    var table = null;
    var datatable = {
        init: function (_data) {
            table = $('#tbl-data').DataTable({
                serverSide: false,
                data: _data,
                columns: [
                    { data: 'indexRow', title: 'N°' },
                    { data: 'fileName', title: 'Archivo' },
                    { data: 'error', title: 'Detalle del error' }
                ]
            });
        }
    };

    var validate = {
        process: function () {
            $("#btnProcess").on('click', function () {
                var btn = $(this);
                btn.addLoader();
                $.ajax({
                    url: "/admin/subida-de-imagenes/cargar",
                    type: "POST",
                    beforeSend: function () {
                        $("#text-count").html('');
                        $("#message-alert").hide();
                        $("#div_datatable").hide();
                    }
                })
                    .done(function (data) {
                        $("#message-alert").show();
                        $("#text-count").html(`Se actualizaron ${data.uploadRows} registros`);
                        $("#div_datatable").show();
                        datatable.init(data.errorList);

                    })
                    .fail(function (error) {
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                    })
                    .always(function () {
                        btn.removeLoader();
                    });
            });
        }
    };

    var form = {
        create: {
            object: $("#images-form").validate({
                submitHandler: function (e) {
                    mApp.block(".m-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    })
                        .done(function () {
                            $(".m-alert").addClass("m--hide");
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        })
                        .fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "")
                                toastr.error(error.responseText, _app.constants.toastr.title.error);
                            else
                                toastr.error(_app.constants.ajax.message.error, _app.constants.toastr.title.error);
                        })
                        .always(function () {
                            mApp.unblock(".m-content");
                        });
                }
            })
        },
        edit: {
            object: $("#fingerprints-form").validate({
                submitHandler: function (e) {
                    mApp.block(".m-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".m-alert").addClass("m--hide");
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "")
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        else
                            toastr.error(_app.constants.ajax.message.error, _app.constants.toastr.title.error);
                    }).always(function () {
                        mApp.unblock(".m-content");
                    });
                }
            })
        }
    };

    return {
        init: function () {
            validate.process();
        }
    };
}();

$(function () {
    UploadGraduates.init();
});