var InitApp = function () {
    var datatable = {
        activity: {
            object: null,
            options: getSimpleDataTableConfiguration({
                processing: true,
                serverSide: true,
                ordering: false,
                scrollX: true,
                url: "/catalogo-actividades/get".proto().parseURL(),
                data: function (data) {
                    delete data.columns;
                    data.search = $("#search").val().toUpperCase();
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Año",
                        data: "year"
                    },
                    {
                        title: "Sección",
                        data: "sectionEjec"
                    },
                    {
                        title: "Tipo",
                        data: "type"
                    },
                    {
                        title: "General",
                        data: "general"
                    },
                    {
                        title: "Nombre",
                        data: "name"
                    },
                    {
                        title: "Grupo",
                        data: "group"
                    },
                    {
                        title: "Status",
                        data: "status"
                    },
                    {
                        title: "Nombre Grupo",
                        data: "nameGroup"
                    },
                    {
                        title: "Nivel",
                        data: "level"
                    },
                    {
                        title: "Typo ppto",
                        data: "typePpto"
                    },
                    {
                        title: "Tipo Uso",
                        data: "typeUse"
                    },
                    {
                        title: "IdActPoi",
                        data: "idActPoi"
                    }
                ]
            }),
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.activity.object.ajax.reload();
            });
        }

    };

    var form = {
        loadIncome: {
            init: function () {
                $("#uploadActivityForm").validate({
                    submitHandler: function (e) {
                        $(".m-alert").addClass("m--hide");

                        mApp.block("#uploadActivityForm");

                        var formData = new FormData($(e)[0]);

                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        }).done(function () {
                            datatable.activity.object.ajax.reload();

                            $("#upload_modal_activities").modal("hide");
                        }).fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "") $("#upload-alert-text").html(error.responseText);
                            else $("#upload-alert-text").html("Ocurrió un problema subiendo el documento. Revise el formato.");

                            $("#upload-alert").removeClass("m--hide").show();
                        }).always(function () {
                            mApp.unblock("#uploadActivityForm");
                        });

                        return false;
                    }
                });
            }
        },
        init: function () {
            this.loadIncome.init();
        }
    };

    return {
        init: function () {
            datatable.activity.init();
            search.init();
            form.init();
        }
    };
}();

$(function () {
    InitApp.init();
});