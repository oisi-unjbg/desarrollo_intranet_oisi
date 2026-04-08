var historicalDoctor = function () {
    var datatable = null;

    var options = {
        data: {
            source: {
                read: {
                    method: "GET",
                    url: `/topico/citas-referidos/get`.proto().parseURL()
                }
            }
        },
        columns: [
            {
                field: 'code',
                title: 'Código',
                width: 70
            },
            {
                field: 'name',
                title: 'Nombre',
                width: 150
            },
            {
                field: 'email',
                title: 'Correo Electrónico',
                width: 150
            },

            {
                field: 'dateReffered',
                title: 'Fecha',
                width: 150
            },

            {
                field: "options",
                title: "Opciones",
                width: 200,
                sortable: false,
                filterable: false,
                template: function (row) {
                    var tmp = "";
                    tmp += `<button data-id="${row.id}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-attend"`;
                    tmp += `<span><i class="la la-edit"></i><span>Agendar Cita</span></span></button> `;
                    tmp += `<button type="button" data-id="${row.id}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-detail2"`;
                    tmp += `<span><i class="la la-eye"></i><span>Detalle</span></span></button> `;
                    //tmp += `<button data-id="${row.pid}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-constacy">`;
                    //tmp += `<span><i class="la la-file-pdf-o"></i><span>Constancia</span></span></button>`;
                    return tmp;

                }
            }
        ]
    }
    var loadDatatable = function () {

        if (datatable !== null) {
            datatable.destroy();
            datatable = null;
        }

        datatable = $(".m-datatable").mDatatable(options);

        datatable.on('click', '.btn-detail', function () {
            var pid = $(this).data("id");
            mApp.block(".m-portlet", { type: "loader", message: "Cargando..." });
            location.href = `/topico/historial-de-citas/consulta/${pid}`.proto().parseURL();
        });

        datatable.on('click', '.btn-attend', function () {
            var id = $(this).data("id");
            form.attend.show(id);
        });
        datatable.on('click', '.btn-detail2', function () {
            var id = $(this).data("id");
            form.detail.show(id);
        });
    }


    var form = {
        attend: {
            show: function (id) {
                mApp.blockPage();
                $("#attend-modal").modal("show");
                $.ajax({
                    url: `/topico/citas-referidos/${id}/cita-referidas/get`.proto().parseURL()
                }).always(function () {
                    mApp.unblockPage();
                }).done(function (result) {
                    $("#AppoimentRefferedId").val(id);
                    $("#StudentId").val(result.student);
                    $("#StudentId").prop("disabled", true);
                    //$("#send-modal").modal("show");
                }).fail(function () {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                });
            },
            submit: function (formElement) {
                var data = $(formElement).serialize();
                $(formElement).find("button[type='submit']").addLoader();
                $(formElement).find("select").prop("disabled", true);
                $.ajax({
                    data: data,
                    type: "POST",
                    url: ("/topico/citas-referidos/cita-referidas/post").proto().parseURL(),
                })
                    .always(function () {
                        $(formElement).find("button[type='submit']").removeLoader();
                        $(formElement).find("select").prop("disabled", false);
                    })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        form.attend.reset();

                        datatable.reload();

                        $("#attend-modal").modal("hide");
                    })
                    .fail(function (e) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (e.responseText != null) $("#send-msg-txt").html(e.responseText);
                        else $("#send-msg-txt").html(_app.constants.ajax.message.error);


                        $("#send-msg").removeClass("alert-warning");
                        $("#send-msg").addClass("alert-danger");


                        $("#send-msg").removeClass("m--hide").show();


                    });
            },
            reset: function () {
                let saveId = $("#AppoimentRefferedId").val();
                $("#send-msg").addClass("m--hide").hide();
                $("#AppoimentRefferedId").val(saveId).trigger("change");
            }
        },
        detail:
        {
            show: function (id) {
                mApp.blockPage();
                $("#detail-modal").modal("show");
                $.ajax({
                    url: `/topico/citas-referidos/${id}/cita-referidas/get`.proto().parseURL()
                }).always(function () {
                    mApp.unblockPage();
                }).done(function (result) {
                    $("#NameUserReffered").val(result.nameUserReffered);
                    $("#Doctor").val(result.doctor);
                    $("#DateReffered").val(result.dateReffered);
                    $("#StudentName").val(result.student);
                    $("#Observation").val(result.observation);
                }).fail(function () {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                });
            },
        }
    };

    var events = {
        init: function () {

            $("#attend-modal").on("hidden.bs.modal", function () {
                form.attend.destroy();
            });

            $("#detail-modal").on("hidden.bs.modal", function () {
            });
        }
    };

    var validate = {
        init: function () {
            sendForm = $("#attend-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.attend.submit(formElement);
                }
            });
        }
    };

    var Personalized = function () {

        $("#DateMedicalCare").datepicker();
        $("#DateMedicalCare2").datepicker();

        $("#TimeMedicalCare").timepicker();
        $("#TimeMedicalCare2").timepicker();  

    }
    return {
        load: function () {
            loadDatatable();
            Personalized();
            validate.init();
            events.init();
        }
    }
}();

$(function () {
    historicalDoctor.load();
})