var index = function () {

    var datatable = {
        object: null,
        options: {
            ajax: {
                url: `/tesoreria/emision-sunat/get`.proto().parseURL(),
                type: "GET",
                data: function (data) {
                    data.amount = $("#amount").val();
                    data.start = $("#startDate").val();
                    data.end = $("#endDate").val();
                }
            },
            columns: [
                {
                    title: "Documento",
                    data: "number"
                },
                {
                    title: "Cliente",
                    data: "client"
                },
                {
                    title: "Fecha",
                    className: "text-right",
                    data: "issueDate"
                },
                {
                    title: "Total",
                    orderable: false,
                    data: "amount",
                    className: "text-right",
                    render: function (data) {
                        return "S/. " + data.toFixed(2);
                    }
                },
                {
                    title: "Tipo",
                    data: "sunatType",
                    render: function (data) {
                        return data;
                    }
                },
                {
                    title: "Documento Elec.",
                    data: "sunatDocument",
                    render: function (data) {
                        if (data == null || data == "") {
                            return `SIN EMITIR`;
                        }

                        return data;
                    }
                },
                {
                    data: null,
                    title: "Opciones",
                    orderable: false,
                    width: "120px",
                    render: function (data) {
                        if (data.sunatDocument == null || data.sunatDocument == "") {
                            return `<button class="btn btn-info btn-sm m-btn m-btn--icon btn-document" data-object="${data.proto().encode()}"><span><i class="la la-edit"></i><span> Emitir </span></span></button>`;
                        }

                        return "-";
                    }
                }
            ]
        },
        reload: function () {
            datatable.object.ajax.reload();
        },
        init: function () {
            datatable.object = $("#data-table").DataTable(datatable.options);

            $('#data-table').on('click', '.btn-document', function (e) {
                var object = $(this).data("object");
                object = object.proto().decode();
                console.log(object);
                form.sendDocument.load(object);
            });
        }
    };

    var datetime = {
        init: function () {
            var t;
            t = mUtil.isRTL() ? { leftArrow: '<i class="la la-angle-right"></i>', rightArrow: '<i class="la la-angle-left"></i>' }
                : { leftArrow: '<i class="la la-angle-left"></i>', rightArrow: '<i class="la la-angle-right"></i>' };
            $("#m_datepicker_5").datepicker({ rtl: mUtil.isRTL(), todayHighlight: !0, templates: t });
        }
    };

    var events = {
        init: function () {
            $("#btn-show").on("click", function () {
                datatable.reload();
            });
        }
    };


    var form = {
        sendDocument: {
            object: $("#document-form").validate({
                submitHandler: function (e) {
                    mApp.block("#document-modal .modal-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.reload();
                        form.edit.clear();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#document-msg-text").html(error.responseText);
                        else $("#document-msg-text").html(_app.constants.ajax.message.error);

                        $("#document-form-alert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#document-modal  .modal-content");
                    });
                }
            }),
            load: function (object) {
                $("#id").val(object.id);
                $("#date").val(object.issueDate);
                $("#document").val(object.number);
                $("#client").val(object.client);
                $("#total").val(object.amount);

                $("#document-modal").modal("toggle");
            },
            clear: function () {
                form.edit.object.resetForm();
            }
        }
    };

    return {
        init: function () {
            datetime.init();
            events.init();
            datatable.init();
        }
    };
}();

$(function () {
    index.init();
});