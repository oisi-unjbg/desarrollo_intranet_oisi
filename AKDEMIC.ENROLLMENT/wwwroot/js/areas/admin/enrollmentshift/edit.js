var InitApp = function () {

    var datepicker = {
        init: function () {
            $("#ResolutionDate").datepicker({
                endDate: "0d"
            });
        }
    };

    var datetimepicker = {
        init: function () {
            //$("#m_datetimepicker_5").datetimepicker({
            //    format: "dd MM yyyy - HH:ii P",
            //    showMeridian: !0,
            //    todayHighlight: !0,
            //    autoclose: !0,
            //    pickerPosition: "bottom-left"
            //})
            console.log(moment.locale());
            $(".m-input").datetimepicker({
                //autoclose: true,
                //format: "dd/mm/yyyy hh:ii"
                format: "dd/mm/yyyy HH:ii P",
                showMeridian: true,
                //locale: "es",
                locale: moment.locale()
            }).on("dp.change", function (e) {
                console.log("cambio");
                $(this).valid();
            });
        }
    };

    var form = {
        init: function () {
            $("#shiftForm").validate();
        }
    };

    var datatable = {
        object: null,
        options: {
            data: {
                source: {
                    read: {
                        method: "GET",
                        url: `/admin/turno-matricula/get/${$("#EnrollmentShiftId").val()}`.proto().parseURL()
                    }
                }
            },
            sortable: false,
            pagination: false,
            columns: [
                {
                    field: "faculty",
                    title: "Facultad"
                },
                {
                    field: "career",
                    title: "Escuela Profesional"
                },
                {
                    field: "students",
                    title: "Estudiantes",
                    textAlign: "center",
                    width: 100
                },
                {
                    field: "startDatetime",
                    title: "Inicio de matrícula",
                    template: function (row, index) {
                        var date = row.startDatetime !== null ? row.startDatetime : "";
                        return `<div class="form-group m-form__group"> <div class="input-group date"> <input type="text" name="CareerShifts[${index}].StartDateTime" class="form-control m-input bg-white" value="${date}" readonly/> <div class="input-group-append"> <span class="input-group-text"><i class="la la-calendar glyphicon-th"></i></span></div></div></div><input hidden name="CareerShifts[${index}].CareerId" value="${row.id}">`;
                    }
                },
                {
                    field: "endDatetime",
                    title: "Fin de matrícula",
                    template: function (row, index) {
                        var date = row.endDatetime !== null ? row.endDatetime : "";

                        return `<div class="form-group m-form__group"> <div class="input-group date"> <input type="text" name="CareerShifts[${index}].EndDateTime" class="form-control m-input bg-white" value="${date}" readonly/> <div class="input-group-append"> <span class="input-group-text"><i class="la la-calendar glyphicon-th"></i></span></div></div></div>`;
                    }
                }
            ]
        },
        init: function() {
            datatable.object = $(".m-datatable").mDatatable(datatable.options);

            datatable.object.on("m-datatable--on-init", function (e) {
                datetimepicker.init();

                form.init();
            });
        }
    }

    //var form = {
    //    init: function() {
    //        $("#confirmForm").validate({
    //            submitHandler: function(e) {
    //                swal({
    //                    title: "Generación de turnos de matrícula",
    //                    text: "Se procederá a generar los turnos de matrícula en base a las fechas indicadas. Las fechas no podrán ser modificadas posteriormente.",
    //                    type: "warning",
    //                    showCancelButton: true,
    //                    confirmButtonText: "Generar turnos",
    //                    confirmButtonClass: "btn btn-success m-btn m-btn--custom",
    //                    cancelButtonText: "Cancelar",
    //                    showLoaderOnConfirm: true,
    //                    preConfirm: () => {
    //                        return new Promise((resolve) => {
    //                            e.submit();
    //                        });
    //                    },
    //                    allowOutsideClick: () => !swal.isLoading()
    //                });
    //            }
    //        });
    //    }
    //}

    return {
        init: function () {
            datatable.init();
            //form.init();
            datepicker.init();
        }
    }
}();

jQuery(document).ready(function () {
    InitApp.init();
});
