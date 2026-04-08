var historicalNutricionist = function () {
    var datatable = null;
    var historyDatatable = null;

    var options = {
        data: {
            source: {
                read: {
                    method: "GET",
                    url: `/nutricion/historial-de-citas/historial`.proto().parseURL()
                }
            }
        },
        search: {
            input: $('#search'),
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
                field: 'date',
                title: 'Fecha',
                width: 150
            },
            {
                field: 'reffered',
                title: 'Referido',
                width: 150,
                template: function (row) {
                    var tmp = "";
                    if (row.reffered) {
                        tmp += `<button data-id="${row.id}" class="btn btn-secundary btn-sm m-btn m-btn--icon btn-historical">`;
                        tmp += `<span><i class="la la-eye"></i><span></span></span></button>`;
                    }
                    else {
                        tmp += `<button data-id="${row.id}" class="btn btn-secundary btn-sm m-btn m-btn--icon btn-referred">`;
                        tmp += `<span><i class="la la-paper-plane"></i><span>Referir</span></span></button>`;
                    }

                    return tmp;

                }
            },
            {
                field: "options",
                title: "Opciones",
                width: 200,
                sortable: false,
                filterable: false,
                template: function (row) {
                    var tmp = "";
                    tmp += `<button data-id="${row.id}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-detail"`;
                    tmp += `<span><i class="la la-eye"> </i> </span> Ver Ficha </span></span></button> `;
                    tmp += `<button data-id="${row.id}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-constacy">`;
                    tmp += `<span><i class="la la-file-pdf-o"></i><span>Constancia</span></span></button>`;
                    if (row.reffered) {
                        tmp += `<button data-id="${row.id}" class="btn btn-secundary btn-sm m-btn m-btn--icon btn-referred">`;
                        tmp += `<span><i class="la la-paper-plane"></i><span>Referir</span></span></button>`;
                    }
                    return tmp;

                }
            }
        ]
    }
    var options3 = {
        responsive: true,
        processing: true,
        serverSide: true,
        order: [[2, 'desc']],
        ajax: {
            url: ""
        },
        columns: [
            { title: "Referido por", data: "referredBy" },
            { title: "Referido a", data: "referredTo" },
            { title: "Fecha", data: "dateReferred" },
            { title: "Observación", data: "observation" }
        ]
    };
    var loadDatatable = function () {        

        if (datatable !== null) {
            datatable.destroy();
            datatable = null;
        }
        
        datatable = $(".m-datatable").mDatatable(options);        

        datatable.on('click', '.btn-detail', function () {
            var id = $(this).data("id");      
            mApp.block(".m-portlet", { type: "loader", message: "Cargando..." });
            location.href = `/nutricion/historial-de-citas/ficha/${id}`.proto().parseURL();
        });

        datatable.on('click', '.btn-constacy', function () {
            var id = $(this).data("id");
            var btn = $(this);
            btn.addLoader();
            $.fileDownload(`/doctor/historial-de-citas/constancia?&id=${id}`.proto().parseURL())
                .always(function () {
                    btn.removeLoader();
                })
                .done(function () {
                    toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                }).fail(function (e) {
                    toastr.error("No cumple los requisitos mínimos para generar la constancia.", _app.constants.toastr.title.error);
                    if (e != null) $("#alert-text").html("No cumple los requisitos mínimos para generar la constancia.");
                    else $("#alert-text").html(_app.constants.toastr.message.error.task);
                    $("#m-form_alert").removeClass("m--hide").show();
                });

        });

        datatable.on('click', '.btn-referred', function () {
            var id = $(this).data("id");
            form.send.show(id);
        });

        datatable.on('click', '.btn-historical', function () {
            var id = $(this).data("id");
            form.historical.show(id);
        });
    }       
    var datatable2 = {
        history: {
            init: function (id) {
                options3.ajax.url = `/doctor/historial-de-citas/historial-referido/get/${id}`.proto().parseURL();
                if (historyDatatable != null) {
                    historyDatatable.destroy();
                }
                else {
                    historyDatatable = $(".history-datatable").DataTable(options3);
                    //this.initEvents();
                }
            },
            reload: function () {
                historyDatatable.ajax.reload();
            },
            destroy: function () {
                historyDatatable.destroy();
                $(".history-datatable").empty();
                historyDatatable = null;
            }
        }
    }
    var form = {
        send: {
            show: function (id) {
                $("#send-modal").modal("show");
                $("#Id").val(id);
            },
            submit: function (formElement) {
                var data = $(formElement).serialize();
                $(formElement).find("button[type='submit']").addLoader();
                $(formElement).find("select").prop("disabled", true);
                $.ajax({
                    data: data,
                    type: "POST",
                    url: `/doctor/historial-de-citas/referido/post`.proto().parseURL()
                })
                    .always(function () {
                        $(formElement).find("button[type='submit']").removeLoader();
                        $(formElement).find("select").prop("disabled", false);
                    })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        form.send.reset();
                        $("#send-modal").modal("hide");
                        datatable.reload();
                    })
                    .fail(function (e) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (e.responseText != null) $("#send-msg-txt").html(e.responseText);
                        else $("#send-msg-txt").html(_app.constants.ajax.message.error);
                        $("#send-msg").removeClass("m--hide").show();
                    });
            },
            reset: function () {
                $("#Id").val();
                $("#send-msg").addClass("m--hide").hide();
                $("#Observation").val();
            }
        },
        historical:
        {
            show: function (id) {
                $("#history-modal").modal("show");
                datatable2.history.init(id);
            }
        }
    };

    var events = {
        init: function () {


            $("#send-modal").on("hidden.bs.modal", function () {
                // form.send.destroy();
            });
            $("#history-modal").on("hidden.bs.modal", function () {
                datatable2.history.destroy();
            });
        }
    };

    var validate = {
        init: function () {
            sendForm = $("#send-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.send.submit(formElement);
                }
            });
        }
    };

    var select2 = {
        init: function () {
            this.userSpecialty.init();
        },
        userSpecialty: {
            init: function () {
                $.ajax({
                    url: "/usuario-especialidades/get".proto().parseURL()
                }).done(function (result) {
                    $("#UserSpecialtiesId").select2({
                        data: result,
                        dropdownParent: $("#send-modal .modal-body")
                    });
                });
            }
        },
    }

    return {
        load: function () {
            loadDatatable();
            select2.init();
            validate.init();
            events.init();                     
        }
    }
}();

$(function () {
    historicalNutricionist.load();    
})