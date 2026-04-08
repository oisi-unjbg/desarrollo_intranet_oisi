var SimulationSubjectTable = function () {
    var array = [];
    var Source_consult_reason = [];
    var id = "#psychologytestquestion-datatable";
    var datatable;

    var options = {
        data: {
            type: "local",
            source: Source_consult_reason
        },
        columns: [
            {
                field: 'fullname',
                title: 'Nombres y Apellidos'
            },
            {
                field: 'dni',
                title: 'DNI'
            },
            {
                field: 'phone',
                title: 'Celular'
            },
            {
                field: 'comment',
                title: 'Comentario'
            },
            {
                field: "options",
                title: "Opciones",
                template: function (row, index) {
                    var tmp = `<button data-index="${index}" type="button" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete-user"<span><i class="la la-trash"> </i> </span> Eliminar </span></span></button>`
                    return tmp;

                }

            }
        ]
    }  ;

    var events = {
        init: function () {
            datatable.on("click",
                ".btn-delete-user",
                function () {
                    var index = $(this).data("index");
                    array.splice(index, 1);  
                    datatable.originalDataSet = array;
                    datatable.reload();
                }); 
        }

    };

    var modal = {
        initAdd: function () {
            $(".alumno").on("click",
                function () {
                    //$.ajax({
                    //    type: "GET",
                    //    url: "/welfare/campania/student".proto().parseURL()
                    //}).done(function (result) {
                    //    $("#StudentSelect").select2({
                    //        data: result.items,
                    //        placeholder: "Seleccione el alumno",
                    //        allowClear: true
                    //    });
                    //    $("#StudentSelect").val(null).trigger("change");
                    //    });

                    $('#StudentSelect').select2({
                        allowClear: true,
                        placeholder: "Buscar..",
                        ajax: {
                            type: 'GET',
                            url: ("/alumnosv2/get").proto().parseURL(),
                            delay: 1000,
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
                    $("#StudentSelect").val(null).trigger("change");
                    $("#add_student_modal").modal("show");
                });

            

            $(".alumno-externo").on("click",
                function () {
                    $("#add_student_extern_modal").modal("show");
                });

            $(".btn-add").on("click", function () {
                var studentId = $("#StudentSelect").val();
                $.ajax({
                    type: "GET",
                    url: `/welfare/campania/obtener-alumno/${studentId}`,
                    success: function (data) {
                        array.push({
                            fullname: data.fullName,
                            comment: $("#comment").val(),
                            dni: data.dni,
                            phone: data.phone,
                            GuIdStudent: $("#StudentSelect").val(),
                            type: 1
                        });
                        datatable.originalDataSet = array;
                        datatable.reload();
                        $("#add_student_modal").modal("hide");
                    },
                    complete: function () {
                        $("#comment").val("");
                    }
                })
               
            });

            $(".btn-addExternal").on("click", function () {
                array.push({
                    fullname: $("#studentexternal").val(),
                    comment: $("#comment2").val(),
                    dni: $("#dni").val(),
                    phone: $("#phone").val(),
                    type: 2
                });
                datatable.originalDataSet = array;
                datatable.reload();
                $("#comment2").val("");
                $("#dni").val("");
                $("#phone").val("");
                $("#add_student_extern_modal").modal("hide");
                
            });

            //$("#StudentSelect").on("change", function () {
            //    var vl = $(this).val();
                
            //    $.ajax({
            //        type: "GET",
            //        url: `/welfare/campania/studentselect/${vl}`.proto().parseURL()
            //    }).done(function (result) {
            //        console.log(result);
            //        $("#cicleu").val(result.cicle);
            //        $("#facultyu").val(result.faculty);
            //        $("#codeu").val(result.code);
            //        $("#namestudenthidden").val(result.fullname);
            //    });
            //});

            $("#add-form").validate({
                submitHandler: function (formElement, e) {
                    $("#btnSave").addLoader();
                    e.preventDefault();
                    var form = $(formElement).serializeArray();
                    form.push({ name: "Participants", value: JSON.stringify(array)})
                    $.ajax({
                        url: $(formElement).attr("action"),
                        type: "POST",
                        data: $.param(form),
                        success: function () {
                            swal({
                                type: "success",
                                title: "Completado",
                                text: "La campaña ha sido creada con éxito",
                                confirmButtonText: "Excelente"
                            }).then(function () {
                                datatable.reload();
                                $("#add_student_modal").modal("hide");
                                $("#add_student_extern_modal").modal("hide");
                                location.href = "/welfare/campania".proto().parseURL()
                            });
                        },
                        error: function (result) {
                            swal({
                                type: "error",
                                title: "Error",
                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                confirmButtonText: "Entendido",
                                text: result.responseText
                            });
                            $("#btnSave").removeLoader();
                        }
                    });
                }
            });
        }
    };

    var select = {
        init: function () {
            $.ajax({
                type: "GET",
                url: "/welfare/campania/encargados".proto().parseURL()
            }).done(function(result) {
                $("#userrole").select2({
                    data: result.items
                });
            });


        }
    }

    var dates = {
        init: function () {
            $("#DateInitTime").datetimepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datetimepicker
            });
            $("#DateFinishTime").datetimepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datetimepicker
            });
        }
    }
  
    return {
        init: function () {
            datatable = $(id).mDatatable(options);
            events.init();
            select.init();
            dates.init();
            modal.initAdd();
        },
        reload: function () {
            datatable.reload();

        }
    }
}();

$(function () {
    SimulationSubjectTable.init();
});