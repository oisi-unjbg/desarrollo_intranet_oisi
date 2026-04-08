var InitApp = function () {
    var datatable = {
        goal: {
            object: null,
            options: getSimpleDataTableConfiguration({
                processing: true,
                serverSide: true,
                ordering: false,
                scrollX: true,
                url: "/catalogo-metas/get".proto().parseURL(),
                data: function (data) {
                    delete data.columns;
                    data.search = $("#search").val().toUpperCase();
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Meta",
                        data: "secFunc"
                    },
                    {
                        title: "Programa",
                        data: "program"
                    },
                    {
                        title: "ProdPry",
                        data: "prodPry"
                    },
                    {
                        title: "Actividad Obra",
                        data: "actWork"
                    },
                    {
                        title: "Funcion",
                        data: "function"
                    },
                    {
                        title: "Division Funcion",
                        data: "divisionFunc"
                    },
                    {
                        title: "Descripcion",
                        data: "description"
                    },
                    {
                        title: "Año",
                        data: "year"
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
                datatable.goal.object.ajax.reload();
            });
        }

    };

    var form = {
        loadIncome: {
            init: function () {
                $("#uploadGoalsForm").validate({
                    submitHandler: function (e) {
                        $(".m-alert").addClass("m--hide");

                        mApp.block("#uploadGoalsForm");

                        var formData = new FormData($(e)[0]);

                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        }).done(function () {
                            datatable.goal.object.ajax.reload();

                            $("#upload_modal_goals").modal("hide");
                        }).fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "") $("#upload-alert-text").html(error.responseText);
                            else $("#upload-alert-text").html("Ocurrió un problema subiendo el documento. Revise el formato.");

                            $("#upload-alert").removeClass("m--hide").show();
                        }).always(function () {
                            mApp.unblock("#uploadGoalsForm");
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
            datatable.goal.init();
            search.init();
            form.init();
        }
    };
}();

$(function () {
    InitApp.init();
});