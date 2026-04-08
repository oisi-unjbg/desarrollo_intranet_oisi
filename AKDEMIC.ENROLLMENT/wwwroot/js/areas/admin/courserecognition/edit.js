var InitApp = function () {
    var i = 0;
    var datatable = {
        courses: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                lengthChange: false,
                //pageLength: 50,
                paging: false,
                ajax: {
                    url: `/admin/convalidaciones/historial/editar/${$("#Id").val()}/get`.proto().parseURL(),
                    type: "GET",
                    dataSrc: ""
                },
                columns: [
                    {
                        title: " ",
                        data: null,
                        orderable: false,
                        width: "50px",
                        render: function (data) {
                            //if (data.validated === true) {
                            return '<label class="m-checkbox m-checkbox--single m-checkbox--solid m-checkbox--brand"><input type="checkbox" name="Course" checked value="' + data.id + '"/><span></span></label>';
                            //}
                            //return '<label class="m-checkbox m-checkbox--single m-checkbox--solid m-checkbox--brand"><input type="checkbox" name="Course" value="' + data.id + '"/><span></span></label>';
                        }
                    },
                    {
                        title: "Código",
                        data: "code"
                    },
                    {
                        title: "Curso",
                        data: "course"
                    },
                    {
                        title: "Periodo",
                        data: "term"
                    },
                    //{
                    //    title: "Nota",
                    //    data: null,
                    //    render: function (data) {
                    //        if (data.validated === true && data.grade <= 0) return "<span>Convalidado</span>";
                    //        else if (data.validated === true) return `<span>${data.grade}-C</span>`;
                    //        else return `<span>${data.grade}</span>`;
                    //    }
                    //},
                    {
                        title: "Cred.",
                        data: "credits"
                    },
                    {
                        title: "Nota (Opcional)",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var tmp = "<input data-id='" + data.id + "' data-academichistoryid='" + data.id + "' type='hidden' class='" + data.id + "_input_validated' name='input_validated_" + i + "' value='true'></input>";
                            tmp += `<input id="${data.id}_old_grade" value="${data.grade}" type='hidden'/>`;
                            //if (data.validated === true) {
                            tmp += "<input data-id='" + data.id + "' type='text' class='m-input form-control-md form-control " + data.id + " input_qualifications' name='input_qualifications_" + i + "' value='" + data.grade + "'></input>";
                            //} else {
                            //    tmp += "<input disabled data-id='" + data.id + "' type='text' class='m-input form-control-md form-control " + data.id + " input_qualifications' name='input_qualifications_" + i + "' value='" + data.grade + "'></input>";
                            //}
                            i++;
                            return tmp;
                        }
                    }
                ]
            },
            events: {
                onChecked: function () {
                    $("#form-validate").on("change", "[name='Course']", function () {
                        var value = $(this).val();
                        var oldGrade = $(`#${value}_old_grade`).val();

                        if ($(this).is(':checked')) {
                            if (oldGrade > 0) $("." + value).prop("disabled", false).val(oldGrade);
                            else $("." + value).prop("disabled", false).val("");                            
                        } else {
                            if (oldGrade > 0) $("." + value).prop("disabled", true).val(`${oldGrade} - REMOVER NOTA`).trigger("keyup");
                            else
                                $("." + value).prop("disabled", true).val("REMOVER NOTA").trigger("keyup");
                        }
                    });
                },
                onKeyDown: function () {
                    $("#form-validate").on("keydown", ".input_qualifications", function (e) {
                        if ((e.keyCode >= 48 && e.keyCode <= 57) || (e.keyCode >= 96 && e.keyCode <= 105) || e.keyCode === 8) {
                            return true;
                        } else {
                            return false;
                        }
                    });
                },
                onDrawTable: function () {
                    $('#course_table').on('draw.dt', function () {
                        $(".input_qualifications").each(function () {
                            $(this).rules('add', {
                                isQualification: true
                            });
                        });
                    });
                },
                init: function () {
                    this.onChecked();
                    this.onKeyDown();
                    this.onDrawTable();
                }
            },
            init: function () {
                datatable.courses.object = $("#course_table").DataTable(datatable.courses.options);
                this.events.init();
            }
        },
    };

    var datepicker = {
        init: function () {
            $("#ResolutionDate").datepicker().on("change", function () {
                $(this).valid();
            });
        }
    };

    var validate = {
        init: function () {
            $("#form-validate").validate({
                submitHandler: function (formElement, e) {
                    var check = false;
                    $('input[type=checkbox]').each(function () {
                        if (this.checked) {
                            check = true;
                        }
                    });

                    e.preventDefault();

                    $("#button_submit").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                    var formData = new FormData($(formElement)[0]);
                    var i = 0;
                    formData.append(`StudentId`, $("#Id").val());

                    $('input[type=checkbox]').each(function () {
                        var value = $(this).val();
                        var hidden = $("." + value + "_input_validated").val();
                        var academichistory = $("." + value + "_input_validated").data("academichistoryid");
                        if (!this.checked && hidden === "true") {//estaba convalidado pero ya no (para eliminar)
                            formData.append(`Courses[${i}].Id`, value);
                            formData.append(`Courses[${i}].Action`, 3);
                            formData.append(`Courses[${i}].AcademicHistoryId`, academichistory);
                            i++;
                        }
                        if (this.checked) {//para modificar o crear nuevas convalidaciones
                            var action = 0;
                            if (hidden === "true")
                                action = 2;
                            else
                                action = 1;

                            var qualification = $("." + value).val();
                            formData.append(`Courses[${i}].Id`, value);
                            formData.append(`Courses[${i}].Action`, action);
                            formData.append(`Courses[${i}].Qualification`, qualification);
                            formData.append(`Courses[${i}].AcademicHistoryId`, academichistory);
                            i++;
                        }
                    });

                    $.ajax({
                        url: "/admin/convalidaciones/historial/editar",
                        type: "post",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function (result) {
                            window.location.href = "/admin/convalidaciones/detalle/" + result;
                        })
                        .fail(function (e) {
                            toastr.error("Error al convalidar los cursos.", "Error!");
                        }).
                        always(function () {
                            $("#button_submit").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                        });
                }
            });
        }
    };

    return {
        init: function () {
            datepicker.init();

            datatable.courses.init();
            //datatable.history.init();

            validate.init();
        }
    };
}();

$(function () {
    InitApp.init();
});
