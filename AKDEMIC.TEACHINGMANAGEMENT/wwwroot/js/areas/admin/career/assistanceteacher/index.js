var TermTable = function () {

    var datatable = {
        object: null,
        options: {
            ajax: {
                url: "/admin/asistencia-docente/get",
                type: "GET",
                data: function (data) {
                    delete data.columns;
                    data.searchValue = $("#search").val();
                }
            },
            columns: [
                {
                    data: "fullName",
                    title: "Profesor"
                },
                {
                    data: "userName",
                    title : "Usuario"
                },
                {
                    data: "startDate",
                    title : "Hora Entrada"
                },
                {
                    data: "endDate",
                    title : "Hora de Salida"
                },
                {
                    data: null,
                    title: "Estado",
                    render: function (row) {
                        var tpm = `<select ${(row.startDate !== null || row.isAbsent)?"disabled":""} class='form-control select_teacher_assistance'>`;
                        tpm += `<option value='1' ${(row.startDate !== null && !row.isAbsent && !row.isLate) ? "selected" : ""}>Asistió</option>`;
                        tpm += `<option value='3' ${(row.startDate === null && row.isAbsent) ? "selected" : ""}>Ausente</option>`;
                        tpm += `<option value='4' ${(row.startDate !== null && row.isLate)?"selected":""}>Tardanza</option>`;
                        tpm += `</select>`;

                        return tpm;
                    }
                },
                {
                    data: null,
                    title: "Opciones",
                    render: function (row) {
                        var tpm = ``;
                        if (row.isAbsent) {
                            tpm += "Usuario Ausente";
                        } else if (row.endDate === null) {
                            tpm += `<button class='btn btn-info btn-sm m-btn m-btn--icon register' data-id='${row.id}'>${(row.startDate === "" || row.startDate === null) ? 'Registrar Entrada' : 'Registrar Salida'}</button>`;
                        } else {
                            tpm += "-";
                        }
                        return tpm;
                    }
                }
            ]
        },
        reload: function () {
            datatable.object.ajax.reload();
        },
        init: function () {
            datatable.object = $("#ajax_data").DataTable(datatable.options);
        }
    };

    var events = {
        onExportExcel: function () {
            $(".btn-excel").on('click', function (e) {
                e.preventDefault();
                var $btn = $(this);
                $btn.addLoader();
                $.fileDownload(`/admin/asistencia-docente/exportar-excel`.proto().parseURL(), {
                    httpMethod: 'GET', successCallback: function (url) {
                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                    },
                    failCallback: function (responseHtml, url) {
                        toastr.error("", "Error");
                    }
                });
                $btn.removeLoader();
            });
        },
        onExportPDF: function () {
            $(".btn-pdf").on('click', function (e) {
                e.preventDefault();
                var $btn = $(this);
                $btn.addLoader();
                $.fileDownload(`/admin/asistencia-docente/exportar-pdf`.proto().parseURL(), {
                    httpMethod: 'GET', successCallback: function (url) {
                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                    },
                    failCallback: function (responseHtml, url) {
                        toastr.error("", "Error");
                    }
                });
                $btn.removeLoader();
            });
        },
        onConsolidatedReport: {
            validate: function () {
                $("#form_consolidated_report").validate({
                    submitHandler: function (formElement, e) {
                        var sdt = $("#form_consolidated_report").find("[name='startDate']").val();
                        var edt = $("#form_consolidated_report").find("[name='endDate']").val();
                        e.preventDefault();
                        var $btn = $(this);
                        $btn.addLoader();
                        $.fileDownload(`/admin/asistencia-docente/obtener-consolidado?dateTime=${sdt}&endDate=${edt}`.proto().parseURL(), {
                            httpMethod: 'GET', successCallback: function (url) {
                                toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                            },
                            failCallback: function (responseHtml, url) {
                                toastr.error("Error al obtener el reporte.", "Error");
                            }
                        });
                        $btn.removeLoader();
                    }
                });
            },
            init: function () {
                this.validate();
            }
        },
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.reload();
            });
        },
        init: function () {
            this.onExportExcel();
            this.onExportPDF();
            this.onSearch();
            this.onConsolidatedReport.init();
        }
    };

    var registerTeacherAssist = function (id,value) {

        $.ajax({
            url: "/admin/asistencia-docente/register/post",
            type: "POST",
            data: {
                userId : id,
                status: value
            },
            success: function () {
                datatable.reload();
                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
            },
            error: function () {
                toastr.error("Error al registrar la asitencia del docente", _app.constants.toastr.title.error);
            }
        });
    };

    return {
        init: function () {
            datatable.init();
            events.init();

            $("#ajax_data")
                .on("click", ".register", function () {
                    $(this).addLoader();
                    var userId = $(this).data("id");
                    var value = $(this).parent().parent().find(".select_teacher_assistance").val();
                    registerTeacherAssist(userId, value);
                })
                .on("click", ".edit", function () {
                    var id = $(this).data("id");
                    loadTermData(id);
                });

        },
        reloadTable: function () {
            datatable.reload();
        }
    };
}();

