var index = function () {
   var questionnaire = {
        events: {
            send: {
                object: $("#m_form").validate({
                    submitHandler: function (formElements, e) {
                        e.preventDefault();
                        mApp.block("#questions");
                        var formData = new FormData($(formElements)[0]);

                        $("input[type=text]", $("#m_form")).each(function () {
                            if ($(this).val() === "") {
                                return;
                            }
                        });

                        $("#send_requeriments").addClass("disabled").addLoader();
                        $(`#m_form input`).attr("disabled", true);

                        $.ajax({
                            url: $(formElements).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        }).always(function () {
                            mApp.unblock("#questions");
                            $("#send_requeriments").removeClass("disabled").removeLoader();
                        }).done(function () {
                            $("#m_form button").hide();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        }).fail(function (e) {
                            $(`#m_form input`).attr("disabled", false);
                            toastr.error(e.responseText, _app.constants.toastr.title.error);
                        });
                    }
                })
            },
            get: function (studentId) {
                mApp.block("#questions", {
                    message: "Cargando Evaluación.."
                });

                $.ajax({
                    url: `/admin/ficha-evaluacion/llenar-evaluacion/get`,
                    type: "GET",
                    data: {
                        studentId: studentId
                    }                
                })
                    .done(function (data) {
                        $("#questions").html(data);
                    })
                    .fail(function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    })
                    .always(function () {
                        $(".selection-option").select2({
                            placeholder: "Selecciona una opción",
                            minimumResultsForSearch: -1,
                            allowClear: true
                            //placeholder: {
                            //    id: '-1', // the value of the option
                            //    text: 'Select an option'
                            //}
                        });
                        $(".selection-option").val(null).trigger("change"); 
                        mApp.unblock("#questions");
                        $("#send_requeriments").show();

                        //VALIDAR FORMULARIO AQUI 
                        //$('.form-text-input').each(function () {
                        //    var type = $(this).data("inputtype");
                        //    var input = $(this);
                        //    AddRulesOnFormValidateForInputText(input, type, false);
                        //});

                        //$('.form-checkbox-input').each(function () {
                        //    $(this).rules("add",
                        //        {
                        //            required: true,
                        //        });
                        //});
                        //$('.form-radio-input').each(function () {
                        //    $(this).rules("add",
                        //        {
                        //            required: true
                        //        });
                        //});


                        ///
                    });
            },
            init: function (studentId) {
                this.get(studentId);
            }
        },
        init: function (studentId) {
            this.events.init(studentId);
        }
    };
    var select2 = {
        students: function () {
            $('#StudentId').select2({
                allowClear: true,
                placeholder: "Buscar..",
                ajax: {
                    type: 'GET',
                    url: ("/admin/ficha-evaluacion/alumnosv2/get").proto().parseURL(),
                    data: function (params) {
                        return {
                            searchValue: params.term
                        };
                    },
                    processResults: function (data) {
                        return {
                            results: data.results
                        };
                        //return {
                        //    results: $.map(result, function (item) {
                        //        return {
                        //            text: item.text,
                        //            id: item.id
                        //        }
                        //    })
                        //};
                    },
                    escapeMarkup: function (markup) {
                        return markup;
                    },
                    minimumInputLength: 1
                }
            }); 

            $("#StudentId").on('change', function () {
                var currentValue = $(this).val();
                if (currentValue != undefined && currentValue != null) {
                    $.ajax({
                        
                        type: 'GET',
                        url: '/admin/ficha-evaluacion/informacion-alumno',
                        data: {
                            studentId: currentValue
                        },
                        beforeSend: function () {        
                            $("#rendering").css('display', 'block');
                            mApp.block("#rendering", {
                                message: "Cargando..."
                            });                                                                   

                        },
                        success: function (data) {
                            $("#Email").val(data.email);
                            $("#Dni").val(data.dni);
                            $("#Career").val(data.career);
                            questionnaire.init(currentValue);
                        },
                        complete: function () {                    
                            $("#send_requeriments").css('display', 'inline-block');     
                            mApp.unblock("#rendering");
                        }

                    });
           
                } else {
                    $("#rendering").css('display', 'none');
                    $("#send_requeriments").css('display', 'none');
                }
            
            });
        },
        general: function () {
            

      
        },
        init: function () {
            $(document).on('change', '.custom-file-input', function (event) {
    //            $("#DocumentFiles").valid();
                $(this).next('.custom-file-label').html(event.target.files[0].name);
            });  
            this.students();
            this.general();
        }
    }

    return {
        init: function () {
            //questionnaire.init();
            select2.init();
        }
    };
}();

$(function () {
    index.init();
});