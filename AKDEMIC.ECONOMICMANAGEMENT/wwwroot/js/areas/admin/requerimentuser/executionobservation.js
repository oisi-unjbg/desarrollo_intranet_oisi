var Execution = function () {
    var Id = $("#UserRequirementId").val();
    var endDateOrder = $("#EndDateOrder").val();
    var isSelectionProcessUnit = $("#IsSelectionProcessUnit").val();
    var private = {
        objects: {}
    };

    var disableForm = function () {
        
        $("#type").removeAttr("required");
        $("#type").attr("disabled", true);

        $("#daysTerm").removeAttr("required");
        $("#daysTerm").attr("disabled", true);

        $("#endDatetime").removeAttr("required");
        $("#endDatetime").attr("disabled", true);

        $("#endDatetimeSet").removeAttr("required");
        $("#endDatetimeSet").attr("disabled", true);

        $("#description").removeAttr("required");
        $("#description").attr("disabled", true);

        $("#fileDiv").hide();

    }
    var events = function () {
        private.objects["tbl-files-execute"].on("click", ".download", function () {
            var aid = $(this).data("id");
            $.fileDownload(`/listado-de-requerimientos-de-usuario/descargar-archivo-ejecucion/${Id}`.proto().parseURL(), {
                httpMethod: 'GET', successCallback: function (url) {

                    toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                }
            });


        });
    };

    var validateSelectDate = {
        init: function () {
            var data = [
                {
                    id: 1,
                    text: "Ninguno"
                },
                {
                    id: 2,
                    text: "Ampliación"
                },
                {
                    id: 3,
                    text: "Redución"
                }
            ];

            $('#type').select2({
                data: data
            });
            

            $("#optionDiv").hide();
            $("#optionDiv2").hide();

            $('#type').on('change', function () {
                //$("#type").val("");

                if ($("#type option:selected").val() == 1) {
                    clearModal();
                    $("#daysTerm").removeAttr("required");
                    $("#optionDiv").hide();
                    $("#optionDiv2").hide();
                }

                if ($("#type option:selected").val() == 2) {
                    clearModal();
                    $("#daysTerm").attr("required");
                    $("#optionDiv").show();
                    $("#optionDiv2").show();
                }

                if ($("#type option:selected").val() == 3) {
                    clearModal();
                    $("#daysTerm").attr("required");
                    $("#optionDiv").show();
                    $("#optionDiv2").show();
                }

            });

        }
    };

    var form = {
        init: function () {

            $("#edit-execution-observation-form").validate({
                submitHandler: function (form) {
                    $(form).find('button[type=submit]').addLoader();
                    var formData = new FormData($(form)[0]);

                    $("#edit-execution-observation-form input").attr("disabled", true);
                    $("#edit-execution-observation-form select").attr("disabled", true);
                    $("#edit-execution-observation-form textarea").attr("disabled", true);
                    $.ajax({
                        url: `/listado-de-requerimientos-de-usuario/editar-observacion-ejecucion`.proto().parseURL(),
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    }).done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        window.location.href = `/listado-de-requerimientos-de-usuario`.proto().parseURL();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $(".m-alert__text").html(error.responseText);
                        else $(".m-alert__text").html("Ocurrió un problema subiendo el documento. Revise el formato.");

                    }).always(function () {
                        $("#edit-execution-observation-form input").attr("disabled", false);
                        $("#edit-execution-observation-form select").attr("disabled", false);
                        $("#edit-execution-observation-form textarea").attr("disabled", false);
                        $(form).find('button[type=submit]').removeLoader();
                    });
                }
            });

        }
    }

    var term = {
        init: function () {
            $("#daysTerm").on('keyup', function () {
                if ($("#type option:selected").val() == 2) {
                    startdate = endDateOrder;
                    var new_date = moment(startdate, "DD/MM/YYYY").add('days', parseInt($("#daysTerm").val()));
                    var day = new_date.format('DD');
                    var month = new_date.format('MM');
                    var year = new_date.format('YYYY');
                    $('#endDatetime').val(new_date.format("DD/MM/YYYY"));
                    $('#endDatetimeSet').val(new_date.format("DD/MM/YYYY"));
                }

                if ($("#type option:selected").val() == 3) {
                    startdate = endDateOrder;
                    var new_date = moment(startdate, "DD/MM/YYYY").subtract('days', parseInt($("#daysTerm").val()));
                    var day = new_date.format('DD');
                    var month = new_date.format('MM');
                    var year = new_date.format('YYYY');
                    $('#endDatetime').val(new_date.format("DD/MM/YYYY"));
                    $('#endDatetimeSet').val(new_date.format("DD/MM/YYYY"));
                }

            });
        }
    }

    var getExecute = function () {
        $("#endDatetime").attr("disabled", false);
        $.ajax({
            type: 'GET',
            url: `/listado-de-requerimientos-de-usuario/obtener-observacion-ejecucion/${Id}`.proto().parseURL()
        }).done(function (data) {

            if (data != "") {

                $("#type").val(data.type).trigger("change");

                $("#description").val(data.description);

                $("#daysTerm").val(data.day);

                $("#endDatetime").val(data.endDatetime);
                $("#endDatetimeSet").val(data.endDatetime);

                $("#endDatetime").attr("disabled", true);
            }
            else {
                $("#endDatetime").attr("disabled", true);
                clearModal();
            }

            if (isSelectionProcessUnit)
                disableForm();

        });

    }

    var options = {
        columnDefs: [
            { "orderable": false, "targets": [1] }
        ],
        ajax: {
            type: "GET",
            url: `/listado-de-requerimientos-de-usuario/listar-archivos-observation/${Id}`.proto().parseURL()
        },
        columns: [

            { data: "urlFile" },

            {
                data: null,
                render: function (data, type, row, meta) {
                    return `<button type="button" class="btn btn-secondary btn-sm download" data-id="${data.id}" > <i class="flaticon-download"></i> </button>`;
                }
            }
        ]
    };


    var clearModal = function () {

        $("#daysTerm").val("");
        $("#endDatetime").val("");
        $("#endDatetimeSet").val("");

    };

    var dataTable = {
        init: function () {
            private.objects["tbl-files-execute"] = $("#tbl-files-execute").DataTable(options);
            events();
        }
    };

    return {
        init: function () {
            getExecute();
            validateSelectDate.init();
            term.init();
            form.init();
            dataTable.init();
        }
    };
}();
$(function () {
    Execution.init();
});