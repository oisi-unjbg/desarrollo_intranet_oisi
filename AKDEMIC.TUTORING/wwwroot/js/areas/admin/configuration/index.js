var InitApp = function () {

    var select2 = {
        supportOffice: {
            load: function () {
                $.ajax({
                    url: "/api/oficinas-de-apoyo/get",
                    type : "GET"
                })
                    .done(function (e) {
                        $("#PsychologySupportOffice").select2({
                            placholder: "Seleccionar oficina de soporte",
                            data: e.items,
                            allowClear :true
                        });

                        $("#PsychologySupportOffice").val($("#PsychologySupportOffice_Data").val()).trigger("change");
                    })
            },
            init: function () {
                this.load();
            }
        },
        init: function () {
            this.supportOffice.init();
        }
    }


    var form = {
        init: function () {
            this.configuration.init();
        },
        configuration: {
            init: function () {
                $("#configForm").validate({
                    //ignore: [],
                    submitHandler: function (e) {
                        swal({
                            title: "Confirmación de cambios",
                            text: "Se actualizaran las variables del sistema. Esto afectará de manera inmediata a las funcionalidades relacionadas.",
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonText: "Confirmar",
                            confirmButtonClass: "btn btn-success m-btn m-btn--custom",
                            cancelButtonText: "Cancelar"
                        }).then(function (result) {
                            if (result.value) {
                                
                                mApp.block("#configForm");

                                $.ajax({
                                    url: $(e).attr("action"),
                                    type: "POST",
                                    data: $(e).serialize()
                                }).done(function () {
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                }).fail(function (error) {
                                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                }).always(function () {
                                    mApp.unblock("#configForm");
                                });
                            }
                        });
                    }
                });
            }
        }
        
    };
    

    return {
        init: function () {
            form.init();
            select2.init();
            
        }
    };
}();

$(function () {
    InitApp.init();
});