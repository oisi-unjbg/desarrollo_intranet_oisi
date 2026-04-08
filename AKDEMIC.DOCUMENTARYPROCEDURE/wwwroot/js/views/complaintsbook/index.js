var complaintsBook = (function () {
    var form = {
        init: function () {
            $("#reg_form").validate({
                rules: {
                    Name: {
                        required: true,
                    },
                    PaternalSurname: {
                        required: true,
                    },
                    MaternalSurname: {
                        required: true,
                    },
                    BirthDay: {
                        required: true,
                    },
                    WorkPosition: {
                        required: true,
                    },
                    DocumentNumber: {
                        required: true,
                        number: true
                    },
                    Email: {
                        required: true,
                        email: true
                    },
                    //IsAdult: {
                    //    required: true,
                    //},
                    HiredService: {
                        required: true,
                    },
                    Description: {
                        required: true,
                    },
                    Type: {
                        required: true,
                    },
                    Details: {
                        required: true,
                    },
                    Request: {
                        required: true,
                    },
                    ReclaimedAmount: {
                        number: true,
                        min: 0
                    }       
                },
                messages: {
                    Name: "* Campo obligatorio",
                    PaternalSurname: "* Campo obligatorio",
                    MaternalSurname: "* Campo obligatorio",
                    BirthDay: "* Campo obligatorio",
                    WorkPosition: "* Campo obligatorio",
                    DocumentNumber:{
                        required: "* Campo obligatorio",
                        min: "Ingrese monto mayor o igual a cero",
                    },// "* Campo obligatorio",
                    Email:{
                        required: "* Campo obligatorio",
                        email: "Por favor, escriba un correo electrónico válido.",
                    },
                    PhoneNumber:{
                        minlenght: ""
                    },
                    IsAdult: "* Campo obligatorio",
                    HiredService: "* Campo obligatorio",
                    Description: "* Campo obligatorio",
                    Type: "* Campo obligatorio",
                    Details: "* Campo obligatorio",
                    Request: "* Campo obligatorio",
                },
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit(formElement);
                }
            });
        },
        submit: function (formElement) {
            mApp.block(".m-content", { type: "loader", message: "Cargando" });
            $("#send_form").addLoader();
            var formData = new FormData($(formElement).get(0));

            $.ajax({
                type: formElement.method,
                url: formElement.action,
                data: formData,
                contentType: false,
                processData: false
            })
                .done(function (result) {
                    //toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
                    swal({
                        type: "success",
                        title: "Completado",
                        text: _app.constants.ajax.message.success,
                        confirmButtonText: "Aceptar"
                    });
                    $("#reg_form")[0].reset();
                    form.clear();
                })
                .fail(function (jqXHR, textStatus, errorThrown) {
                    var responseText = jqXHR.responseText;
                    responseText =  (responseText != "" && jqXHR.status == 400) ?responseText:_app.constants.toastr.message.error.task;
                   
                    swal({
                        type: "error",
                        title: "Error",
                        text: responseText,
                        confirmButtonText: "Aceptar"
                    });
                })
                .always(function(){
                    mApp.unblock(".m-content");
                    $("#send_form").removeLoader();
                });
        },
        clear: function(){
            //$("#reg_form")[0].reset();
            $("#Name").val("").attr("disabled",false);
            $("#PaternalSurname").val("").attr("disabled",false);
            $("#MaternalSurname").val("").attr("disabled",false);
            datepicker.init();
            $("#BirthDay").attr("disabled",false);
            $("#PhoneNumber").val("").attr("disabled",false);
            $("#WorkPosition").val("").attr("disabled",false);
        }
    };
    var datepicker = {
        init: function () {
            this.dates.init();
        },
        dates: {
            init: function () {
                $("#BirthDay").datepicker({
                    clearBtn: true,
                    orientation: "bottom",
                    format: _app.constants.formats.datepicker,
                    endDate: "now"
                });
                var today = new Date();
                var dd = today.getDate();

                var mm = today.getMonth() + 1;
                var yyyy = today.getFullYear();
                if (dd < 10) {
                    dd = '0' + dd;
                }
                if (mm < 10) {
                    mm = '0' + mm;
                }
                today = dd + '/' + mm + '/' + yyyy;
                $("#BirthDay").val(today);
            }
        }
    };
    return {
        init: function () {
            $(".tipo_bien_contratado").select2();
            $(".tipo_documento").select2();
            $(".tipo_informe").select2();
            datepicker.init();
            form.init();
            $("#clean_form").on("click", function(){
                form.clear();
            });
            $("#DocumentNumber").doneTyping(function () {
                mApp.block(".w3-container", { type: "loader", message: "Cargando" });
                var doc = $(this).val();

                $.ajax({
                    type: "GET",
                    url: ("/libroreclamaciones/buscar-usuario?dni="+doc).proto().parseURL(),
                })
                    .always(function () {
                         mApp.unblock(".w3-container");
                    })
                    .done(function (result) {
                        if(result!=undefined && result != null){
                            $("#Name").val(result.name).attr("disabled",true);
                            $("#PaternalSurname").val(result.paternalSurname).attr("disabled",true);
                            $("#MaternalSurname").val(result.maternalSurname).attr("disabled",true);
                            $("#BirthDay").val(result.birthDateString).attr("disabled",true);

                            $("#PhoneNumber").val(result.phoneNumber);
                            $("#WorkPosition").val(result.workPosition);
                           
                        }else{
                           form.clear();
                        }
                        //datepicker.init("#create-form .birth-date-picker");
                    })
                    .fail(function (e) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    });     
            });
        }
    };
})();

$(function () {
    $.extend($.validator.messages, {
	    min: $.validator.format("Por favor, escriba un valor mayor o igual a {0}."),
        minlength: $.validator.format("Por favor, no escriba menos de {0} caracteres."),
    });
    complaintsBook.init();
});
