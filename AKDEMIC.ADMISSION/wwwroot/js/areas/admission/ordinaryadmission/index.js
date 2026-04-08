var InitApp = function () {

    var datatable = {
        postulants: {
            object: null,
            options: {
                ajax: {
                    url: "/admision/ordinaria/postulantes/get".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        delete data.columns;
                        data.search = $("#search").val();
                        data.applicationtermId = $("#applicationTermId").val();
                    }
                },
                pageLength: 50,
                columns: [
                    {
                        data: "code",
                        width: 120,
                        title: "Código"
                    },
                    {
                        data: "name",
                        title: "Nombre completo"
                    },
                    {
                        data: "career",
                        title: "Escuela"
                    },
                    {
                        data: "admissionType",
                        title: "Modalidad"
                    },
                    {
                        data: null,
                        title: "Puntaje",
                        width: 80,
                        render: function (row) {
                            if (row.admissionState === 0) return "---";

                            return row.score;
                        }
                    },
                    {
                        data: null,
                        title: "Merito General",
                        width: 80,
                        render: function (row) {
                            if (row.admissionState === 0) return "---";

                            return row.order;
                        }
                    },
                    {
                        data: null,
                        title: "Merito por Escuela",
                        width: 100,
                        render: function (row) {
                            if (row.admissionState === 0) return "---";

                            return row.orderBySchool;
                        }
                    },
                    {
                        data: null,
                        title: "Estado",
                        width: 120,
                        render: function (row) {
                            if (row.admissionState === 1) return '<span class="m-badge m-badge--success m-badge--wide">Admitido</span>';

                            if (row.admissionState === 2) return '<span class="m-badge m-badge--danger m-badge--wide">No admitido</span>';

                            return '<span class="m-badge m-badge--metal m-badge--wide">Pendiente</span>';
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
                $("#ApplicationTermId").val($("#applicationTermId").val());
                
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var select = {
        applicationterm: {
            init: function () {
                $.ajax({
                    url: ("/periodos-admision/get").proto().parseURL()
                }).done(function (data) {

                    $("#applicationTermId").select2({
                        placeholder: "Procesos de admisión",
                        data: data.items,
                        selected: data.selected
                    });

                    datatable.postulants.init();

                    $("#applicationTermId").on("change", function () {
                        datatable.postulants.reload();
                        $("#ApplicationTermId").val($("#applicationTermId").val());
                    });
                });
            }
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.postulants.reload();
            });
        }
    };

    var form = {
        results: {
            init: function () {
                $("#uploadForm").validate({
                    submitHandler: function (e) {
                        mApp.block("#upload_modal .modal-content");
                        var formData = new FormData($(e)[0]);
                        formData.append("ApplicationTermId", $("#applicationTermId").val());
                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        }).done(function () {
                            datatable.postulants.reload();
                            swal("Carga de puntajes exitosa", "Se cargaron los puntajes de los postulantes de manera satisfactoria y se calculó el ingreso segun vacantes disponibles.", "success");
                        }).fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "")
                                toastr.error(error.responseText, _app.constants.toastr.title.error);
                            else toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        }).always(function () {
                            mApp.unblock("#upload_modal .modal-content");

                            $("#upload_modal").modal("hide");

                            $("#fileLabel_1").html("Buscar archivo...");
                            $("#fileLabel_2").html("Buscar archivo...");
                            $("#uploadForm").resetForm();
                        });

                        return false;
                    }
                });
            }
        }
    };

    return {
        init: function () {
            select.applicationterm.init();
            search.init();
            form.results.init();
        }
    }
}();

$(function () {
    InitApp.init();
});


