
var InitApp = function () {
    var datatable = {
        payments: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/registro-de-deudas/get".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "documentSerie",
                        title: "Serie"
                    },
                    {
                        data: "documentNumber",
                        title: "Número"
                    },
                    {
                        data: "concept",
                        title: "Concepto"
                    },
                    {
                        data: "amount",
                        title: "Monto Total",
                        className: "text-right",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var events = {
        init: function () {
            $("#add-debt").on("click", function () {
                $("#cDocumentSerie").val('');
                $("#cDocumentNumber").val('');
                $("#cConcept").val('');
                $("#cCommentary").val('');
                $("#cAmount").val('');
            });

            $("#search").doneTyping(function () {
                datatable.payments.reload();
            });
        }
    };

    var forms = {
        create: {
            init: function () {
                $("#createForm").validate({
                    submitHandler: function (form, e) {
                        e.preventDefault();
                        mApp.block(form);

                        $.ajax({
                            url: $(form).attr("action"),
                            type: "POST",
                            data: $(form).serialize()
                        }).done(function () {
                            $(".modal").modal("hide");
                            $(".m-alert").addClass("m--hide");

                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            datatable.payments.reload();
                            //form.create.clear();
                        }).fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "") $("#create-form-alert-txt").html(error.responseText);
                            else $("#create-form-alert-txt").html(_app.constants.ajax.message.error);

                            $("#create-form-alert").removeClass("m--hide").show();
                        }).always(function () {
                            mApp.unblock(form);
                        });
                    }
                });
            }
        },
        init: function () {
            forms.create.init();
        }
    };

    return {
        init: function () {
            datatable.payments.init();
            forms.init();
            events.init();

            $("#cDocumentSerie").inputmask({ mask: "9", repeat: 4, greedy: !1 });
            $("#cDocumentNumber").inputmask({ mask: "9", repeat: 7, greedy: !1 });
        }
    };
}();

$(function () {
    InitApp.init();
})