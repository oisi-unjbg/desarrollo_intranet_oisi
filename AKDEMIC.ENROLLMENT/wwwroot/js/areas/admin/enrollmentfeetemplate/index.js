var InitApp = function () {

    var datatable = {
        details: {
            object: null,
            data: [],
            options: {
                bInfo: false,
                data: [],
                serverSide: false,
                filter: false,
                paging: false,
                ordering: false,
                //order: [[1, "asc"]],
                columns: [
                    {
                        title: "#",
                        data: null,
                        width: "60px",
                        render: function (data, type, full, meta) {
                            var html = `${data.number}`
                                + `<input name="Details[${meta.row}].Id" hidden value="${data.id}"/>`
                                + `<input name="Details[${meta.row}].Number" hidden value="${data.number}"/>`;
                            return html;
                        }
                    },
                    {
                        title: "F. emisión",
                        data: null,
                        width: "100px",
                        render: function (data, type, full, meta) {
                            var html = `<input name="Details[${meta.row}].IssueDate" value="${data.issueDate}" class="form-control" id="issue-date-${data.number}"/>`;
                            return html;
                        }
                    },
                    {
                        title: "F. vencimiento",
                        data: null,
                        width: "100px",
                        render: function (data, type, full, meta) {
                            var html = `<input name="Details[${meta.row}].DueDate" value="${data.dueDate}" class="form-control" id="due-date-${data.number}"/>`;
                            return html;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#schedule-table").DataTable(this.options);
            },
            add: function (object) {
                var data = this.object.rows().data().toArray();
                data.push(object);

                data.sort(function (a, b) {
                    if (a.orderingDate > b.orderingDate) {
                        return 1;
                    }
                    if (a.orderingDate < b.orderingDate) {
                        return -1;
                    }
                    return 0;
                });

                this.object.clear();
                this.object.rows.add(data).draw();
            },
            reset: function () {
                this.object.clear();
                var data = [];
                this.object.rows.add(data).draw();
            },
            load: function (data) {

                if (this.object == null) {
                    this.init();
                }

                this.object.clear();
                this.object.rows.add(data).draw();
                this.object.columns.adjust().draw();

                $.each(data, function (index, value) {
                    $(`#issue-date-${value.number}`).datepicker({
                        endDate: $(`#due-date-${value.number}`).val()
                    })
                        .on("changeDate", function (e) {
                            console.log(e.date);
                            $(`#due-date-${value.number}`).datepicker("setStartDate", e.date);
                        });

                    $(`#due-date-${value.number}`).datepicker({
                        startDate: $(`#issue-date-${value.number}`).val()
                    })
                        .on("changeDate", function (e) {
                            $(`#issue-date-${value.number}`).datepicker("setEndDate", e.date);
                        });
                });
            }
        }
    };

    var form = {
        schedule: {
            object: $("#schedule-form").validate({
                submitHandler: function (e) {
                    mApp.block("#schedule-modal .modal-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    })
                        .done(function () {
                            $(".m-alert").addClass("m--hide");
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                            var number = $("#fee-count").val();
                            events.loadFee(number);
                        })
                        .fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "") $("#schedule-alert-text").html(error.responseText);
                            else $("#schedule-alert-text").html(_app.constants.ajax.message.error);
                            $("#schedule-alert").removeClass("m--hide").show();
                        })
                        .always(function () {
                            mApp.unblock("#schedule-modal .modal-content");
                        });
                }
            }),
            clear: function () {
                this.object.resetForm();
                datatable.details.reset();
            },
            init: function () {
            }
        },
        init: function () {
            form.schedule.init();
        }
    };

    var events = {
        init: function () {
            $(".btn-fee-count").click(function () {
                var number = $(this).data("count");
                events.loadFee(number);
            });

            $("#btn-cancel").click(function () {
                $("#info-message").removeClass("m--hide");
                $("#schedule-form").addClass("m--hide");

                form.schedule.clear();
            });

            $("#btn-publish").on("click", function (e) {
                events.publishTemplate();
            });
        },
        loadFee: function (number) {
            mApp.block(".m-content");

            $.ajax({
                url: `/admin/plantilla-cuotas/get-template`.proto().parseURL(),
                type: "GET",
                data: {
                    feeCount: number,
                }
            })
                .done(function (data) {
                    $(".m-alert").addClass("m--hide");
                    $("#info-message").addClass("m--hide");

                    var text = `${number}`;
                    if (number == 1)
                        text += " cuota";
                    else text += " cuotas";
                    $(".schedule-fee-count").text(text);

                    $("#schedule-form").removeClass("m--hide");

                    $("#fee-count").val(data.feeCount);
                    datatable.details.load(data.details);
                })
                .fail(function (error) {
                    if (error.responseText !== null && error.responseText !== "") $("#create-alert-text").html(error.responseText);
                    else $("#create-alert-text").html(_app.constants.ajax.message.error);
                    $("#create-alert").removeClass("m--hide").show();
                })
                .always(function () {
                    mApp.unblock(".m-content");
                });
        },
        publishTemplate: function () {
            swal({
                title: "Publicar plantilla",
                text: "Se generará el cronograma de pago para el número de cuotas seleccionadas en todas las escalas que aun no lo hayan configurado",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Generar",
                confirmButtonClass: "btn btn-success m-btn m-btn--custom",
                cancelButtonText: "Cancelar",
                showLoaderOnConfirm: true,
                preConfirm: () => {
                    return new Promise((resolve) => {
                        $.ajax({
                            url: `/admin/plantilla-cuotas/publicar`.proto().parseURL(),
                            type: "POST",
                            data: {
                                feeCount: $("#fee-count").val()
                            }
                        })
                            .done(function () {
                                swal({
                                    title: "Cronogramas generados",
                                    text: "Se han generado los cronogramas de pagos satisfactoriamente",
                                    type: "success",
                                    confirmButtonText: "Entendido"
                                });
                            })
                            .fail(function (e) {
                                if (e.responseText !== null && e.responseText !== "")
                                    swal({
                                        title: "Generación fallida",
                                        text: e.responseText,
                                        type: "error",
                                        confirmButtonText: "Entendido"
                                    });
                                else {
                                    swal.close();
                                    toastr.error(_app.constants.toastr.message.error.task, "Error");
                                }
                            });
                    });
                },
                allowOutsideClick: () => !swal.isLoading()
            });

        }
    };

    return {
        init: function () {
            form.init();
            events.init();
        }
    };
}();

$(function () {
    InitApp.init();
});