var DefaultAjaxFunctions = function () {
    var beginAjaxCall = function () {
        $(".btn-submit").each(function (index, element) {
            $(this).addLoader();
        });
    };
    var endAjaxCall = function () {
        $(".btn-submit").each(function (index, element) {
            $(this).removeLoader();
        });
    };
    var ajaxSuccess = function () {
        //$("#create_modal").modal("hide");
        //$("#edit_modal").modal("hide");
        TermTable.reloadTable();

        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
    };
    var createFailure = function (e) {
        if (e.responseText !== null && e.responseText !== "") $("#create_msg_txt").html(e.responseText);
        else $("#create_msg_txt").html(_app.constant.ajax.message.error);

        $("#create_msg").removeClass("m--hide").show();
    };
    var editFailure = function (e) {
        if (e.responseText !== null && e.responseText !== "") $("#edit_msg_txt").html(e.responseText);
        else $("#edit_msg_txt").html("asdasd");

        $("#edit_msg").removeClass("m--hide").show();
    };

    return {
        beginAjaxCall: function () {
            beginAjaxCall();
        },
        endAjaxCall: function () {
            endAjaxCall();
        },
        ajaxSuccess: function () {
            ajaxSuccess();
        },
        createFailure: function (e) {
            createFailure(e);
        },
        editFailure: function (e) {
            editFailure(e);
        }
    };
}();
 
var Assistance = function () {
    var formValidate;

    var form = {
        submit: function (formElement) {
            var formData = new FormData($(formElement).get(0));
            $("#assistance input").attr("disabled", true);
            $("#btnSave").addLoader();
            $(".custom-file").append("<div id='space-bar' class='m--space-10'></div><div class='progress m-progress--sm'><div class='progress-bar progress-bar-striped progress-bar-animated m--bg-primary' role='progressbar'></div></div>");
            $(".progress-bar").width("0%");
            $.ajax({
                data: formData,
                type: "POST",
                contentType: false,
                processData: false,
                url: $(formElement).attr("action"),
                // this part is progress bar
                xhr: function () {
                    var xhr = new window.XMLHttpRequest();
                    xhr.upload.onprogress = function (evt) {
                        if (evt.lengthComputable) {
                            var percentComplete = evt.loaded / evt.total;
                            percentComplete = parseInt(percentComplete * 100);
                            $(".progress-bar").width(percentComplete + "%");
                        }
                    };
                    return xhr;
                }
                }).always(function () {
                    $("#assistance input").attr("disabled", false);
                    $("#btnSave").removeLoader();
                    $(".progress").empty().remove();
                    $("#space-bar").remove();
                })
                .done(function (result) {
                    $("#assistance").resetForm();
                    $("#input-file").next().html('');
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                })
                .fail(function (e) {
                    toastr.error(e.responseText, "Error al procesar.");
                    if (e.responseText != null) $("#alert-text").html(e.responseText);
                    else $("#alert-text").html(_app.constants.toastr.message.error.task);
                    $("#m-form_alert").removeClass("m--hide").show();
                    mApp.scrollTop();
                });
        }
    };

    var events = {
        init: function () {
            $("#input-file").on('change', function () {
                let fileName = $(this).val();
                $(this).next().next().html(fileName);
            });


        }
    };

    var select2 = {
        init: function () {
            $("[name='formatType']").select2({
                placeholder: "Seleccionar formato..",
                minimumResultsForSearch: -1
            });
        }
    };

    var datepicker = {
        init: function () {
            $(".input-datepicker").datepicker({
                endDate: '+0d',
                clearBtn: false,
                orientation: "bottom",
                format: _app.constants.formats.datetimepicker
            });
        }
    };

    var validate = {
        init: function () {
            formValidate = $("#assistance").validate({
                submitHandler: function (formElement) {
                    form.submit(formElement);
                }
            });
        }
    };

    return {
        init: function () {
            validate.init();
            events.init();
            select2.init();
            datepicker.init();
        }
    };
}(); 

jQuery(document).ready(function () {
    TermTable.init();
    Assistance.init();
});