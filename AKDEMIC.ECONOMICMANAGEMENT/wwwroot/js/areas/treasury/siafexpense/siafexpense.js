var InitApp = function () {
    var datatable = {
        expenses: {
            object: null,
            options: {
                ajax: {
                    url: "/tesoreria/egresos-siaf/comprobantes/get".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        delete data.columns;
                        data.search = "";
                    }
                },
                processing: true,
                serverSide: true,
                ordering: false,
                responsive: false,
                pageLength: 50,
                scrollX: true,
                columns: [
                    {
                        title: "Expediente",
                        data: "record"
                    },
                    {
                        title: "Documento",
                        data: "document"
                    },
                    {
                        title: "Fecha",
                        data: "date"
                    },
                    {
                        title: "Nombre",
                        data: "client"
                    },
                    {
                        title: "Monto",
                        data: "amount",
                        textAlign: "right",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        title: "Docu. A.",
                        data: "documenta"
                    },
                    {
                        title: "Concepto",
                        data: "description"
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

    var form = {
        load: {
            init: function () {
                $("#uploadForm").validate({
                    submitHandler: function (e) {
                        $(".m-alert").addClass("m--hide");

                        mApp.block("#uploadForm");

                        var formData = new FormData($(e)[0]);

                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        }).done(function () {
                            datatable.expenses.reload();

                            $("#upload_modal").modal("hide");
                        }).fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "") $("#upload-alert-text").html(error.responseText);
                            else $("#upload-alert-text").html("Ocurrió un problema subiendo el documento. Revise el formato.");

                            $("#upload-alert").removeClass("m--hide").show();
                        }).always(function () {
                            mApp.unblock("#uploadForm");
                        });

                        return false;
                    }
                });
            }
        },
        init: function () {
            this.load.init();
        }
    };

    return {
        init: function () {
            datatable.expenses.init();
            form.init();
        }
    };
}();

$(function () {
    InitApp.init();
});